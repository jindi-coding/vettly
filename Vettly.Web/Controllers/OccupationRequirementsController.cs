// <copyright file="OccupationRequirementsController.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Web.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Swashbuckle.AspNetCore.Annotations;
    using Vettly.Dto.Response;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Provides occupation verification requirement lookups for workers and public consumers.
    /// </summary>
    [ApiController]
    [Route(RouteConstants.OccupationRequirementsControllerBase)]
    public class OccupationRequirementsController(IOccupationRequirementService occupationRequirementService)
        : ControllerBase
    {
        /// <summary>
        /// Returns all verification requirements for the given occupation category.
        /// </summary>
        /// <param name="categoryId">The numeric occupation category identifier.</param>
        /// <returns>A list of requirement definitions for the requested category.</returns>
        /// <response code="200">Requirements returned successfully.</response>
        [HttpGet(RouteConstants.OccupationRequirementsByCategory)]
        [SwaggerOperation(Summary = "Get verification requirements for an occupation category")]
        [ProducesResponseType(typeof(List<OccupationRequirementResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByCategoryAsync(int categoryId)
        {
            var result = await occupationRequirementService.GetByCategoryAsync(categoryId);
            return this.StatusCode(result.Validation.Code, result.Data);
        }

        /// <summary>
        /// Returns all verification requirements for the given occupation.
        /// </summary>
        /// <param name="occupationId">The numeric occupation identifier.</param>
        /// <returns>A list of requirement definitions for the requested occupation.</returns>
        /// <response code="200">Requirements returned successfully.</response>
        [HttpGet(RouteConstants.OccupationRequirementsByOccupation)]
        [SwaggerOperation(Summary = "Get verification requirements for a specific occupation")]
        [ProducesResponseType(typeof(List<OccupationRequirementResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByOccupationAsync(int occupationId)
        {
            var result = await occupationRequirementService.GetByOccupationAsync(occupationId);
            return this.StatusCode(result.Validation.Code, result.Data);
        }

        /// <summary>
        /// Returns all requirements applicable to the authenticated worker, including which mandatory items are missing.
        /// </summary>
        /// <returns>A consolidated requirements response for the authenticated worker.</returns>
        /// <response code="200">Worker requirements returned successfully.</response>
        /// <response code="404">Worker profile not found.</response>
        [HttpGet(RouteConstants.OccupationRequirementsWorkerMe)]
        [Authorize(Policy = AuthPolicyConstants.WorkerOnly)]
        [SwaggerOperation(Summary = "Get verification requirements for the authenticated worker")]
        [ProducesResponseType(typeof(WorkerRequirementsResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetForWorkerAsync()
        {
            var result = await occupationRequirementService.GetForWorkerAsync();

            return result.Validation.Code switch
            {
                200 => this.Ok(result.Data),
                404 => this.NotFound(),
                _ => this.StatusCode(result.Validation.Code, result.Data),
            };
        }
    }
}
