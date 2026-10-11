// <copyright file="IReviewDisputeService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;

    /// <summary>
    /// Manages the lifecycle of disputes raised against ratings.
    /// </summary>
    public interface IReviewDisputeService
    {
        /// <summary>
        /// Opens a new dispute against an existing rating on behalf of the authenticated user.
        /// </summary>
        /// <param name="request">Dispute payload including reason and description.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The created dispute record.</returns>
        Task<ResponseDto<ReviewDisputeResponseDto>> CreateDisputeAsync(CreateReviewDisputeDto request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all disputes raised by the authenticated user.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>List of the caller's disputes.</returns>
        Task<ResponseDto<List<ReviewDisputeResponseDto>>> GetMyDisputesAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all open disputes for admin review.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>All dispute records regardless of status.</returns>
        Task<ResponseDto<List<ReviewDisputeResponseDto>>> GetAllDisputesAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Resolves a dispute and optionally removes the associated review; triggers reputation recalculation.
        /// </summary>
        /// <param name="disputeId">The dispute to resolve.</param>
        /// <param name="request">Admin resolution payload including decision and removal flag.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated dispute record.</returns>
        Task<ResponseDto<ReviewDisputeResponseDto>> ResolveDisputeAsync(int disputeId, ResolveDisputeRequestDto request, CancellationToken cancellationToken = default);
    }
}
