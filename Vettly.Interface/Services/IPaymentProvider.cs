// <copyright file="IPaymentProvider.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;

    /// <summary>
    /// Provider-neutral contract for creating checkout sessions and validating webhook events.
    /// </summary>
    public interface IPaymentProvider
    {
        string Name { get; }

        Task<ProviderPaymentResultDto> CreatePaymentAsync(ProviderPaymentRequestDto request, CancellationToken cancellationToken = default);

        Task<bool> ValidateWebhookAsync(PaymentWebhookRequestDto request, CancellationToken cancellationToken = default);

        Task<ProviderWebhookResultDto> ParseWebhookAsync(PaymentWebhookRequestDto request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Queries the provider directly to retrieve the current status of a transaction.
        /// </summary>
        /// <param name="providerReference">The provider-assigned transaction reference to look up.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>A normalised result describing the current transaction state.</returns>
        Task<ProviderWebhookResultDto> VerifyPaymentAsync(string providerReference, CancellationToken cancellationToken = default);
    }
}
