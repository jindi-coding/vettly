// <copyright file="EngagementReviewCycleService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Mapster;
    using Microsoft.Extensions.Logging;
    using Vettly.Dto;
    using Vettly.Dto.Response;
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Manages monthly review cycles for long-running hire engagements.
    /// </summary>
    internal class EngagementReviewCycleService(
        ILogger<EngagementReviewCycleService> logger,
        IUnitOfWork unitOfWork) : IEngagementReviewCycleService
    {
        private const int MaxCycles = 3;

        /// <inheritdoc/>
        public async Task<ResponseDto<List<ReviewCycleResponseDto>>> GetCyclesAsync(int hireRequestId, CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null)
                {
                    return new ResponseDto<List<ReviewCycleResponseDto>> { Validation = CustomValidation.Forbidden };
                }

                var hireRequest = await unitOfWork.HireRequestRepository.GetAsync(x => x.Id == hireRequestId, asNoTracking: true);
                if (hireRequest == null)
                {
                    return new ResponseDto<List<ReviewCycleResponseDto>> { Validation = CustomValidation.NotFound };
                }

                var workerProfile = await unitOfWork.ProfileRepository.GetAsync(x => x.UserId == currentUser.Id, asNoTracking: true);
                var employerProfile = await unitOfWork.EmployerProfileRepository.GetAsync(x => x.UserId == currentUser.Id, asNoTracking: true);

                bool isParticipant = (workerProfile != null && hireRequest.WorkerProfileId == workerProfile.Id) ||
                                     (employerProfile != null && hireRequest.EmployerProfileId == employerProfile.Id) ||
                                     currentUser.UserType == UserType.Admin;

                if (!isParticipant)
                {
                    return new ResponseDto<List<ReviewCycleResponseDto>> { Validation = CustomValidation.Forbidden };
                }

                var cycles = await unitOfWork.EngagementReviewCycleRepository.GetAllAsync(
                    x => x.HireRequestId == hireRequestId,
                    asNoTracking: true);

                return new ResponseDto<List<ReviewCycleResponseDto>>
                {
                    Data = cycles.OrderBy(c => c.CycleNumber).ToList().Adapt<List<ReviewCycleResponseDto>>(),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error retrieving review cycles for hire request {HireRequestId}.", hireRequestId);
                return new ResponseDto<List<ReviewCycleResponseDto>> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<int>> GenerateCyclesAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null || currentUser.UserType != UserType.Admin)
                {
                    return new ResponseDto<int> { Validation = CustomValidation.Forbidden };
                }

                // Find active long-running hire requests (HiringStarted, older than 30 days).
                var cutoffDate = DateTime.UtcNow.AddDays(-30);
                var activeRequests = await unitOfWork.HireRequestRepository.GetAllAsync(
                    x => x.Status == HireRequestStatus.HiringStarted && x.HiringStartedAt <= cutoffDate,
                    asNoTracking: true);

                var createdCount = 0;

                foreach (var hireRequest in activeRequests)
                {
                    var existingCycles = await unitOfWork.EngagementReviewCycleRepository.GetAllAsync(
                        x => x.HireRequestId == hireRequest.Id,
                        asNoTracking: true);

                    if (existingCycles.Count >= MaxCycles)
                    {
                        continue;
                    }

                    var nextCycleNumber = existingCycles.Count + 1;
                    var startDate = hireRequest.HiringStartedAt!.Value.AddMonths(nextCycleNumber - 1);
                    var endDate = startDate.AddMonths(1);

                    if (endDate > DateTime.UtcNow)
                    {
                        continue;
                    }

                    var cycle = new EngagementReviewCycleEntity
                    {
                        HireRequestId = hireRequest.Id,
                        CycleNumber = nextCycleNumber,
                        CycleStartDate = startDate,
                        CycleEndDate = endDate,
                        DueDate = endDate.AddDays(7),
                        Status = ReviewCycleStatus.Open,
                        CreatedUser = currentUser.Id,
                        CreatedDate = DateTime.UtcNow,
                    };

                    await unitOfWork.EngagementReviewCycleRepository.CreateAsync(cycle, 0, cancellationToken);
                    createdCount++;
                }

                await unitOfWork.Commit(cancellationToken);

                return new ResponseDto<int>
                {
                    Data = createdCount,
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error generating review cycles.");
                return new ResponseDto<int> { Validation = CustomValidation.InternalServerError };
            }
        }
    }
}
