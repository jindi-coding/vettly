// <copyright file="WorkerBillingController.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Web.Controllers.Billing
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Swashbuckle.AspNetCore.Annotations;
    using Vettly.Dto;
    using Vettly.Dto.Requests.Billing;
    using Vettly.Dto.Response;
    using Vettly.Dto.Response.Billing;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Provides billing endpoints for authenticated workers, including verification access purchases,
    /// renewals, and pricing enquiries.
    /// </summary>
    /// <remarks>Base route is defined by RouteConstants.WorkerBillingControllerBase. All endpoints
    /// require the WorkerOnly policy. Responses are ResponseDto-wrapped and use validation-derived
    /// status codes.</remarks>
    /// <param name="workerBillingService">Service handling worker-specific billing operations.</param>
    /// <param name="billingService">Service handling shared billing operations such as dashboard retrieval.</param>
    [ApiController]
    [Route(RouteConstants.WorkerBillingControllerBase)]
    [Authorize(Policy = AuthPolicyConstants.WorkerOnly)]
    public class WorkerBillingController(
        IWorkerBillingService workerBillingService,
        IBillingService billingService) : ControllerBase
    {
        /// <summary>
        /// Retrieves the worker billing dashboard with verification access status and available plans.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The billing dashboard for the authenticated worker.</returns>
        /// <response code="200">Dashboard retrieved successfully.</response>
        /// <response code="401">Caller is not authenticated.</response>
        [HttpGet(RouteConstants.WorkerBillingDashboard)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<WorkerBillingDashboardResponseDto>))]
        [ProducesResponseType(401, Type = typeof(VoidResponse))]
        [SwaggerOperation(SwaggerOperationConstants.WORKERBILLINGGETDASHBOARDOPERATION, OperationId = nameof(GetDashboard))]
        public async Task<IActionResult> GetDashboard(CancellationToken cancellationToken)
        {
            var result = await billingService.GetWorkerBillingDashboardAsync(cancellationToken);
            return this.StatusCode(result.Validation.Code, result);
        }

        /// <summary>
        /// Purchases verification access for the authenticated worker.
        /// </summary>
        /// <param name="request">The billing plan and payment provider details for the verification purchase.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The initiated payment details including the provider redirect URL.</returns>
        /// <response code="201">Payment initiated successfully.</response>
        /// <response code="400">Validation failed or the worker already has active verification access.</response>
        [HttpPost(RouteConstants.WorkerBillingVerificationAccess)]
        [ProducesResponseType(201, Type = typeof(ResponseDto<PaymentResponseDto>))]
        [ProducesResponseType(400, Type = typeof(VoidResponse))]
        [SwaggerOperation(SwaggerOperationConstants.WORKERBILLINGPURCHASEVERIFICATIONACCESSOPERATION, OperationId = nameof(PurchaseVerificationAccess))]
        public async Task<IActionResult> PurchaseVerificationAccess(CreateWorkerVerificationPaymentRequestDto request, CancellationToken cancellationToken)
        {
            var result = await workerBillingService.PurchaseVerificationAccessAsync(request, cancellationToken);
            return this.StatusCode(result.Validation.Code, result);
        }

        /// <summary>
        /// Renews the worker's existing verification access.
        /// </summary>
        /// <param name="request">The access record to renew and the payment provider to use.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The initiated renewal payment details.</returns>
        /// <response code="201">Renewal payment initiated successfully.</response>
        /// <response code="400">Validation failed or the access record does not belong to the caller.</response>
        [HttpPost(RouteConstants.WorkerBillingRenewAccess)]
        [ProducesResponseType(201, Type = typeof(ResponseDto<PaymentResponseDto>))]
        [ProducesResponseType(400, Type = typeof(VoidResponse))]
        [SwaggerOperation(SwaggerOperationConstants.WORKERBILLINGRENEWACCESSOPERATION, OperationId = nameof(RenewAccess))]
        public async Task<IActionResult> RenewAccess(RenewWorkerAccessRequestDto request, CancellationToken cancellationToken)
        {
            var result = await workerBillingService.RenewAccessAsync(request, cancellationToken);
            return this.StatusCode(result.Validation.Code, result);
        }

        /// <summary>
        /// Retrieves the full verification access history for the authenticated worker.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The list of all access periods, including expired ones.</returns>
        /// <response code="200">History retrieved successfully.</response>
        [HttpGet(RouteConstants.WorkerBillingAccessHistory)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<WorkerAccessResponseDto>>))]
        [SwaggerOperation(SwaggerOperationConstants.WORKERBILLINGGETACCESSHISTORYOPERATION, OperationId = nameof(GetAccessHistory))]
        public async Task<IActionResult> GetAccessHistory(CancellationToken cancellationToken)
        {
            var result = await workerBillingService.GetMyAccessHistoryAsync(cancellationToken);
            return this.StatusCode(result.Validation.Code, result);
        }

        /// <summary>
        /// Checks whether the authenticated worker currently has active verification access.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>True when the worker has an active, non-expired access period; false otherwise.</returns>
        /// <response code="200">Check completed successfully.</response>
        [HttpGet(RouteConstants.WorkerBillingHasActiveAccess)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<bool>))]
        [SwaggerOperation(SwaggerOperationConstants.WORKERBILLINGHASACTIVEACCESSOPERATION, OperationId = nameof(HasActiveAccess))]
        public async Task<IActionResult> HasActiveAccess(CancellationToken cancellationToken)
        {
            var result = await workerBillingService.HasActiveAccessAsync(cancellationToken);
            return this.StatusCode(result.Validation.Code, result);
        }

        /// <summary>
        /// Returns the itemised verification pricing for the worker's occupation before payment is initiated.
        /// </summary>
        /// <param name="profileOccupationId">Target a specific occupation; uses the highest-demand-score occupation when omitted.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The pricing breakdown showing the base fee and per-check line items, or null when no pricing is configured.</returns>
        /// <response code="200">Pricing breakdown returned successfully.</response>
        /// <response code="404">No occupation pricing configured for the worker's occupation.</response>
        [HttpGet(RouteConstants.WorkerBillingVerificationPricing)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<VerificationPricingBreakdownResponseDto>))]
        [ProducesResponseType(404, Type = typeof(VoidResponse))]
        [SwaggerOperation(SwaggerOperationConstants.WORKERBILLINGGETVERIFICATIONPRICINGOPERATION, OperationId = nameof(GetVerificationPricing))]
        public async Task<IActionResult> GetVerificationPricing([FromQuery] int? profileOccupationId, CancellationToken cancellationToken)
        {
            var result = await workerBillingService.GetVerificationPricingAsync(profileOccupationId, cancellationToken);
            return this.StatusCode(result.Validation.Code, result);
        }
    }
}
