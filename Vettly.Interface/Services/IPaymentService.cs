// <copyright file="IPaymentService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;

    /// <summary>
    /// Coordinates payment creation, provider callbacks, retry state, and audit records.
    /// </summary>
    public interface IPaymentService
    {
        Task<ResponseDto<PaymentResponseDto>> CreateProfileUnlockPayment(CreateProfileUnlockPaymentRequestDto request, CancellationToken cancellationToken = default);

        Task<ResponseDto<PaymentResponseDto>> CreateVerificationPayment(CreateVerificationPaymentRequestDto request, CancellationToken cancellationToken = default);

        Task<ResponseDto<PaymentResponseDto>> GetPayment(string paymentReference, CancellationToken cancellationToken = default);

        Task<ResponseDto<PaymentResponseDto>> RetryPayment(string paymentReference, CancellationToken cancellationToken = default);

        Task<ResponseDto<AdminPaymentRetryItemDto>> AdminRetryPayment(string paymentReference, CancellationToken cancellationToken = default);

        Task<ResponseDto<PaymentWebhookResponseDto>> ProcessWebhook(PaymentWebhookRequestDto request, CancellationToken cancellationToken = default);

        Task<ResponseDto<AdminPaymentRetryQueueResponseDto>> GetRetryQueue(AdminPaymentRetryQueueQueryDto request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Queries the payment provider directly to fetch and apply the current transaction status.
        /// Intended for local development only where Paystack webhooks cannot reach localhost.
        /// </summary>
        /// <param name="paymentReference">The internal payment reference to verify.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated payment record after applying the provider's current status.</returns>
        Task<ResponseDto<PaymentResponseDto>> DevVerifyPaymentAsync(string paymentReference, CancellationToken cancellationToken = default);

        /// <summary>
        /// Reconciles a returned payment by querying the provider and applying the current transaction status.
        /// </summary>
        /// <param name="paymentReference">The internal payment reference to verify.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated payment record after applying the provider's current status.</returns>
        Task<ResponseDto<PaymentResponseDto>> VerifyPaymentAsync(string paymentReference, CancellationToken cancellationToken = default);
    }
}
