// <copyright file="AdminWorkerController.cs" company="Vettly Powered by Jindi Holdings">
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
    /// Provides admin endpoints for reviewing and approving worker profiles.
    /// </summary>
    [ApiController]
    [Authorize(Policy = AuthPolicyConstants.AdminOnly)]
    [Route(RouteConstants.AdminWorkerControllerBase)]
    public class AdminWorkerController(IAdminWorkerService adminWorkerService) : ControllerBase
    {
        /// <summary>
        /// Returns a paged list of worker profiles whose certifications are all verified and awaiting final admin approval.
        /// </summary>
        /// <param name="page">The 1-based page number (default: 1).</param>
        /// <param name="pageSize">The number of items per page (default: 20).</param>
        /// <returns>A paged list of workers pending profile approval.</returns>
        /// <response code="200">List returned successfully.</response>
        [HttpGet(RouteConstants.AdminWorkerPendingApproval)]
        [SwaggerOperation(Summary = "Get worker profiles awaiting final admin approval")]
        [ProducesResponseType(typeof(List<AdminWorkerPendingApprovalResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPendingApprovalAsync(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var result = await adminWorkerService.GetPendingApprovalAsync(page, pageSize);
            return this.StatusCode(result.Validation.Code, result.Data);
        }

        /// <summary>
        /// Approves a worker profile, marking the worker as verified and visible on the marketplace.
        /// </summary>
        /// <param name="workerProfileId">The worker profile identifier to approve.</param>
        /// <returns>No content on success, or an error response.</returns>
        /// <response code="200">Profile approved successfully.</response>
        /// <response code="400">Profile is not in the pending verification state.</response>
        /// <response code="404">Profile not found.</response>
        [HttpPost(RouteConstants.AdminWorkerApprove)]
        [SwaggerOperation(Summary = "Approve a worker profile and make it visible on the marketplace")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ApproveProfileAsync(int workerProfileId)
        {
            var result = await adminWorkerService.ApproveProfileAsync(workerProfileId);
            return this.StatusCode(result.Validation.Code, result);
        }
    }
}
