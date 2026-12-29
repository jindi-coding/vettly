// <copyright file="EmployerTrustScoreService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Mapster;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;
    using Vettly.Dto;
    using Vettly.Dto.Response;
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Calculates and persists trust scores for employer profiles from worker-to-employer ratings.
    /// </summary>
    internal class EmployerTrustScoreService(
        ILogger<EmployerTrustScoreService> logger,
        IUnitOfWork unitOfWork) : IEmployerTrustScoreService
    {
        /// <inheritdoc/>
        public async Task<ResponseDto<EmployerTrustScoreResponseDto>> GetAsync(int employerProfileId, CancellationToken cancellationToken = default)
        {
            try
            {
                var score = await unitOfWork.EmployerTrustScoreRepository.GetAsync(
                    x => x.EmployerProfileId == employerProfileId,
                    asNoTracking: true);

                if (score == null)
                {
                    return new ResponseDto<EmployerTrustScoreResponseDto> { Validation = CustomValidation.NotFound };
                }

                return new ResponseDto<EmployerTrustScoreResponseDto>
                {
                    Data = score.Adapt<EmployerTrustScoreResponseDto>(),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error retrieving employer trust score for {EmployerProfileId}.", employerProfileId);
                return new ResponseDto<EmployerTrustScoreResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<EmployerTrustScoreResponseDto>> RecalculateAsync(int employerProfileId, string triggeredBy, CancellationToken cancellationToken = default)
        {
            try
            {
                var employerProfile = await unitOfWork.EmployerProfileRepository.GetAsync(x => x.Id == employerProfileId, asNoTracking: true);
                if (employerProfile == null)
                {
                    return new ResponseDto<EmployerTrustScoreResponseDto> { Validation = CustomValidation.NotFound };
                }

                var ratings = await unitOfWork.RatingRepository.GetAllAsync(
                    x => x.RevieweeUserId == employerProfile.UserId &&
                         x.Direction == RatingDirection.WorkerToEmployer &&
                         x.Status != RatingStatus.Removed &&
                         x.Status != RatingStatus.Moderated,
                    include: x => x.Include(r => r.CriteriaScores).Include(r => r.Disputes),
                    asNoTracking: true,
                    asSplitQuery: true);

                if (ratings.Count == 0)
                {
                    return new ResponseDto<EmployerTrustScoreResponseDto> { Validation = CustomValidation.NotFound };
                }

                var now = DateTime.UtcNow;
                var weightedRatings = ratings.Select(r => new { Rating = r, Weight = GetRecencyWeight(r.SubmittedDate, now) }).ToList();
                var totalWeight = weightedRatings.Sum(w => w.Weight);

                decimal Avg(string code)
                {
                    var applicable = weightedRatings
                        .SelectMany(w => w.Rating.CriteriaScores
                            .Where(c => c.CriteriaCode == code)
                            .Select(c => new { c.Score, w.Weight }))
                        .ToList();

                    if (applicable.Count == 0)
                    {
                        return 0m;
                    }

                    var applicableWeight = applicable.Sum(x => x.Weight);
                    return applicableWeight > 0 ? Math.Round(applicable.Sum(x => x.Score * x.Weight) / applicableWeight, 2) : 0m;
                }

                var avgRating = totalWeight > 0
                    ? Math.Round(weightedRatings.Sum(w => w.Rating.OverallScore * w.Weight) / totalWeight, 2)
                    : 0m;

                var paymentReliability = Avg("PaymentReliability");
                var communication = Avg("Communication");
                var workConditions = Avg("WorkConditions");
                var respect = Avg("RespectProfessionalism");
                var wouldWorkAgain = Avg("WouldWorkAgain");

                var completedEngagements = await unitOfWork.HireRequestRepository.GetAllAsync(
                    x => x.EmployerProfileId == employerProfileId &&
                         (x.Status == HireRequestStatus.Completed ||
                          (x.Contract != null && x.Contract.Status == HireContractStatus.Completed)),
                    asNoTracking: true);

                var completedEngagementScore = Math.Min(completedEngagements.Count * 5m, 100m);

                var resolvedDisputesAgainstEmployer = ratings
                    .SelectMany(r => r.Disputes)
                    .Count(d => d.Status == DisputeStatus.Resolved);

                var disputePenalty = Math.Min(resolvedDisputesAgainstEmployer * 5m, 25m);

                // Weighted formula: 30% payment, 20% communication, 20% conditions, 15% respect, 10% engagement, 5% dispute penalty.
                var finalScore = Math.Round(
                    (paymentReliability / 5m * 100m * 0.30m) +
                    (communication / 5m * 100m * 0.20m) +
                    (workConditions / 5m * 100m * 0.20m) +
                    (respect / 5m * 100m * 0.15m) +
                    (completedEngagementScore * 0.10m) -
                    (disputePenalty * 0.05m),
                    2);

                finalScore = Math.Clamp(finalScore, 0m, 100m);

                var existing = await unitOfWork.EmployerTrustScoreRepository.GetAsync(x => x.EmployerProfileId == employerProfileId);
                if (existing == null)
                {
                    existing = new EmployerTrustScoreEntity
                    {
                        EmployerProfileId = employerProfileId,
                        CreatedUser = triggeredBy,
                        CreatedDate = DateTime.UtcNow,
                    };
                    await unitOfWork.EmployerTrustScoreRepository.CreateAsync(existing, 0, cancellationToken);
                    await unitOfWork.Commit(cancellationToken);
                }

                existing.AverageRatingScore = avgRating / 5m * 100m;
                existing.PaymentReliabilityScore = paymentReliability / 5m * 100m;
                existing.CommunicationScore = communication / 5m * 100m;
                existing.WorkConditionsScore = workConditions / 5m * 100m;
                existing.RespectProfessionalismScore = respect / 5m * 100m;
                existing.WouldWorkAgainScore = wouldWorkAgain / 5m * 100m;
                existing.CompletedEngagementScore = completedEngagementScore;
                existing.DisputePenaltyScore = disputePenalty;
                existing.FinalEmployerTrustScore = finalScore;
                existing.LastCalculatedDate = now;
                existing.UpdatedUser = triggeredBy;

                await unitOfWork.Commit(cancellationToken);

                return new ResponseDto<EmployerTrustScoreResponseDto> { Data = existing.Adapt<EmployerTrustScoreResponseDto>(), Validation = CustomValidation.Successful };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error recalculating employer trust score for {EmployerProfileId}.", employerProfileId);
                return new ResponseDto<EmployerTrustScoreResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <summary>
        /// Returns a recency weight factor for a rating based on how many months ago it was submitted.
        /// </summary>
        /// <param name="submittedDate">The UTC date the rating was submitted.</param>
        /// <param name="now">The current UTC time used as the reference point.</param>
        /// <returns>1.0 for ratings under 3 months old, scaling down to 0.25 for older ratings.</returns>
        private static decimal GetRecencyWeight(DateTime submittedDate, DateTime now)
        {
            var ageMonths = (now - submittedDate).TotalDays / 30.0;
            return ageMonths switch
            {
                <= 3 => 1.0m,
                <= 6 => 0.75m,
                <= 12 => 0.5m,
                _ => 0.25m,
            };
        }
    }
}
