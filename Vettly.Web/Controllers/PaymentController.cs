// <copyright file="PaymentController.cs" company="Vettly Powered by Jindi Holdings">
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
    /// Exposes provider-agnostic payment creation, retry, status, and webhook endpoints.
    /// </summary>
    [ApiController]
    [Route(RouteConstants.PaymentControlerBase)]
    public class PaymentController(IPaymentService paymentService, IWebHostEnvironment env) : ControllerBase
    {
        /// <summary>Creates a pay-per-profile unlock checkout for an employer.</summary>
        /// <param name="request">Worker profile and pricing details for the unlock.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The created payment checkout.</returns>
        [HttpPost(RouteConstants.PaymentProfileUnlock)]
        [Authorize(Policy = AuthPolicyConstants.EmployerAccountOnly)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<PaymentResponseDto>))]
        public async Task<IActionResult> CreateProfileUnlockPayment(CreateProfileUnlockPaymentRequestDto request, CancellationToken cancellationToken)
        {
            var response = await paymentService.CreateProfileUnlockPayment(request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Creates a worker verification fee checkout.</summary>
        /// <param name="request">Occupation and billing plan details for the verification payment.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The created payment checkout.</returns>
        [HttpPost(RouteConstants.PaymentVerification)]
        [Authorize(Policy = AuthPolicyConstants.WorkerOnly)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<PaymentResponseDto>))]
        public async Task<IActionResult> CreateVerificationPayment(CreateVerificationPaymentRequestDto request, CancellationToken cancellationToken)
        {
            var response = await paymentService.CreateVerificationPayment(request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Returns the payment record for the given reference.</summary>
        /// <param name="paymentReference">The internal payment reference identifier.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The matching payment record.</returns>
        [HttpGet(RouteConstants.PaymentByReference)]
        [Authorize]
        [ProducesResponseType(200, Type = typeof(ResponseDto<PaymentResponseDto>))]
        public async Task<IActionResult> GetPayment(string paymentReference, CancellationToken cancellationToken)
        {
            var response = await paymentService.GetPayment(paymentReference, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Triggers an admin-initiated payment retry; restricted to admins.</summary>
        /// <param name="paymentReference">The internal payment reference to retry.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The result of the retry operation.</returns>
        [HttpPost(RouteConstants.PaymentRetry)]
        [Authorize(Policy = AuthPolicyConstants.AdminOnly)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<AdminPaymentRetryItemDto>))]
        public async Task<IActionResult> RetryPayment(string paymentReference, CancellationToken cancellationToken)
        {
            var response = await paymentService.AdminRetryPayment(paymentReference, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Retries a failed profile-unlock payment for the authenticated employer.</summary>
        /// <param name="paymentReference">The internal payment reference to retry.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The retried payment record.</returns>
        [HttpPost(RouteConstants.PaymentProfileUnlockRetry)]
        [Authorize(Policy = AuthPolicyConstants.EmployerAccountOnly)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<PaymentResponseDto>))]
        public async Task<IActionResult> RetryProfileUnlockPayment(string paymentReference, CancellationToken cancellationToken)
        {
            var response = await paymentService.RetryPayment(paymentReference, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Returns the paginated admin payment retry queue; restricted to admins.</summary>
        /// <param name="request">Pagination and status filter parameters.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The paginated payment retry queue.</returns>
        [HttpGet(RouteConstants.PaymentRetryQueue)]
        [Authorize(Policy = AuthPolicyConstants.AdminOnly)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<AdminPaymentRetryQueueResponseDto>))]
        public async Task<IActionResult> GetRetryQueue([FromQuery] AdminPaymentRetryQueueQueryDto request, CancellationToken cancellationToken)
        {
            var response = await paymentService.GetRetryQueue(request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Queries the payment provider directly to fetch and apply the current transaction status.
        /// Only available in the Development environment — returns 403 in all other environments.
        /// </summary>
        /// <param name="paymentReference">The internal payment reference to verify.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated payment record after applying the provider's current status.</returns>
        /// <response code="200">Payment status fetched and applied successfully.</response>
        /// <response code="403">Not available outside the Development environment, or caller does not own the payment.</response>
        /// <response code="404">No payment found with the given reference.</response>
        [HttpPost(RouteConstants.PaymentDevVerify)]
        [Authorize]
        [ProducesResponseType(200, Type = typeof(ResponseDto<PaymentResponseDto>))]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DevVerifyPayment(string paymentReference, CancellationToken cancellationToken)
        {
            if (!env.IsDevelopment())
            {
                return this.Forbid();
            }

            var response = await paymentService.DevVerifyPaymentAsync(paymentReference, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Reconciles a returned payment by checking the current transaction status with the provider.
        /// This is safe for production because the authenticated caller must own the payment, and the
        /// provider response is matched against the stored payment reference before side effects are applied.
        /// </summary>
        /// <param name="paymentReference">The internal payment reference to verify.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated payment record after reconciling its status.</returns>
        [HttpPost(RouteConstants.PaymentVerify)]
        [Authorize]
        [ProducesResponseType(200, Type = typeof(ResponseDto<PaymentResponseDto>))]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> VerifyPayment(string paymentReference, CancellationToken cancellationToken)
        {
            var response = await paymentService.VerifyPaymentAsync(paymentReference, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Receives and processes a payment provider webhook callback.
        /// </summary>
        /// <param name="provider">The name of the payment provider sending the callback.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The result of processing the webhook.</returns>
        [HttpPost(RouteConstants.PaymentWebhook)]
        [AllowAnonymous]
        [ProducesResponseType(200, Type = typeof(ResponseDto<PaymentWebhookResponseDto>))]
        public async Task<IActionResult> ProcessWebhook(string provider, CancellationToken cancellationToken)
        {
            using var reader = new StreamReader(this.Request.Body);
            var payload = await reader.ReadToEndAsync(cancellationToken);
            var request = new PaymentWebhookRequestDto
            {
                Provider = provider,
                Payload = payload,
                Signature = this.Request.Headers["X-Paystack-Signature"].FirstOrDefault() ?? string.Empty,
                EventId = this.Request.Headers["X-Paystack-Event-Id"].FirstOrDefault() ?? string.Empty,
            };

            var response = await paymentService.ProcessWebhook(request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }
    }
}
