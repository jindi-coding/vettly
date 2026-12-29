// <copyright file="ReviewDisputeService.cs" company="Vettly Powered by Jindi Holdings">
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
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Manages dispute lifecycle for ratings, including admin moderation and reputation recalculation.
    /// </summary>
    internal class ReviewDisputeService(
        ILogger<ReviewDisputeService> logger,
        IUnitOfWork unitOfWork,
        IReputationService reputationService,
        IEmployerTrustScoreService employerTrustScoreService) : IReviewDisputeService
    {
        /// <inheritdoc/>
        public async Task<ResponseDto<ReviewDisputeResponseDto>> CreateDisputeAsync(CreateReviewDisputeDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null)
                {
                    return new ResponseDto<ReviewDisputeResponseDto> { Validation = CustomValidation.Forbidden };
                }

                var rating = await unitOfWork.RatingRepository.GetAsync(
                    x => x.Id == request.RatingId,
                    include: x => x.Include(r => r.HireRequest),
                    asNoTracking: true);

                if (rating == null)
                {
                    return new ResponseDto<ReviewDisputeResponseDto> { Validation = CustomValidation.NotFound };
                }

                bool isParticipant = rating.ReviewerUserId == currentUser.Id || rating.RevieweeUserId == currentUser.Id;
                if (!isParticipant)
                {
                    return new ResponseDto<ReviewDisputeResponseDto> { Validation = CustomValidation.Forbidden };
                }

                var existingDispute = await unitOfWork.ReviewDisputeRepository.GetAsync(
                    x => x.RatingId == request.RatingId && x.RaisedByUserId == currentUser.Id,
                    asNoTracking: true);

                if (existingDispute != null)
                {
                    return new ResponseDto<ReviewDisputeResponseDto>
                    {
                        Validation = new ValidationMessage { Code = 400, Messages = ["You have already disputed this rating."] },
                    };
                }

                var dispute = new ReviewDisputeEntity
                {
                    RatingId = request.RatingId,
                    RaisedByUserId = currentUser.Id,
                    Reason = request.Reason,
                    Description = request.Description,
                    Status = DisputeStatus.Open,
                    CreatedUser = currentUser.Id,
                    CreatedDate = DateTime.UtcNow,
                };

                await unitOfWork.ReviewDisputeRepository.CreateAsync(dispute, 0, cancellationToken);
                await unitOfWork.Commit(cancellationToken);

                return new ResponseDto<ReviewDisputeResponseDto>
                {
                    Data = dispute.Adapt<ReviewDisputeResponseDto>(),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error creating dispute for rating {RatingId}.", request.RatingId);
                return new ResponseDto<ReviewDisputeResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<List<ReviewDisputeResponseDto>>> GetMyDisputesAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null)
                {
                    return new ResponseDto<List<ReviewDisputeResponseDto>> { Validation = CustomValidation.Forbidden };
                }

                var disputes = await unitOfWork.ReviewDisputeRepository.GetAllAsync(
                    x => x.RaisedByUserId == currentUser.Id,
                    asNoTracking: true);

                return new ResponseDto<List<ReviewDisputeResponseDto>>
                {
                    Data = disputes.Adapt<List<ReviewDisputeResponseDto>>(),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error retrieving disputes for current user.");
                return new ResponseDto<List<ReviewDisputeResponseDto>> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<List<ReviewDisputeResponseDto>>> GetAllDisputesAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null || currentUser.UserType != UserType.Admin)
                {
                    return new ResponseDto<List<ReviewDisputeResponseDto>> { Validation = CustomValidation.Forbidden };
                }

                var disputes = await unitOfWork.ReviewDisputeRepository.GetAllAsync(
                    x => true,
                    asNoTracking: true);

                return new ResponseDto<List<ReviewDisputeResponseDto>>
                {
                    Data = disputes.OrderByDescending(d => d.CreatedDate).ToList().Adapt<List<ReviewDisputeResponseDto>>(),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error retrieving all disputes.");
                return new ResponseDto<List<ReviewDisputeResponseDto>> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<ReviewDisputeResponseDto>> ResolveDisputeAsync(int disputeId, ResolveDisputeRequestDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null || currentUser.UserType != UserType.Admin)
                {
                    return new ResponseDto<ReviewDisputeResponseDto> { Validation = CustomValidation.Forbidden };
                }

                var dispute = await unitOfWork.ReviewDisputeRepository.GetAsync(
                    x => x.Id == disputeId,
                    include: x => x.Include(d => d.Rating)
                        .ThenInclude(r => r.HireRequest),
                    asNoTracking: false);

                if (dispute == null)
                {
                    return new ResponseDto<ReviewDisputeResponseDto> { Validation = CustomValidation.NotFound };
                }

                dispute.Status = DisputeStatus.Resolved;
                dispute.AdminReviewerId = currentUser.Id;
                dispute.AdminDecision = request.Decision;
                dispute.AdminNotes = request.AdminNotes;
                dispute.ResolvedDate = DateTime.UtcNow;
                dispute.UpdatedUser = currentUser.Id;

                if (request.RemoveReview)
                {
                    var rating = await unitOfWork.RatingRepository.GetAsync(x => x.Id == dispute.RatingId);
                    if (rating != null)
                    {
                        rating.Status = RatingStatus.Removed;
                        rating.IsVisible = false;
                        rating.UpdatedUser = currentUser.Id;

                        var review = await unitOfWork.ReviewRepository.GetAsync(x => x.RatingId == rating.Id);
                        if (review != null)
                        {
                            review.ModerationStatus = ReviewModerationStatus.Removed;
                            review.IsPublic = false;
                            review.UpdatedUser = currentUser.Id;
                        }
                    }
                }

                await unitOfWork.Commit(cancellationToken);

                // Trigger reputation recalculation after removal.
                if (request.RemoveReview)
                {
                    _ = this.TriggerRecalculationAfterRemovalAsync(dispute, currentUser.Id, cancellationToken);
                }

                return new ResponseDto<ReviewDisputeResponseDto>
                {
                    Data = dispute.Adapt<ReviewDisputeResponseDto>(),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error resolving dispute {DisputeId}.", disputeId);
                return new ResponseDto<ReviewDisputeResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <summary>
        /// Triggers a reputation recalculation after a review is removed via dispute resolution. Errors are logged but not re-thrown.
        /// </summary>
        /// <param name="dispute">The resolved dispute entity containing the rating direction information.</param>
        /// <param name="triggeredBy">The admin user ID who resolved the dispute.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        private async Task TriggerRecalculationAfterRemovalAsync(ReviewDisputeEntity dispute, string triggeredBy, CancellationToken cancellationToken)
        {
            try
            {
                var rating = dispute.Rating;
                if (rating.Direction == RatingDirection.EmployerToWorker)
                {
                    var workerProfile = await unitOfWork.ProfileRepository.GetAsync(
                        x => x.UserId == rating.RevieweeUserId, asNoTracking: true);

                    if (workerProfile != null)
                    {
                        await reputationService.RecalculateWorkerReputationAsync(workerProfile.Id, triggeredBy, cancellationToken);
                    }
                }
                else
                {
                    var employerProfile = await unitOfWork.EmployerProfileRepository.GetAsync(
                        x => x.UserId == rating.RevieweeUserId, asNoTracking: true);

                    if (employerProfile != null)
                    {
                        await reputationService.RecalculateEmployerReputationAsync(employerProfile.Id, triggeredBy, cancellationToken);
                        await employerTrustScoreService.RecalculateAsync(employerProfile.Id, triggeredBy, cancellationToken);
                    }
                }
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Reputation recalculation failed after dispute resolution {DisputeId}.", dispute.Id);
            }
        }
    }
}
