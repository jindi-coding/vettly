// <copyright file="RatingService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Mapster;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;
    using Vettly.Entities;
    using Vettly.Entities.Account;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Manages rating submission and retrieval, enforcing eligibility and triggering reputation recalculation.
    /// </summary>
    internal class RatingService(
        ILogger<RatingService> logger,
        IUnitOfWork unitOfWork,
        IRatingEligibilityService eligibilityService,
        IReputationService reputationService,
        IEmployerTrustScoreService employerTrustScoreService) : IRatingService
    {
        /// <summary>Allowed rating criteria codes and their display names for employer-to-worker ratings.</summary>
        private static readonly Dictionary<string, string> EmployerToWorkerCriteria = new()
        {
            ["Reliability"] = "Reliability",
            ["Professionalism"] = "Professionalism",
            ["Skill"] = "Skill",
            ["Communication"] = "Communication",
            ["WouldHireAgain"] = "Would Hire Again",
        };

        /// <summary>Allowed rating criteria codes and their display names for worker-to-employer ratings.</summary>
        private static readonly Dictionary<string, string> WorkerToEmployerCriteria = new()
        {
            ["PaymentReliability"] = "Payment Reliability",
            ["Communication"] = "Communication",
            ["WorkConditions"] = "Work Conditions",
            ["RespectProfessionalism"] = "Respect / Professionalism",
            ["WouldWorkAgain"] = "Would Work Again",
        };

        /// <inheritdoc/>
        public async Task<ResponseDto<RatingResponseDto>> SubmitRatingAsync(SubmitRatingRequestDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null)
                {
                    return new ResponseDto<RatingResponseDto> { Validation = CustomValidation.Forbidden };
                }

                var eligibility = await eligibilityService.GetEligibilityAsync(request.HireRequestId, cancellationToken);
                if (eligibility.Data == null || !eligibility.Data.CanRate)
                {
                    return new ResponseDto<RatingResponseDto>
                    {
                        Validation = new ValidationMessage { Code = 400, Messages = [eligibility.Data?.Reason ?? "Not eligible to rate."] },
                    };
                }

                var hireRequest = await unitOfWork.HireRequestRepository.GetAsync(
                    x => x.Id == request.HireRequestId,
                    include: x => x.Include(hr => hr.WorkerProfile).Include(hr => hr.EmployerProfile),
                    asNoTracking: true);

                if (hireRequest == null)
                {
                    return new ResponseDto<RatingResponseDto> { Validation = CustomValidation.NotFound };
                }

                var direction = Enum.Parse<RatingDirection>(eligibility.Data.Direction!);
                var revieweeUserId = direction == RatingDirection.EmployerToWorker
                    ? hireRequest.WorkerProfile.UserId
                    : hireRequest.EmployerProfile.UserId;

                var reviewerType = direction == RatingDirection.EmployerToWorker
                    ? ReputationProfileType.Employer
                    : ReputationProfileType.Worker;

                var revieweeType = direction == RatingDirection.EmployerToWorker
                    ? ReputationProfileType.Worker
                    : ReputationProfileType.Employer;

                RatingEntity rating = null!;

                await unitOfWork.ExecuteInTransactionAsync(
                    async () =>
                {
                    rating = new RatingEntity
                    {
                        HireRequestId = request.HireRequestId,
                        ReviewCycleId = request.ReviewCycleId,
                        ReviewerUserId = currentUser.Id,
                        RevieweeUserId = revieweeUserId,
                        ReviewerType = reviewerType,
                        RevieweeType = revieweeType,
                        OverallScore = request.OverallScore,
                        Direction = direction,
                        Status = RatingStatus.Submitted,
                        SubmittedDate = DateTime.UtcNow,
                        IsVisible = true,
                        IsVerifiedEngagement = true,
                        CreatedUser = currentUser.Id,
                        CreatedDate = DateTime.UtcNow,
                    };

                    await unitOfWork.RatingRepository.CreateAsync(rating, 0, cancellationToken);
                    await unitOfWork.Commit(cancellationToken);

                    var allowedCriteria = direction == RatingDirection.EmployerToWorker
                        ? EmployerToWorkerCriteria
                        : WorkerToEmployerCriteria;

                    foreach (var criteriaDto in request.CriteriaScores.Where(c => allowedCriteria.ContainsKey(c.CriteriaCode)))
                    {
                        var criteria = new RatingCriteriaScoreEntity
                        {
                            RatingId = rating.Id,
                            CriteriaCode = criteriaDto.CriteriaCode,
                            CriteriaName = allowedCriteria[criteriaDto.CriteriaCode],
                            Score = criteriaDto.Score,
                            Weight = 1m,
                            CreatedUser = currentUser.Id,
                            CreatedDate = DateTime.UtcNow,
                        };
                        await unitOfWork.RatingCriteriaScoreRepository.CreateAsync(criteria, 0, cancellationToken);
                    }

                    var review = new ReviewEntity
                    {
                        RatingId = rating.Id,
                        Title = request.ReviewTitle,
                        Comment = request.ReviewComment,
                        IsPublic = request.IsPublic,
                        Visibility = request.IsPublic ? ReviewVisibility.Public : ReviewVisibility.AdminOnly,
                        ModerationStatus = ReviewModerationStatus.Approved,
                        CreatedUser = currentUser.Id,
                        CreatedDate = DateTime.UtcNow,
                    };
                    await unitOfWork.ReviewRepository.CreateAsync(review, 0, cancellationToken);
                    await unitOfWork.Commit(cancellationToken);
                },
                    cancellationToken);

                // Keep the reputation projection in sync with the persisted rating before the UI refreshes.
                await this.TriggerReputationRecalculationAsync(direction, hireRequest, currentUser.Id, CancellationToken.None);

                var ratingDto = rating.Adapt<RatingResponseDto>();
                ratingDto.CriteriaScores = request.CriteriaScores;
                return new ResponseDto<RatingResponseDto> { Data = ratingDto, Validation = CustomValidation.Successful };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred submitting rating for hire request {HireRequestId}.", request.HireRequestId);
                return new ResponseDto<RatingResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<List<RatingResponseDto>>> GetRatingsByHireRequestAsync(int hireRequestId, CancellationToken cancellationToken = default)
        {
            try
            {
                var ratings = await unitOfWork.RatingRepository.GetAllAsync(
                    x => x.HireRequestId == hireRequestId &&
                         x.Status != RatingStatus.Removed,
                    include: x => x.Include(r => r.CriteriaScores).Include(r => r.Review),
                    asNoTracking: true,
                    asSplitQuery: true);

                return new ResponseDto<List<RatingResponseDto>>
                {
                    Data = ratings.Adapt<List<RatingResponseDto>>(),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred retrieving ratings for hire request {HireRequestId}.", hireRequestId);
                return new ResponseDto<List<RatingResponseDto>> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<List<RatingResponseDto>>> GetWorkerRatingsAsync(int workerProfileId, CancellationToken cancellationToken = default)
        {
            try
            {
                var workerProfile = await unitOfWork.ProfileRepository.GetAsync(x => x.Id == workerProfileId, asNoTracking: true);
                if (workerProfile == null)
                {
                    return new ResponseDto<List<RatingResponseDto>> { Validation = CustomValidation.NotFound };
                }

                var ratings = await unitOfWork.RatingRepository.GetAllAsync(
                    x => x.RevieweeUserId == workerProfile.UserId &&
                         x.Direction == RatingDirection.EmployerToWorker &&
                         x.IsVisible &&
                         x.Status != RatingStatus.Removed &&
                         x.Status != RatingStatus.Moderated,
                    include: x => x
                        .Include(r => r.CriteriaScores)
                        .Include(r => r.Review)
                        .Include(r => r.HireRequest)
                            .ThenInclude(hr => hr.EmployerProfile)
                            .ThenInclude(ep => ep.User),
                    asNoTracking: true,
                    asSplitQuery: true);

                var ratingDtos = ratings.Select(MapPublicWorkerRating).ToList();

                return new ResponseDto<List<RatingResponseDto>>
                {
                    Data = ratingDtos,
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred retrieving ratings for worker {WorkerProfileId}.", workerProfileId);
                return new ResponseDto<List<RatingResponseDto>> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<List<RatingResponseDto>>> GetEmployerRatingsAsync(int employerProfileId, CancellationToken cancellationToken = default)
        {
            try
            {
                var employerProfile = await unitOfWork.EmployerProfileRepository.GetAsync(x => x.Id == employerProfileId, asNoTracking: true);
                if (employerProfile == null)
                {
                    return new ResponseDto<List<RatingResponseDto>> { Validation = CustomValidation.NotFound };
                }

                var ratings = await unitOfWork.RatingRepository.GetAllAsync(
                    x => x.RevieweeUserId == employerProfile.UserId &&
                         x.Direction == RatingDirection.WorkerToEmployer &&
                         x.IsVisible &&
                         x.Status != RatingStatus.Removed &&
                         x.Status != RatingStatus.Moderated,
                    include: x => x.Include(r => r.CriteriaScores).Include(r => r.Review),
                    asNoTracking: true,
                    asSplitQuery: true);

                return new ResponseDto<List<RatingResponseDto>>
                {
                    Data = ratings.Adapt<List<RatingResponseDto>>(),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred retrieving ratings for employer {EmployerProfileId}.", employerProfileId);
                return new ResponseDto<List<RatingResponseDto>> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<List<RatingResponseDto>>> GetMyWorkerRatingsAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null)
                {
                    return new ResponseDto<List<RatingResponseDto>> { Validation = CustomValidation.Forbidden };
                }

                var ratings = await unitOfWork.RatingRepository.GetAllAsync(
                    x => x.RevieweeUserId == currentUser.Id &&
                         x.Direction == RatingDirection.EmployerToWorker &&
                         x.IsVisible &&
                         x.Status != RatingStatus.Removed &&
                         x.Status != RatingStatus.Moderated,
                    include: x => x.Include(r => r.CriteriaScores).Include(r => r.Review),
                    asNoTracking: true,
                    asSplitQuery: true);

                return new ResponseDto<List<RatingResponseDto>>
                {
                    Data = ratings.Adapt<List<RatingResponseDto>>(),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred retrieving ratings for current worker.");
                return new ResponseDto<List<RatingResponseDto>> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<List<RatingResponseDto>>> GetMyEmployerRatingsAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null)
                {
                    return new ResponseDto<List<RatingResponseDto>> { Validation = CustomValidation.Forbidden };
                }

                var ratings = await unitOfWork.RatingRepository.GetAllAsync(
                    x => x.RevieweeUserId == currentUser.Id &&
                         x.Direction == RatingDirection.WorkerToEmployer &&
                         x.IsVisible &&
                         x.Status != RatingStatus.Removed &&
                         x.Status != RatingStatus.Moderated,
                    include: x => x.Include(r => r.CriteriaScores).Include(r => r.Review),
                    asNoTracking: true,
                    asSplitQuery: true);

                return new ResponseDto<List<RatingResponseDto>>
                {
                    Data = ratings.Adapt<List<RatingResponseDto>>(),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred retrieving ratings for current employer.");
                return new ResponseDto<List<RatingResponseDto>> { Validation = CustomValidation.InternalServerError };
            }
        }

        private static RatingResponseDto MapPublicWorkerRating(RatingEntity rating)
        {
            var dto = rating.Adapt<RatingResponseDto>();
            var canShowReviewDetails = rating.Review is
            {
                IsPublic: true,
                ModerationStatus: ReviewModerationStatus.Approved,
            };

            if (!canShowReviewDetails)
            {
                dto.Review = null;
                dto.ReviewerName = null;
                dto.ReviewerCompanyName = null;
                return dto;
            }

            var employerProfile = rating.HireRequest?.EmployerProfile;
            dto.ReviewerName = ResolveEmployerReviewerName(employerProfile);
            dto.ReviewerCompanyName = NormalizeDisplayValue(employerProfile?.CompanyName);

            return dto;
        }

        private static string? ResolveEmployerReviewerName(EmployerProfileEntity? employerProfile)
        {
            if (employerProfile == null)
            {
                return null;
            }

            var contactName = NormalizeDisplayValue(employerProfile.ContactPersonName);
            if (contactName != null)
            {
                return contactName;
            }

            return NormalizeDisplayValue($"{employerProfile.FirstName} {employerProfile.LastName}");
        }

        private static string? NormalizeDisplayValue(string? value)
        {
            var normalized = value?.Trim();
            return string.IsNullOrWhiteSpace(normalized) ? null : normalized;
        }

        /// <summary>
        /// Fires-and-forgets a reputation recalculation after a rating is persisted. Errors are logged but not re-thrown.
        /// </summary>
        /// <param name="direction">The direction of the submitted rating.</param>
        /// <param name="hireRequest">The hire request entity the rating relates to.</param>
        /// <param name="triggeredBy">The ID of the user whose rating triggered the recalculation.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        private async Task TriggerReputationRecalculationAsync(RatingDirection direction, HireRequestEntity hireRequest, string triggeredBy, CancellationToken cancellationToken)
        {
            try
            {
                if (direction == RatingDirection.EmployerToWorker)
                {
                    await reputationService.RecalculateWorkerReputationAsync(hireRequest.WorkerProfileId, triggeredBy, cancellationToken);
                }
                else
                {
                    await reputationService.RecalculateEmployerReputationAsync(hireRequest.EmployerProfileId, triggeredBy, cancellationToken);
                    await employerTrustScoreService.RecalculateAsync(hireRequest.EmployerProfileId, triggeredBy, cancellationToken);
                }
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Reputation recalculation failed after rating submission for hire request {HireRequestId}.", hireRequest.Id);
            }
        }
    }
}
