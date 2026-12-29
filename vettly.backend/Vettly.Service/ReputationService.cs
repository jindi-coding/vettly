// <copyright file="ReputationService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using System.Text.Json;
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
    /// Calculates and persists aggregated reputation profiles using recency-weighted rating data.
    /// </summary>
    internal class ReputationService(
        ILogger<ReputationService> logger,
        IUnitOfWork unitOfWork) : IReputationService
    {
        /// <summary>Audit user identifier used when reputation records are created or updated by the engine.</summary>
        private const string SystemUser = "reputation-engine";

        /// <inheritdoc/>
        public async Task<ResponseDto<ReputationProfileResponseDto>> GetWorkerReputationAsync(int workerProfileId, CancellationToken cancellationToken = default)
        {
            try
            {
                var workerProfile = await unitOfWork.ProfileRepository.GetAsync(x => x.Id == workerProfileId, asNoTracking: true);
                if (workerProfile == null)
                {
                    return new ResponseDto<ReputationProfileResponseDto> { Validation = CustomValidation.NotFound };
                }

                var profile = await unitOfWork.ReputationProfileRepository.GetAsync(
                    x => x.UserId == workerProfile.UserId && x.ProfileType == ReputationProfileType.Worker,
                    asNoTracking: true);

                if (await this.ShouldRecalculateWorkerReputation(workerProfile.UserId, profile, cancellationToken))
                {
                    return await this.RecalculateWorkerReputationAsync(workerProfileId, SystemUser, cancellationToken);
                }

                return new ResponseDto<ReputationProfileResponseDto>
                {
                    Data = profile != null ? profile.Adapt<ReputationProfileResponseDto>() : EmptyWorkerProfile(),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error retrieving worker reputation for profile {WorkerProfileId}.", workerProfileId);
                return new ResponseDto<ReputationProfileResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<ReputationProfileResponseDto>> GetMyWorkerReputationAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null)
                {
                    return new ResponseDto<ReputationProfileResponseDto> { Validation = CustomValidation.Forbidden };
                }

                var profile = await unitOfWork.ReputationProfileRepository.GetAsync(
                    x => x.UserId == currentUser.Id && x.ProfileType == ReputationProfileType.Worker,
                    asNoTracking: true);

                var workerProfile = await unitOfWork.ProfileRepository.GetAsync(x => x.UserId == currentUser.Id, asNoTracking: true);
                if (workerProfile != null && await this.ShouldRecalculateWorkerReputation(currentUser.Id, profile, cancellationToken))
                {
                    return await this.RecalculateWorkerReputationAsync(workerProfile.Id, SystemUser, cancellationToken);
                }

                return new ResponseDto<ReputationProfileResponseDto>
                {
                    Data = profile != null ? profile.Adapt<ReputationProfileResponseDto>() : EmptyWorkerProfile(),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error retrieving worker reputation for current user.");
                return new ResponseDto<ReputationProfileResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<ReputationProfileResponseDto>> GetEmployerReputationAsync(int employerProfileId, CancellationToken cancellationToken = default)
        {
            try
            {
                var employerProfile = await unitOfWork.EmployerProfileRepository.GetAsync(x => x.Id == employerProfileId, asNoTracking: true);
                if (employerProfile == null)
                {
                    return new ResponseDto<ReputationProfileResponseDto> { Validation = CustomValidation.NotFound };
                }

                var profile = await unitOfWork.ReputationProfileRepository.GetAsync(
                    x => x.UserId == employerProfile.UserId && x.ProfileType == ReputationProfileType.Employer,
                    asNoTracking: true);

                if (profile == null)
                {
                    return new ResponseDto<ReputationProfileResponseDto> { Validation = CustomValidation.NotFound };
                }

                return new ResponseDto<ReputationProfileResponseDto>
                {
                    Data = profile.Adapt<ReputationProfileResponseDto>(),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error retrieving employer reputation for profile {EmployerProfileId}.", employerProfileId);
                return new ResponseDto<ReputationProfileResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<ReputationProfileResponseDto>> GetMyEmployerReputationAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null)
                {
                    return new ResponseDto<ReputationProfileResponseDto> { Validation = CustomValidation.Forbidden };
                }

                var profile = await unitOfWork.ReputationProfileRepository.GetAsync(
                    x => x.UserId == currentUser.Id && x.ProfileType == ReputationProfileType.Employer,
                    asNoTracking: true);

                return new ResponseDto<ReputationProfileResponseDto>
                {
                    Data = profile != null ? profile.Adapt<ReputationProfileResponseDto>() : EmptyEmployerProfile(),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error retrieving employer reputation for current user.");
                return new ResponseDto<ReputationProfileResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<ReputationProfileResponseDto>> RecalculateWorkerReputationAsync(int workerProfileId, string triggeredBy, CancellationToken cancellationToken = default)
        {
            try
            {
                var workerProfile = await unitOfWork.ProfileRepository.GetAsync(x => x.Id == workerProfileId, asNoTracking: true);
                if (workerProfile == null)
                {
                    return new ResponseDto<ReputationProfileResponseDto> { Validation = CustomValidation.NotFound };
                }

                var ratings = await unitOfWork.RatingRepository.GetAllAsync(
                    x => x.RevieweeUserId == workerProfile.UserId &&
                         x.Direction == RatingDirection.EmployerToWorker &&
                         x.Status != RatingStatus.Removed &&
                         x.Status != RatingStatus.Moderated,
                    include: x => x.Include(r => r.CriteriaScores),
                    asNoTracking: true,
                    asSplitQuery: true);

                if (ratings.Count == 0)
                {
                    return new ResponseDto<ReputationProfileResponseDto> { Validation = CustomValidation.NotFound };
                }

                var now = DateTime.UtcNow;
                var weightedRatings = ratings.Select(r => new WeightedRating(r, GetRecencyWeight(r.SubmittedDate, now))).ToList();
                var totalWeight = weightedRatings.Sum(w => w.Weight);

                var avgRating = totalWeight > 0
                    ? weightedRatings.Sum(w => w.Rating.OverallScore * w.Weight) / totalWeight
                    : 0m;

                var reliabilityScore = CalculateCriteriaAverage(weightedRatings, totalWeight, "Reliability");
                var profScore = CalculateCriteriaAverage(weightedRatings, totalWeight, "Professionalism");
                var commScore = CalculateCriteriaAverage(weightedRatings, totalWeight, "Communication");
                var completionScore = CalculateCriteriaAverage(weightedRatings, totalWeight, "WouldHireAgain");

                // Normalize 1–5 scale to 0–100 trust score.
                var trustScore = Math.Round(Math.Clamp(((avgRating - 1) / 4m) * 100m, 0m, 100m), 2);

                var disputedCount = await unitOfWork.ReviewDisputeRepository.GetAllAsync(
                    x => ratings.Select(r => r.Id).Contains(x.RatingId) && x.Status == DisputeStatus.Resolved,
                    asNoTracking: true);

                var disputePenalty = disputedCount.Count > 0
                    ? Math.Min(disputedCount.Count * 2m, 20m)
                    : 0m;

                trustScore = Math.Max(trustScore - disputePenalty, 0m);

                await this.UpsertReputationProfile(
                    workerProfile.UserId,
                    workerProfileId,
                    ReputationProfileType.Worker,
                    Math.Round(avgRating, 2),
                    ratings.Count,
                    reliabilityScore,
                    commScore,
                    profScore,
                    paymentReliabilityScore: 0m,
                    completionScore,
                    trustScore,
                    triggeredBy,
                    cancellationToken);

                return new ResponseDto<ReputationProfileResponseDto>
                {
                    Data = new ReputationProfileResponseDto
                    {
                        ProfileType = ReputationProfileType.Worker.ToString(),
                        AverageRating = Math.Round(avgRating, 2),
                        TotalRatings = ratings.Count,
                        TrustScore = trustScore,
                        ReliabilityScore = reliabilityScore,
                        CommunicationScore = commScore,
                        ProfessionalismScore = profScore,
                        CompletionScore = completionScore,
                        LastCalculatedDate = DateTime.UtcNow,
                    },
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error recalculating worker reputation for profile {WorkerProfileId}.", workerProfileId);
                return new ResponseDto<ReputationProfileResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<ReputationProfileResponseDto>> RecalculateEmployerReputationAsync(int employerProfileId, string triggeredBy, CancellationToken cancellationToken = default)
        {
            try
            {
                var employerProfile = await unitOfWork.EmployerProfileRepository.GetAsync(x => x.Id == employerProfileId, asNoTracking: true);
                if (employerProfile == null)
                {
                    return new ResponseDto<ReputationProfileResponseDto> { Validation = CustomValidation.NotFound };
                }

                var ratings = await unitOfWork.RatingRepository.GetAllAsync(
                    x => x.RevieweeUserId == employerProfile.UserId &&
                         x.Direction == RatingDirection.WorkerToEmployer &&
                         x.Status != RatingStatus.Removed &&
                         x.Status != RatingStatus.Moderated,
                    include: x => x.Include(r => r.CriteriaScores),
                    asNoTracking: true,
                    asSplitQuery: true);

                if (ratings.Count == 0)
                {
                    return new ResponseDto<ReputationProfileResponseDto> { Validation = CustomValidation.NotFound };
                }

                var now = DateTime.UtcNow;
                var weightedRatings = ratings.Select(r => new WeightedRating(r, GetRecencyWeight(r.SubmittedDate, now))).ToList();
                var totalWeight = weightedRatings.Sum(w => w.Weight);

                var avgRating = totalWeight > 0
                    ? weightedRatings.Sum(w => w.Rating.OverallScore * w.Weight) / totalWeight
                    : 0m;

                var paymentScore = CalculateCriteriaAverage(weightedRatings, totalWeight, "PaymentReliability");
                var commScore = CalculateCriteriaAverage(weightedRatings, totalWeight, "Communication");
                var conditionsScore = CalculateCriteriaAverage(weightedRatings, totalWeight, "WorkConditions");
                var respectScore = CalculateCriteriaAverage(weightedRatings, totalWeight, "RespectProfessionalism");

                var trustScore = Math.Round(Math.Clamp(((avgRating - 1) / 4m) * 100m, 0m, 100m), 2);

                await this.UpsertReputationProfile(
                    employerProfile.UserId,
                    employerProfileId,
                    ReputationProfileType.Employer,
                    Math.Round(avgRating, 2),
                    ratings.Count,
                    reliabilityScore: 0m,
                    commScore,
                    profScore: respectScore,
                    paymentScore,
                    completionScore: conditionsScore,
                    trustScore,
                    triggeredBy,
                    cancellationToken);

                return new ResponseDto<ReputationProfileResponseDto>
                {
                    Data = new ReputationProfileResponseDto
                    {
                        ProfileType = ReputationProfileType.Employer.ToString(),
                        AverageRating = Math.Round(avgRating, 2),
                        TotalRatings = ratings.Count,
                        TrustScore = trustScore,
                        CommunicationScore = commScore,
                        PaymentReliabilityScore = paymentScore,
                        ProfessionalismScore = respectScore,
                        CompletionScore = conditionsScore,
                        LastCalculatedDate = DateTime.UtcNow,
                    },
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error recalculating employer reputation for profile {EmployerProfileId}.", employerProfileId);
                return new ResponseDto<ReputationProfileResponseDto> { Validation = CustomValidation.InternalServerError };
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

        /// <summary>
        /// Computes the weighted average score for a specific rating criteria code across all applicable ratings.
        /// </summary>
        /// <param name="weightedRatings">The list of weighted ratings to aggregate.</param>
        /// <param name="totalWeight">The sum of all weights, used as a fallback denominator.</param>
        /// <param name="criteriaCode">The criteria code to filter on (e.g., "Reliability", "Communication").</param>
        /// <returns>The weighted average score rounded to 2 decimal places, or 0 when no matching criteria exist.</returns>
        private static decimal CalculateCriteriaAverage(List<WeightedRating> weightedRatings, decimal totalWeight, string criteriaCode)
        {
            var applicableRatings = weightedRatings
                .SelectMany(w => w.Rating.CriteriaScores
                    .Where(c => c.CriteriaCode == criteriaCode)
                    .Select(c => new { c.Score, w.Weight }))
                .ToList();

            if (applicableRatings.Count == 0 || totalWeight == 0)
            {
                return 0m;
            }

            var weightedSum = applicableRatings.Sum(x => x.Score * x.Weight);
            var applicableWeight = applicableRatings.Sum(x => x.Weight);
            return applicableWeight > 0 ? Math.Round(weightedSum / applicableWeight, 2) : 0m;
        }

        private static ReputationProfileResponseDto EmptyWorkerProfile() =>
            new() { ProfileType = ReputationProfileType.Worker.ToString() };

        private static ReputationProfileResponseDto EmptyEmployerProfile() =>
            new() { ProfileType = ReputationProfileType.Employer.ToString() };

        private async Task UpsertReputationProfile(
            string userId,
            int? profileId,
            ReputationProfileType profileType,
            decimal avgRating,
            int totalRatings,
            decimal reliabilityScore,
            decimal commScore,
            decimal profScore,
            decimal paymentReliabilityScore,
            decimal completionScore,
            decimal trustScore,
            string updatedBy,
            CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;
            var existing = await unitOfWork.ReputationProfileRepository.GetAsync(
                x => x.UserId == userId && x.ProfileType == profileType);

            if (existing == null)
            {
                existing = new ReputationProfileEntity
                {
                    UserId = userId,
                    ProfileId = profileId,
                    ProfileType = profileType,
                    CreatedUser = updatedBy,
                    CreatedDate = DateTime.UtcNow,
                };
                await unitOfWork.ReputationProfileRepository.CreateAsync(existing, 0, cancellationToken);
                await unitOfWork.Commit(cancellationToken);
            }

            existing.AverageRating = avgRating;
            existing.TotalRatings = totalRatings;
            existing.ReliabilityScore = reliabilityScore;
            existing.CommunicationScore = commScore;
            existing.ProfessionalismScore = profScore;
            existing.PaymentReliabilityScore = paymentReliabilityScore;
            existing.CompletionScore = completionScore;
            existing.TrustScore = trustScore;
            existing.LastCalculatedDate = now;
            existing.UpdatedUser = updatedBy;

            await unitOfWork.Commit(cancellationToken);

            var snapshot = new ReputationSnapshotEntity
            {
                ReputationProfileId = existing.Id,
                SnapshotDate = now,
                AverageRating = avgRating,
                TotalRatings = totalRatings,
                TrustScore = trustScore,
                ReliabilityScore = reliabilityScore,
                CommunicationScore = commScore,
                PaymentReliabilityScore = paymentReliabilityScore,
                CalculationMetadataJson = JsonSerializer.Serialize(new { avgRating, totalRatings, trustScore }),
                CreatedUser = updatedBy,
                CreatedDate = DateTime.UtcNow,
            };
            await unitOfWork.ReputationSnapshotRepository.CreateAsync(snapshot, 0, cancellationToken);
            await unitOfWork.Commit(cancellationToken);
        }

        private async Task<bool> ShouldRecalculateWorkerReputation(
            string workerUserId,
            ReputationProfileEntity? profile,
            CancellationToken cancellationToken)
        {
            var ratings = await unitOfWork.RatingRepository.GetAllAsync(
                x => x.RevieweeUserId == workerUserId &&
                     x.Direction == RatingDirection.EmployerToWorker &&
                     x.Status != RatingStatus.Removed &&
                     x.Status != RatingStatus.Moderated,
                asNoTracking: true);

            return ratings.Count > 0 && (profile == null || profile.TotalRatings != ratings.Count);
        }

        /// <summary>Pairs a rating entity with its recency-based weight for weighted average calculations.</summary>
        /// <param name="Rating">The rating entity.</param>
        /// <param name="Weight">The recency weight factor (1.0 for recent, 0.25 for old).</param>
        private sealed record WeightedRating(RatingEntity Rating, decimal Weight);
    }
}
