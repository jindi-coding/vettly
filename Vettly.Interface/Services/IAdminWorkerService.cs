// <copyright file="IAdminWorkerService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Response;

    /// <summary>
    /// Provides admin operations for reviewing and approving worker profiles.
    /// </summary>
    public interface IAdminWorkerService
    {
        /// <summary>
        /// Returns a paged list of worker profiles that have all certifications verified and are awaiting final admin approval.
        /// </summary>
        Task<ResponseDto<List<AdminWorkerPendingApprovalResponseDto>>> GetPendingApprovalAsync(int page, int pageSize);

        /// <summary>
        /// Approves a worker profile, marking the worker as verified and making the profile visible on the marketplace.
        /// </summary>
        Task<ResponseDto<object>> ApproveProfileAsync(int workerProfileId);
    }
}
