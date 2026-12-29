// <copyright file="ISubscriptionService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;

    /// <summary>
    /// Coordinates employer subscription checkout and subscription lifecycle reads.
    /// </summary>
    public interface ISubscriptionService
    {
        Task<ResponseDto<PaymentResponseDto>> CreateSubscriptionPayment(CreateSubscriptionPaymentRequestDto request, CancellationToken cancellationToken = default);

        Task<ResponseDto<SubscriptionPlansResponseDto>> GetPlans(CancellationToken cancellationToken = default);

        Task<ResponseDto<List<SubscriptionResponseDto>>> GetMySubscriptions(CancellationToken cancellationToken = default);

        /// <summary>
        /// Switches the caller's active subscription to a different plan, returning the checkout payment.
        /// </summary>
        /// <param name="request">The target plan, provider, and idempotency key.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The created change payment, or a validation result when the switch is not allowed.</returns>
        Task<ResponseDto<PaymentResponseDto>> ChangePlanAsync(ChangeSubscriptionPlanRequestDto request, CancellationToken cancellationToken = default);
    }
}
