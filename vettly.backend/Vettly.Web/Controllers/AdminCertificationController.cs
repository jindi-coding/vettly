// <copyright file="AdminCertificationController.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Web.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Swashbuckle.AspNetCore.Annotations;
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Provides admin endpoints for reviewing worker certification documents.
    /// </summary>
    [ApiController]
    [Authorize(Policy = AuthPolicyConstants.AdminOnly)]
    [Route(RouteConstants.AdminCertificationControllerBase)]
    public class AdminCertificationController(IAdminCertificationService adminCertificationService)
        : ControllerBase
    {
        /// <summary>
        /// Returns a paged list of worker certifications currently awaiting admin review.
        /// </summary>
        /// <param name="page">The 1-based page number (default: 1).</param>
        /// <param name="pageSize">The number of items per page (default: 20).</param>
        /// <param name="status">Optional certification status to filter by.</param>
        /// <returns>A paged list of certification queue items.</returns>
        /// <response code="200">Queue items returned successfully.</response>
        [HttpGet(RouteConstants.AdminCertificationPending)]
        [SwaggerOperation(Summary = "Get pending worker certifications awaiting admin review")]
        [ProducesResponseType(typeof(List<AdminCertificationQueueItemResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPendingAsync(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? status = null)
        {
            var result = await adminCertificationService.GetPendingAsync(page, pageSize, status);
            return this.StatusCode(result.Validation.Code, result.Data);
        }

        /// <summary>
        /// Reviews a worker certification document, approving or rejecting it and recording an audit entry.
        /// </summary>
        /// <param name="certificationId">The worker certification identifier to review.</param>
        /// <param name="request">The review decision and optional notes.</param>
        /// <returns>No content on success, or an error response.</returns>
        /// <response code="200">Certification reviewed successfully.</response>
        /// <response code="400">Validation failed.</response>
        /// <response code="404">Certification not found.</response>
        [HttpPut(RouteConstants.AdminCertificationReview)]
        [SwaggerOperation(Summary = "Approve or reject a worker certification document")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ReviewAsync(
            int certificationId,
            [FromBody] AdminCertificationReviewRequestDto request)
        {
            var result = await adminCertificationService.ReviewAsync(certificationId, request);
            return this.StatusCode(result.Validation.Code, result);
        }
    }
}
