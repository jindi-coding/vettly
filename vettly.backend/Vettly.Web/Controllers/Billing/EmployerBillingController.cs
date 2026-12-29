// <copyright file="EmployerBillingController.cs" company="Vettly Powered by Jindi Holdings">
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
    /// Provides billing endpoints for authenticated employers, including subscription management,
    /// unlock credit purchases, and worker profile unlocking.
    /// </summary>
    /// <remarks>Base route is defined by RouteConstants.EmployerBillingControllerBase. All endpoints
    /// require the EmployerAccountOnly policy. Responses are ResponseDto-wrapped and use validation-derived
    /// status codes.</remarks>
    /// <param name="employerBillingService">Service handling employer-specific billing operations.</param>
    /// <param name="billingService">Service handling shared billing operations such as dashboard retrieval.</param>
    [ApiController]
    [Route(RouteConstants.EmployerBillingControllerBase)]
    [Authorize(Policy = AuthPolicyConstants.EmployerAccountOnly)]
    public class EmployerBillingController(
        IEmployerBillingService employerBillingService,
        IBillingService billingService) : ControllerBase
    {
        /// <summary>
        /// Retrieves the employer billing dashboard with subscription status, unlock credits, and available plans.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The billing dashboard for the authenticated employer.</returns>
        /// <response code="200">Dashboard retrieved successfully.</response>
        /// <response code="401">Caller is not authenticated.</response>
        [HttpGet(RouteConstants.EmployerBillingDashboard)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<BillingDashboardResponseDto>))]
        [ProducesResponseType(401, Type = typeof(VoidResponse))]
        [SwaggerOperation(SwaggerOperationConstants.EMPLOYERBILLINGGETDASHBOARDOPERATION, OperationId = nameof(GetDashboard))]
        public async Task<IActionResult> GetDashboard(CancellationToken cancellationToken)
        {
            var result = await billingService.GetEmployerBillingDashboardAsync(cancellationToken);
            return this.StatusCode(result.Validation.Code, result);
        }

        /// <summary>
        /// Creates a new employer subscription with payment.
        /// </summary>
        /// <param name="request">The billing plan and payment provider details for the new subscription.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The initiated payment details including the provider redirect URL.</returns>
        /// <response code="201">Subscription created and payment initiated successfully.</response>
        /// <response code="400">Validation failed or a pending subscription already exists.</response>
        [HttpPost(RouteConstants.EmployerBillingSubscription)]
        [ProducesResponseType(201, Type = typeof(ResponseDto<PaymentResponseDto>))]
        [ProducesResponseType(400, Type = typeof(VoidResponse))]
        [SwaggerOperation(SwaggerOperationConstants.EMPLOYERBILLINGCREATESUBSCRIPTIONOPERATION, OperationId = nameof(CreateSubscription))]
        public async Task<IActionResult> CreateSubscription(CreateEmployerSubscriptionRequestDto request, CancellationToken cancellationToken)
        {
            var result = await employerBillingService.CreateSubscriptionAsync(request, cancellationToken);
            return this.StatusCode(result.Validation.Code, result);
        }

        /// <summary>
        /// Renews an existing employer subscription.
        /// </summary>
        /// <param name="request">The subscription to renew and the payment provider to use.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The initiated renewal payment details.</returns>
        /// <response code="201">Renewal payment initiated successfully.</response>
        /// <response code="400">Subscription is not in a renewable state.</response>
        [HttpPost(RouteConstants.EmployerBillingSubscriptionRenew)]
        [ProducesResponseType(201, Type = typeof(ResponseDto<PaymentResponseDto>))]
        [ProducesResponseType(400, Type = typeof(VoidResponse))]
        [SwaggerOperation(SwaggerOperationConstants.EMPLOYERBILLINGRENEWSUBSCRIPTIONOPERATION, OperationId = nameof(RenewSubscription))]
        public async Task<IActionResult> RenewSubscription(RenewEmployerSubscriptionRequestDto request, CancellationToken cancellationToken)
        {
            var result = await employerBillingService.RenewSubscriptionAsync(request, cancellationToken);
            return this.StatusCode(result.Validation.Code, result);
        }

        /// <summary>
        /// Purchases unlock credits for the employer.
        /// </summary>
        /// <param name="request">The unlock package and payment provider to use.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The initiated payment details.</returns>
        /// <response code="201">Payment initiated successfully.</response>
        /// <response code="400">Validation failed or the selected plan is not an unlock package.</response>
        [HttpPost(RouteConstants.EmployerBillingUnlockCredits)]
        [ProducesResponseType(201, Type = typeof(ResponseDto<PaymentResponseDto>))]
        [ProducesResponseType(400, Type = typeof(VoidResponse))]
        [SwaggerOperation(SwaggerOperationConstants.EMPLOYERBILLINGPURCHASEUNLOCKCREDITSOPERATION, OperationId = nameof(PurchaseUnlockCredits))]
        public async Task<IActionResult> PurchaseUnlockCredits(PurchaseUnlockCreditsRequestDto request, CancellationToken cancellationToken)
        {
            var result = await employerBillingService.PurchaseUnlockCreditsAsync(request, cancellationToken);
            return this.StatusCode(result.Validation.Code, result);
        }

        /// <summary>
        /// Purchases hire credits for the employer.
        /// </summary>
        /// <param name="request">The hire credit package and payment provider to use.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The initiated payment details.</returns>
        /// <response code="201">Payment initiated successfully.</response>
        /// <response code="400">Validation failed or the selected plan is not a hire credit package.</response>
        [HttpPost(RouteConstants.EmployerBillingHireCredits)]
        [ProducesResponseType(201, Type = typeof(ResponseDto<PaymentResponseDto>))]
        [ProducesResponseType(400, Type = typeof(VoidResponse))]
        public async Task<IActionResult> PurchaseHireCredits(PurchaseHireCreditsRequestDto request, CancellationToken cancellationToken)
        {
            var result = await employerBillingService.PurchaseHireCreditsAsync(request, cancellationToken);
            return this.StatusCode(result.Validation.Code, result);
        }

        /// <summary>
        /// Retrieves the employer's current unlock credit pools.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The list of active and expired unlock credit pools for the authenticated employer.</returns>
        /// <response code="200">Credits retrieved successfully.</response>
        [HttpGet(RouteConstants.EmployerBillingUnlockCredits)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<UnlockCreditsResponseDto>>))]
        [SwaggerOperation(SwaggerOperationConstants.EMPLOYERBILLINGGETUNLOCKCREDITSOPERATION, OperationId = nameof(GetUnlockCredits))]
        public async Task<IActionResult> GetUnlockCredits(CancellationToken cancellationToken)
        {
            var result = await employerBillingService.GetMyUnlockCreditsAsync(cancellationToken);
            return this.StatusCode(result.Validation.Code, result);
        }

        /// <summary>
        /// Unlocks a worker profile using the employer's available unlock credits.
        /// </summary>
        /// <param name="request">The worker profile to unlock and an optional target occupation pricing ID.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The unlock record including remaining credits and expiry date.</returns>
        /// <response code="201">Worker profile unlocked successfully.</response>
        /// <response code="400">No available credits or the worker is already unlocked.</response>
        /// <response code="403">Employer is not permitted to unlock profiles.</response>
        [HttpPost(RouteConstants.EmployerBillingUnlockWorker)]
        [ProducesResponseType(201, Type = typeof(ResponseDto<UnlockProfileResponseDto>))]
        [ProducesResponseType(400, Type = typeof(VoidResponse))]
        [ProducesResponseType(403, Type = typeof(VoidResponse))]
        [SwaggerOperation(SwaggerOperationConstants.EMPLOYERBILLINGUNLOCKWORKEROPERATION, OperationId = nameof(UnlockWorkerProfile))]
        public async Task<IActionResult> UnlockWorkerProfile(UnlockWorkerProfileRequestDto request, CancellationToken cancellationToken)
        {
            var result = await employerBillingService.UnlockWorkerProfileAsync(request, cancellationToken);
            return this.StatusCode(result.Validation.Code, result);
        }

        /// <summary>
        /// Checks whether the employer has the credits required to unlock a specific worker profile.
        /// </summary>
        /// <param name="workerProfileId">The ID of the worker profile to check unlock eligibility for.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>True when the employer can unlock the profile; false otherwise.</returns>
        /// <response code="200">Eligibility check completed successfully.</response>
        [HttpGet(RouteConstants.EmployerBillingCanUnlock)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<bool>))]
        [SwaggerOperation(SwaggerOperationConstants.EMPLOYERBILLINGCANUNLOCKWORKEROPERATION, OperationId = nameof(CanUnlockWorker))]
        public async Task<IActionResult> CanUnlockWorker(int workerProfileId, CancellationToken cancellationToken)
        {
            var result = await employerBillingService.CanUnlockWorkerAsync(workerProfileId, cancellationToken);
            return this.StatusCode(result.Validation.Code, result);
        }

        /// <summary>
        /// Checks whether a worker profile is unlockable and whether profile view credits or payment are required.
        /// </summary>
        /// <param name="workerProfileId">The ID of the worker profile to check unlock eligibility for.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Detailed unlock eligibility and profile view credit information.</returns>
        /// <response code="200">Eligibility check completed successfully.</response>
        [HttpGet(RouteConstants.EmployerBillingCanUnlockDetails)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<CanUnlockWorkerResponseDto>))]
        [SwaggerOperation("Returns detailed profile unlock eligibility and profile view credit availability.", OperationId = nameof(CanUnlockWorkerDetails))]
        public async Task<IActionResult> CanUnlockWorkerDetails(int workerProfileId, CancellationToken cancellationToken)
        {
            var result = await employerBillingService.CanUnlockWorkerDetailsAsync(workerProfileId, cancellationToken);
            return this.StatusCode(result.Validation.Code, result);
        }

        /// <summary>
        /// Returns the most recent pending subscription payment for the authenticated employer.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The pending payment details, or null if no pending payment exists.</returns>
        /// <response code="200">Query succeeded; Data is null when no pending payment exists.</response>
        /// <response code="401">Caller is not authenticated.</response>
        [HttpGet(RouteConstants.EmployerBillingSubscriptionPendingPayment)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<PaymentResponseDto>))]
        [ProducesResponseType(401, Type = typeof(VoidResponse))]
        [SwaggerOperation(SwaggerOperationConstants.EMPLOYERBILLINGGETPENDINGPAYMENTOPERATION, OperationId = nameof(GetPendingSubscriptionPayment))]
        public async Task<IActionResult> GetPendingSubscriptionPayment(CancellationToken cancellationToken)
        {
            var result = await employerBillingService.GetPendingSubscriptionPaymentAsync(cancellationToken);
            return this.StatusCode(result.Validation.Code, result);
        }

        /// <summary>
        /// Retrieves the full subscription history for the authenticated employer.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The list of all subscriptions, including expired and pending ones.</returns>
        /// <response code="200">Subscriptions retrieved successfully.</response>
        [HttpGet(RouteConstants.EmployerBillingSubscriptions)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<EmployerSubscriptionResponseDto>>))]
        [SwaggerOperation(SwaggerOperationConstants.EMPLOYERBILLINGGETSUBSCRIPTIONSOPERATION, OperationId = nameof(GetSubscriptions))]
        public async Task<IActionResult> GetSubscriptions(CancellationToken cancellationToken)
        {
            var result = await employerBillingService.GetMySubscriptionsAsync(cancellationToken);
            return this.StatusCode(result.Validation.Code, result);
        }

        /// <summary>
        /// Retrieves the employer's recent worker-unlock transaction history.
        /// </summary>
        /// <param name="count">Maximum number of transactions to return; defaults to 20.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The list of recent unlock transactions ordered by most recent first.</returns>
        /// <response code="200">History retrieved successfully.</response>
        [HttpGet(RouteConstants.EmployerBillingUnlockHistory)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<ProfileUnlockTransactionResponseDto>>))]
        [SwaggerOperation(SwaggerOperationConstants.EMPLOYERBILLINGGETUNLOCKHISTORYOPERATION, OperationId = nameof(GetUnlockHistory))]
        public async Task<IActionResult> GetUnlockHistory([FromQuery] int count = 20, CancellationToken cancellationToken = default)
        {
            var result = await employerBillingService.GetUnlockHistoryAsync(count, cancellationToken);
            return this.StatusCode(result.Validation.Code, result);
        }
    }
}
