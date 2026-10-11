// <copyright file="ReviewDisputeController.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Web.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Exposes endpoints for creating and moderating review disputes.
    /// </summary>
    [ApiController]
    [Authorize]
    [Route(RouteConstants.ReviewDisputeControllerBase)]
    public class ReviewDisputeController(IReviewDisputeService reviewDisputeService) : ControllerBase
    {
        /// <summary>
        /// Opens a new dispute against an existing rating.
        /// </summary>
        /// <param name="request">Dispute payload including reason and description.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The created dispute record.</returns>
        /// <response code="200">Dispute created successfully.</response>
        /// <response code="400">Validation failed or duplicate dispute exists.</response>
        [Authorize(Policy = AuthPolicyConstants.ActiveAccountOnly)]
        [HttpPost]
        [ProducesResponseType(200, Type = typeof(ResponseDto<ReviewDisputeResponseDto>))]
        [ProducesResponseType(400)]
        public async Task<ActionResult<ResponseDto<ReviewDisputeResponseDto>>> CreateDispute([FromBody] CreateReviewDisputeDto request, CancellationToken cancellationToken)
        {
            var response = await reviewDisputeService.CreateDisputeAsync(request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns all disputes raised by the authenticated user.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>List of the caller's disputes.</returns>
        /// <response code="200">Disputes returned successfully.</response>
        [Authorize(Policy = AuthPolicyConstants.ActiveAccountOnly)]
        [HttpGet(RouteConstants.ReviewDisputeMy)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<ReviewDisputeResponseDto>>))]
        public async Task<ActionResult<ResponseDto<List<ReviewDisputeResponseDto>>>> GetMyDisputes(CancellationToken cancellationToken)
        {
            var response = await reviewDisputeService.GetMyDisputesAsync(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns all disputes for admin review.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>All dispute records.</returns>
        /// <response code="200">Disputes returned successfully.</response>
        [Authorize(Policy = AuthPolicyConstants.AdminOnly)]
        [HttpGet(RouteConstants.ReviewDisputeAdminAll)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<ReviewDisputeResponseDto>>))]
        public async Task<ActionResult<ResponseDto<List<ReviewDisputeResponseDto>>>> GetAllDisputes(CancellationToken cancellationToken)
        {
            var response = await reviewDisputeService.GetAllDisputesAsync(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Resolves a dispute and optionally removes the associated review.
        /// </summary>
        /// <param name="disputeId">The dispute to resolve.</param>
        /// <param name="request">Admin resolution payload.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated dispute record.</returns>
        /// <response code="200">Dispute resolved successfully.</response>
        /// <response code="404">Dispute not found.</response>
        [Authorize(Policy = AuthPolicyConstants.AdminOnly)]
        [HttpPut(RouteConstants.ReviewDisputeAdminResolve)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<ReviewDisputeResponseDto>))]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ResponseDto<ReviewDisputeResponseDto>>> ResolveDispute(int disputeId, [FromBody] ResolveDisputeRequestDto request, CancellationToken cancellationToken)
        {
            var response = await reviewDisputeService.ResolveDisputeAsync(disputeId, request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }
    }
}
