// <copyright file="TechnicalCapabilityController.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Web.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Swashbuckle.AspNetCore.Annotations;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Manages a worker's technical capability profiles, one per occupation slug.
    /// </summary>
    [ApiController]
    [Authorize(Policy = AuthPolicyConstants.WorkerOnly)]
    [Route(RouteConstants.TechnicalCapabilityControllerBase)]
    public class TechnicalCapabilityController(ITechnicalCapabilityService technicalCapabilityService)
        : ControllerBase
    {
        /// <summary>
        /// Returns the aggregated capability profile — all occupation sub-profiles and certifications —
        /// for the authenticated worker.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The worker's full technical capability and certification profile.</returns>
        /// <response code="200">Profile returned successfully.</response>
        /// <response code="404">Worker profile not found.</response>
        [HttpGet]
        [SwaggerOperation(Summary = "Get the authenticated worker's full technical capability profile")]
        [ProducesResponseType(typeof(TechCapabilityProfileResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCapabilityProfileAsync(CancellationToken cancellationToken)
        {
            var result = await technicalCapabilityService.GetCapabilityProfileAsync(cancellationToken);

            return result.Validation.Code switch
            {
                200 => this.Ok(result.Data),
                404 => this.NotFound(),
                _ => this.StatusCode(result.Validation.Code),
            };
        }

        /// <summary>
        /// Creates or updates the capability profile for a specific occupation of the authenticated worker.
        /// </summary>
        /// <param name="slug">Occupation slug to save, e.g. "electrician".</param>
        /// <param name="request">The capability profile data to persist.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The saved or updated capability profile.</returns>
        /// <response code="200">Profile updated successfully.</response>
        /// <response code="201">Profile created successfully.</response>
        /// <response code="400">Validation failed.</response>
        /// <response code="404">Worker profile not found.</response>
        [HttpPut(RouteConstants.TechnicalCapabilityBySlug)]
        [SwaggerOperation(Summary = "Create or update a worker capability profile for one occupation")]
        [ProducesResponseType(typeof(WorkerCapabilityProfileResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(WorkerCapabilityProfileResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SaveCapabilityProfileAsync(
            [FromRoute] string slug,
            [FromBody] SaveCapabilityProfileRequestDto request,
            CancellationToken cancellationToken)
        {
            var result = await technicalCapabilityService.SaveCapabilityProfileAsync(slug, request, cancellationToken);

            return result.Validation.Code switch
            {
                201 => this.StatusCode(201, result.Data),
                200 => this.Ok(result.Data),
                404 => this.NotFound(),
                400 => this.BadRequest(result.Validation.Messages),
                _ => this.StatusCode(result.Validation.Code),
            };
        }
    }
}
