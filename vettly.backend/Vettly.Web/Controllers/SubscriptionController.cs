// <copyright file="SubscriptionController.cs" company="Vettly Powered by Jindi Holdings">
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
    /// Exposes employer subscription checkout and lifecycle reads.
    /// </summary>
    [ApiController]
    [Authorize(Policy = AuthPolicyConstants.EmployerAccountOnly)]
    [Route(RouteConstants.SubscriptionControlerBase)]
    public class SubscriptionController(ISubscriptionService subscriptionService, IPaymentService paymentService) : ControllerBase
    {
        /// <summary>Creates a new employer subscription checkout session.</summary>
        /// <param name="request">Subscription plan and payment provider details.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The created subscription payment checkout.</returns>
        [HttpPost(RouteConstants.SubscriptionPayments)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<PaymentResponseDto>))]
        public async Task<IActionResult> CreateSubscriptionPayment(CreateSubscriptionPaymentRequestDto request, CancellationToken cancellationToken)
        {
            var response = await subscriptionService.CreateSubscriptionPayment(request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Returns all available subscription plans and the employer's current active subscription.</summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The available plans and the employer's current subscription.</returns>
        [HttpGet]
        [ProducesResponseType(200, Type = typeof(ResponseDto<SubscriptionPlansResponseDto>))]
        public async Task<IActionResult> GetPlans(CancellationToken cancellationToken)
        {
            var response = await subscriptionService.GetPlans(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Returns all subscriptions for the authenticated employer.</summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The authenticated employer's subscriptions.</returns>
        [HttpGet("mine")]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<SubscriptionResponseDto>>))]
        public async Task<IActionResult> GetMySubscriptions(CancellationToken cancellationToken)
        {
            var response = await subscriptionService.GetMySubscriptions(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Retries a failed subscription payment for the authenticated employer.</summary>
        /// <param name="paymentReference">The internal payment reference to retry.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The retried subscription payment.</returns>
        [HttpPost(RouteConstants.SubscriptionPaymentRetry)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<PaymentResponseDto>))]
        public async Task<IActionResult> RetrySubscriptionPayment(string paymentReference, CancellationToken cancellationToken)
        {
            var response = await paymentService.RetryPayment(paymentReference, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Switches the authenticated employer's active subscription to a different plan.
        /// </summary>
        /// <param name="request">The target plan, provider, and idempotency key.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The created change payment with its checkout URL.</returns>
        /// <response code="200">Change payment created.</response>
        /// <response code="404">No active subscription to change.</response>
        /// <response code="409">Already on the requested plan or a change is already pending.</response>
        [HttpPost(RouteConstants.SubscriptionChange)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<PaymentResponseDto>))]
        public async Task<IActionResult> ChangePlanAsync([FromBody] ChangeSubscriptionPlanRequestDto request, CancellationToken cancellationToken)
        {
            var response = await subscriptionService.ChangePlanAsync(request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }
    }
}
