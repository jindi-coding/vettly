// <copyright file="AdminWorkerService.cs" company="Vettly Powered by Jindi Holdings">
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
    /// Provides admin operations for reviewing and approving worker profiles pending verification.
    /// </summary>
    internal class AdminWorkerService(
        ILogger<AdminWorkerService> logger,
        IUnitOfWork unitOfWork,
        IDemandScoreService demandScoreService) : IAdminWorkerService
    {
        /// <summary>
        /// Returns a paged list of worker profiles in the <see cref="WorkerStatus.PendingVerification"/> state, ordered by submission time.
        /// </summary>
        /// <param name="page">The 1-based page number.</param>
        /// <param name="pageSize">The number of records per page.</param>
        /// <returns>The paged list of pending approval summaries.</returns>
        public async Task<ResponseDto<List<AdminWorkerPendingApprovalResponseDto>>> GetPendingApprovalAsync(int page, int pageSize)
        {
            var profiles = await unitOfWork.ProfileRepository.GetAllAsync(
                p => p.IsActive && p.WorkerStatus == WorkerStatus.PendingVerification,
                include: q => q.Include(p => p.Occupations).ThenInclude(o => o.Occupation),
                asNoTracking: true);

            var paged = profiles
                .OrderBy(p => p.OnboardingSubmittedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var profileIds = paged.Select(p => p.Id).ToList();

            var certCounts = await unitOfWork.WorkerCertificationRepository.GetAllAsync(
                c => c.IsActive && profileIds.Contains(c.WorkerProfileId),
                asNoTracking: true);

            var certCountByProfile = certCounts
                .GroupBy(c => c.WorkerProfileId)
                .ToDictionary(g => g.Key, g => g.Count());

            var result = paged.Select(p => new AdminWorkerPendingApprovalResponseDto
            {
                WorkerProfileId = p.Id,
                FullName = $"{p.FirstName} {p.LastName}",
                IdentityNumber = p.IdentityNumber,
                OccupationNames = p.Occupations
                    .Where(o => o.IsActive)
                    .Select(o => o.Occupation.Name)
                    .ToList(),
                CertificationCount = certCountByProfile.GetValueOrDefault(p.Id, 0),
                OnboardingSubmittedAt = p.OnboardingSubmittedAt,
            }).ToList();

            return new ResponseDto<List<AdminWorkerPendingApprovalResponseDto>>
            {
                Data = result,
                Validation = CustomValidation.Successful,
            };
        }

        /// <summary>
        /// Approves a worker profile, transitioning it to <see cref="WorkerStatus.Verified"/> and making it publicly visible.
        /// </summary>
        /// <remarks>The admin identity is resolved from the ambient HTTP context.</remarks>
        /// <param name="workerProfileId">The ID of the worker profile to approve.</param>
        /// <returns>An empty success object, or a bad-request response if the profile is not in the pending state.</returns>
        public async Task<ResponseDto<object>> ApproveProfileAsync(int workerProfileId)
        {
            var profile = await unitOfWork.ProfileRepository.GetAsync(p => p.Id == workerProfileId);

            if (profile is null || !profile.IsActive)
            {
                return new ResponseDto<object> { Validation = CustomValidation.NotFound };
            }

            if (profile.WorkerStatus != WorkerStatus.PendingVerification)
            {
                return new ResponseDto<object> { Validation = CustomValidation.BadRequest };
            }

            profile.WorkerStatus = WorkerStatus.Verified;
            profile.IsVisible = true;

            await unitOfWork.Commit();

            try
            {
                await demandScoreService.RecalculateWorkerProfileAsync(workerProfileId);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Demand score recalculation failed after profile approval for profile {ProfileId}.", workerProfileId);
            }

            return new ResponseDto<object> { Data = new { }, Validation = CustomValidation.Successful };
        }
    }
}
