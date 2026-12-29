// <copyright file="HireRequestDraftController.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Web.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vettly.Dto;
using Vettly.Dto.Requests;
using Vettly.Dto.Response;
using Vettly.Interface.Services;
using Vettly.Utilities;

/// <summary>
/// Manages employer hire request wizard drafts.
/// </summary>
[ApiController]
[Authorize(Policy = AuthPolicyConstants.EmployerAccountOnly)]
[Route(RouteConstants.HiringControlerBase)]
public class HireRequestDraftController(IHireRequestDraftService draftService) : ControllerBase
{
    /// <summary>
    /// Creates or updates the hire request wizard draft for the given worker.
    /// </summary>
    /// <param name="request">Wizard step and form state to persist.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The saved draft.</returns>
    /// <response code="201">Draft saved successfully.</response>
    /// <response code="400">Validation failed.</response>
    /// <response code="403">Caller is not an active employer.</response>
    [HttpPost(RouteConstants.HiringEmployerDrafts)]
    [ProducesResponseType(typeof(ResponseDto<HireRequestDraftResponseDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ResponseDto<HireRequestDraftResponseDto>>> SaveDraftAsync([FromBody] SaveHireRequestDraftDto request, CancellationToken cancellationToken)
    {
        var response = await draftService.SaveDraftAsync(request, cancellationToken);
        return this.StatusCode(response.Validation.Code, response);
    }

    /// <summary>
    /// Returns the current draft for the authenticated employer and the specified worker.
    /// </summary>
    /// <param name="workerProfileId">The worker profile ID to look up the draft for.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The draft if one exists, or 404.</returns>
    /// <response code="200">Draft found.</response>
    /// <response code="404">No active draft exists for this employer-worker pair.</response>
    [HttpGet(RouteConstants.HiringEmployerDraftByWorker)]
    [ProducesResponseType(typeof(ResponseDto<HireRequestDraftResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ResponseDto<HireRequestDraftResponseDto>>> GetDraftAsync(string workerProfileId, CancellationToken cancellationToken)
    {
        var response = await draftService.GetDraftAsync(workerProfileId, cancellationToken);
        return this.StatusCode(response.Validation.Code, response);
    }

    /// <summary>
    /// Deletes a hire request draft owned by the authenticated employer.
    /// </summary>
    /// <param name="draftId">The ID of the draft to delete.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>No content on success.</returns>
    /// <response code="204">Draft deleted.</response>
    /// <response code="403">Draft belongs to a different employer.</response>
    /// <response code="404">Draft not found.</response>
    [HttpDelete(RouteConstants.HiringEmployerDraftDelete)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ResponseDto<bool>>> DeleteDraftAsync(string draftId, CancellationToken cancellationToken)
    {
        var response = await draftService.DeleteDraftAsync(draftId, cancellationToken);
        return this.StatusCode(response.Validation.Code, response);
    }
}
