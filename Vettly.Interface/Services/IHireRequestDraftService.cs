// <copyright file="IHireRequestDraftService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services;

using Vettly.Dto;
using Vettly.Dto.Requests;
using Vettly.Dto.Response;

/// <summary>
/// Manages employer hire request wizard drafts.
/// </summary>
public interface IHireRequestDraftService
{
    /// <summary>
    /// Creates or updates the draft for the authenticated employer and the given worker, resetting its 7-day expiry.
    /// </summary>
    /// <param name="request">Wizard state to persist.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The saved draft.</returns>
    Task<ResponseDto<HireRequestDraftResponseDto>> SaveDraftAsync(
        SaveHireRequestDraftDto request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the current draft for the authenticated employer and the specified worker, or 404 if none exists.
    /// </summary>
    /// <param name="workerProfileId">The worker profile ID string from the route.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The draft, or a not-found result.</returns>
    Task<ResponseDto<HireRequestDraftResponseDto>> GetDraftAsync(
        string workerProfileId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a draft after verifying it belongs to the authenticated employer.
    /// </summary>
    /// <param name="draftId">The draft ID string from the route.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A response indicating success or an error code.</returns>
    Task<ResponseDto<bool>> DeleteDraftAsync(
        string draftId,
        CancellationToken cancellationToken = default);
}
