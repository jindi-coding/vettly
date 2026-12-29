// <copyright file="HiringController.cs" company="Vettly Powered by Jindi Holdings">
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
    /// Exposes employer and worker hiring workflow endpoints.
    /// </summary>
    [ApiController]
    [Authorize]
    [Route(RouteConstants.HiringControlerBase)]
    public class HiringController(IHiringService hiringService, IEngagementReviewCycleService reviewCycleService) : ControllerBase
    {
        /// <summary>
        /// Submits a new hire request from the authenticated employer to a worker.
        /// </summary>
        /// <param name="request">Hire request details including worker ID, occupation, and proposed terms.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The created hire request with its initial status.</returns>
        /// <response code="201">Hire request created successfully.</response>
        /// <response code="400">Validation failed or worker is not available.</response>
        /// <response code="403">Caller is not an active employer.</response>
        [Authorize(Policy = AuthPolicyConstants.EmployerAccountOnly)]
        [HttpPost(RouteConstants.HiringEmployerRequests)]
        [ProducesResponseType(201, Type = typeof(ResponseDto<HireRequestResponseDto>))]
        [ProducesResponseType(400)]
        [ProducesResponseType(403)]
        public async Task<ActionResult<ResponseDto<HireRequestResponseDto>>> CreateHireRequest([FromBody] CreateHireRequestDto request, CancellationToken cancellationToken)
        {
            var response = await hiringService.CreateHireRequest(request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns a paginated list of hire requests for the authenticated employer's dashboard.
        /// </summary>
        /// <param name="request">Pagination and status filter parameters.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Paged hire request dashboard items.</returns>
        /// <response code="200">Hire requests returned successfully.</response>
        /// <response code="403">Caller is not an active employer.</response>
        [Authorize(Policy = AuthPolicyConstants.EmployerAccountOnly)]
        [HttpGet(RouteConstants.HiringEmployerRequests)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<EmployerHireRequestDashboardResponseDto>))]
        [ProducesResponseType(403)]
        public async Task<ActionResult<ResponseDto<EmployerHireRequestDashboardResponseDto>>> GetEmployerHireRequests([FromQuery] EmployerHireRequestQueryDto request, CancellationToken cancellationToken)
        {
            var response = await hiringService.GetEmployerHireRequests(request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns a paginated list of incoming hire requests for the authenticated worker.
        /// </summary>
        /// <param name="request">Pagination and status filter parameters.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Paged hire request inbox items.</returns>
        /// <response code="200">Hire requests returned successfully.</response>
        /// <response code="403">Caller is not an active worker.</response>
        [Authorize(Policy = AuthPolicyConstants.WorkerOnly)]
        [HttpGet(RouteConstants.HiringWorkerRequests)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<WorkerHireRequestInboxResponseDto>))]
        [ProducesResponseType(403)]
        public async Task<ActionResult<ResponseDto<WorkerHireRequestInboxResponseDto>>> GetWorkerHireRequests([FromQuery] WorkerHireRequestQueryDto request, CancellationToken cancellationToken)
        {
            var response = await hiringService.GetWorkerHireRequests(request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Accepts a pending hire request on behalf of the authenticated worker.
        /// </summary>
        /// <param name="hireRequestId">The hire request to accept.</param>
        /// <param name="request">Optional acceptance notes.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated hire request.</returns>
        /// <response code="200">Hire request accepted.</response>
        /// <response code="400">Transition not permitted from the current status.</response>
        /// <response code="403">Caller is not the worker on this request.</response>
        [Authorize(Policy = AuthPolicyConstants.WorkerOnly)]
        [HttpPost(RouteConstants.HiringAcceptRequest)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<HireRequestResponseDto>))]
        [ProducesResponseType(400)]
        [ProducesResponseType(403)]
        public async Task<ActionResult<ResponseDto<HireRequestResponseDto>>> AcceptHireRequest(int hireRequestId, [FromBody] HireRequestDecisionDto request, CancellationToken cancellationToken)
        {
            var response = await hiringService.AcceptHireRequest(hireRequestId, request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Rejects a pending hire request on behalf of the authenticated worker.
        /// </summary>
        /// <param name="hireRequestId">The hire request to reject.</param>
        /// <param name="request">Rejection reason.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated hire request.</returns>
        /// <response code="200">Hire request rejected.</response>
        /// <response code="400">Transition not permitted from the current status.</response>
        /// <response code="403">Caller is not the worker on this request.</response>
        [Authorize(Policy = AuthPolicyConstants.WorkerOnly)]
        [HttpPost(RouteConstants.HiringRejectRequest)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<HireRequestResponseDto>))]
        [ProducesResponseType(400)]
        [ProducesResponseType(403)]
        public async Task<ActionResult<ResponseDto<HireRequestResponseDto>>> RejectHireRequest(int hireRequestId, [FromBody] HireRequestDecisionDto request, CancellationToken cancellationToken)
        {
            var response = await hiringService.RejectHireRequest(hireRequestId, request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Starts hiring for an accepted hire request, creating the hiring contract.
        /// </summary>
        /// <param name="hireRequestId">The accepted hire request to start.</param>
        /// <param name="request">Hiring start parameters including terms and start date.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated hire request with active contract.</returns>
        /// <response code="200">Hiring started successfully.</response>
        /// <response code="400">Transition not permitted from the current status.</response>
        /// <response code="403">Caller is not the employer on this request.</response>
        [Authorize(Policy = AuthPolicyConstants.EmployerAccountOnly)]
        [HttpPost(RouteConstants.HiringStart)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<HireRequestResponseDto>))]
        [ProducesResponseType(400)]
        [ProducesResponseType(403)]
        public async Task<ActionResult<ResponseDto<HireRequestResponseDto>>> StartHiring(int hireRequestId, [FromBody] StartHiringRequestDto? request, CancellationToken cancellationToken)
        {
            var response = await hiringService.StartHiring(hireRequestId, request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Expires all overdue pending hire requests; restricted to admin.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>List of expired hire requests.</returns>
        /// <response code="200">Expiry sweep completed.</response>
        /// <response code="403">Caller is not an admin.</response>
        [Authorize(Policy = AuthPolicyConstants.AdminOnly)]
        [HttpPost(RouteConstants.HiringExpireRequests)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<HireRequestResponseDto>>))]
        [ProducesResponseType(403)]
        public async Task<ActionResult<ResponseDto<List<HireRequestResponseDto>>>> ExpireHireRequests(CancellationToken cancellationToken)
        {
            var response = await hiringService.ExpireHireRequests(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Marks a started hire engagement as completed, unlocking rating eligibility for both parties.
        /// </summary>
        /// <param name="hireRequestId">The hire request to complete.</param>
        /// <param name="request">Optional completion notes.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated hire request.</returns>
        /// <response code="200">Engagement completed successfully.</response>
        /// <response code="400">Transition not permitted from the current status.</response>
        /// <response code="403">Caller is not the employer on this request.</response>
        [Authorize(Policy = AuthPolicyConstants.EmployerAccountOnly)]
        [HttpPost(RouteConstants.HiringComplete)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<HireRequestResponseDto>))]
        [ProducesResponseType(400)]
        [ProducesResponseType(403)]
        public async Task<ActionResult<ResponseDto<HireRequestResponseDto>>> CompleteHireRequest(int hireRequestId, [FromBody] CompleteHireRequestDto? request, CancellationToken cancellationToken)
        {
            var response = await hiringService.CompleteHireRequest(hireRequestId, request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns all monthly review cycles for a long-running hire engagement.
        /// </summary>
        /// <param name="hireRequestId">The hire request whose cycles to retrieve.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Ordered list of review cycles.</returns>
        /// <response code="200">Review cycles returned successfully.</response>
        [Authorize(Policy = AuthPolicyConstants.ActiveAccountOnly)]
        [HttpGet(RouteConstants.HiringReviewCycles)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<ReviewCycleResponseDto>>))]
        public async Task<ActionResult<ResponseDto<List<ReviewCycleResponseDto>>>> GetReviewCycles(int hireRequestId, CancellationToken cancellationToken)
        {
            var response = await reviewCycleService.GetCyclesAsync(hireRequestId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }
    }
}
