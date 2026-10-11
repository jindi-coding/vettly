// <copyright file="IEngagementReviewCycleService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Response;

    /// <summary>
    /// Manages monthly review cycles for long-running hire engagements.
    /// </summary>
    public interface IEngagementReviewCycleService
    {
        /// <summary>
        /// Returns all review cycles for the given hire request.
        /// </summary>
        /// <param name="hireRequestId">The hire request whose cycles to retrieve.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Ordered list of review cycles for the engagement.</returns>
        Task<ResponseDto<List<ReviewCycleResponseDto>>> GetCyclesAsync(int hireRequestId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Generates monthly review cycles for all active long-running engagements; called by admin or a background job.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The number of new cycles created.</returns>
        Task<ResponseDto<int>> GenerateCyclesAsync(CancellationToken cancellationToken = default);
    }
}
