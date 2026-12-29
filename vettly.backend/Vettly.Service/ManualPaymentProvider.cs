// <copyright file="ManualPaymentProvider.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using System.Security.Cryptography;
    using System.Text;
    using System.Text.Json;
    using Microsoft.Extensions.Options;
    using Vettly.Dto.Configuration;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;
    using Vettly.Enums;
    using Vettly.Interface.Services;

    /// <summary>
    /// Local provider adapter used until a real provider package is configured.
    /// Business services depend only on IPaymentProvider, so this can be replaced later.
    /// </summary>
    internal class ManualPaymentProvider(IOptions<AppSettings> options) : IPaymentProvider
    {
        /// <summary>Gets the provider name used for routing and storage.</summary>
        public string Name => "manual";

        /// <inheritdoc/>
        public Task<ProviderPaymentResultDto> CreatePaymentAsync(ProviderPaymentRequestDto request, CancellationToken cancellationToken = default)
        {
            var providerReference = $"manual_{request.PaymentReference}";
            var baseUrl = options.Value.Payments.CheckoutBaseUrl.TrimEnd('/');

            return Task.FromResult(new ProviderPaymentResultDto
            {
                ProviderReference = providerReference,
                ProviderTransactionId = providerReference,
                PaymentUrl = $"{baseUrl}/{request.PaymentReference}",
                ProviderStatus = "created",
            });
        }

        /// <inheritdoc/>
        public Task<bool> ValidateWebhookAsync(PaymentWebhookRequestDto request, CancellationToken cancellationToken = default)
        {
            var secret = options.Value.Payments.WebhookSecret;
            if (string.IsNullOrWhiteSpace(secret) || string.IsNullOrWhiteSpace(request.Signature))
            {
                return Task.FromResult(false);
            }

            var expected = Convert.ToHexString(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(request.Payload))).ToLowerInvariant();
            return Task.FromResult(CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(request.Signature.ToLowerInvariant())));
        }

        /// <inheritdoc/>
        public Task<ProviderWebhookResultDto> ParseWebhookAsync(PaymentWebhookRequestDto request, CancellationToken cancellationToken = default)
        {
            using var document = JsonDocument.Parse(request.Payload);
            var root = document.RootElement;
            var statusText = GetString(root, "status");

            return Task.FromResult(new ProviderWebhookResultDto
            {
                EventId = string.IsNullOrWhiteSpace(request.EventId) ? GetString(root, "eventId") : request.EventId,
                PaymentReference = GetString(root, "paymentReference"),
                ProviderReference = GetString(root, "providerReference"),
                ProviderTransactionId = GetString(root, "providerTransactionId"),
                ProviderStatus = statusText,
                PaymentStatus = MapStatus(statusText),
                PaidAt = DateTime.UtcNow,
                FailureReason = GetString(root, "failureReason"),
            });
        }

        /// <inheritdoc/>
        public Task<ProviderWebhookResultDto> VerifyPaymentAsync(string providerReference, CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException("The manual payment provider does not support direct transaction verification.");
        }

        private static string GetString(JsonElement root, string name)
        {
            return root.TryGetProperty(name, out var value) ? value.GetString() ?? string.Empty : string.Empty;
        }

        private static PaymentStatus MapStatus(string status)
        {
            return status.ToLowerInvariant() switch
            {
                "paid" or "completed" or "success" => PaymentStatus.Completed,
                "failed" => PaymentStatus.Failed,
                "cancelled" or "canceled" => PaymentStatus.Cancelled,
                "refunded" => PaymentStatus.Refunded,
                _ => PaymentStatus.Processing,
            };
        }
    }
}
