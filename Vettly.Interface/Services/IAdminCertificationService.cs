// <copyright file="IAdminCertificationService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;

    /// <summary>
    /// Provides admin-facing certification review operations.
    /// </summary>
    public interface IAdminCertificationService
    {
        /// <summary>
        /// Returns a paged list of worker certifications currently awaiting admin review.
        /// </summary>
        /// <param name="page">The 1-based page number.</param>
        /// <param name="pageSize">The number of items per page.</param>
        /// <returns>A list of certification queue items for the requested page.</returns>
        Task<ResponseDto<List<AdminCertificationQueueItemResponseDto>>> GetPendingAsync(int page, int pageSize, string? status = null);

        /// <summary>
        /// Approves or rejects a worker certification and records an audit entry.
        /// </summary>
        /// <param name="certificationId">The worker certification identifier to review.</param>
        /// <param name="request">The review decision and optional notes.</param>
        /// <returns>An empty success response, or a validation error if the certification is not found.</returns>
        Task<ResponseDto<object>> ReviewAsync(int certificationId, AdminCertificationReviewRequestDto request);
    }
}
