// <copyright file="RatingEligibilityService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;
    using Vettly.Dto;
    using Vettly.Dto.Response;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Determines whether the authenticated user may submit a rating for a hire engagement.
    /// </summary>
    internal class RatingEligibilityService(
        ILogger<RatingEligibilityService> logger,
        IUnitOfWork unitOfWork) : IRatingEligibilityService
    {
        /// <inheritdoc/>
        public async Task<ResponseDto<RatingEligibilityResponseDto>> GetEligibilityAsync(int hireRequestId, CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null)
                {
                    return new ResponseDto<RatingEligibilityResponseDto> { Validation = CustomValidation.Forbidden };
                }

                var hireRequest = await unitOfWork.HireRequestRepository.GetAsync(
                    x => x.Id == hireRequestId,
                    include: x => x.Include(hr => hr.Contract),
                    asNoTracking: true);

                if (hireRequest == null)
                {
                    return new ResponseDto<RatingEligibilityResponseDto> { Validation = CustomValidation.NotFound };
                }

                var workerProfile = await unitOfWork.ProfileRepository.GetAsync(
                    x => x.UserId == currentUser.Id, asNoTracking: true);

                var employerProfile = await unitOfWork.EmployerProfileRepository.GetAsync(
                    x => x.UserId == currentUser.Id, asNoTracking: true);

                bool isWorker = workerProfile != null && hireRequest.WorkerProfileId == workerProfile.Id;
                bool isEmployer = employerProfile != null && hireRequest.EmployerProfileId == employerProfile.Id;

                if (!isWorker && !isEmployer)
                {
                    return new ResponseDto<RatingEligibilityResponseDto>
                    {
                        Data = Ineligible("You are not a participant in this hire engagement."),
                        Validation = CustomValidation.Successful,
                    };
                }

                bool isCompleted = hireRequest.Status == HireRequestStatus.Completed ||
                                   (hireRequest.Contract != null && hireRequest.Contract.Status == HireContractStatus.Completed);

                if (!isCompleted)
                {
                    return new ResponseDto<RatingEligibilityResponseDto>
                    {
                        Data = Ineligible("Ratings are only allowed after the engagement is completed."),
                        Validation = CustomValidation.Successful,
                    };
                }

                var direction = isEmployer ? RatingDirection.EmployerToWorker : RatingDirection.WorkerToEmployer;

                var existingRating = await unitOfWork.RatingRepository.GetAsync(
                    x => x.HireRequestId == hireRequestId &&
                         x.ReviewerUserId == currentUser.Id &&
                         x.Direction == direction &&
                         x.ReviewCycleId == null,
                    asNoTracking: true);

                if (existingRating != null)
                {
                    return new ResponseDto<RatingEligibilityResponseDto>
                    {
                        Data = new RatingEligibilityResponseDto
                        {
                            CanRate = false,
                            Reason = "You have already submitted a rating for this engagement.",
                            Direction = direction.ToString(),
                            ExistingRatingId = existingRating.Id,
                        },
                        Validation = CustomValidation.Successful,
                    };
                }

                return new ResponseDto<RatingEligibilityResponseDto>
                {
                    Data = new RatingEligibilityResponseDto
                    {
                        CanRate = true,
                        Reason = "You are eligible to submit a rating.",
                        Direction = direction.ToString(),
                    },
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred checking rating eligibility for hire request {HireRequestId}.", hireRequestId);
                return new ResponseDto<RatingEligibilityResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        private static RatingEligibilityResponseDto Ineligible(string reason) =>
            new() { CanRate = false, Reason = reason };
    }
}
