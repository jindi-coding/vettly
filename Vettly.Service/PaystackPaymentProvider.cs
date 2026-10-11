// <copyright file="PaystackPaymentProvider.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using System.Net.Http;
    using System.Net.Http.Headers;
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
    /// Paystack payment provider adapter implementing the provider-agnostic IPaymentProvider contract.
    /// Amounts are converted from ZAR to kobo (×100) as required by the Paystack API.
    /// Webhook signatures use HMAC-SHA512 with the Paystack secret key.
    /// </summary>
    internal sealed class PaystackPaymentProvider(
        IHttpClientFactory httpClientFactory,
        IOptions<AppSettings> options) : IPaymentProvider
    {
        private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

        /// <summary>Gets the provider name used for routing and storage.</summary>
        public string Name => "paystack";

        /// <inheritdoc/>
        public async Task<ProviderPaymentResultDto> CreatePaymentAsync(ProviderPaymentRequestDto request, CancellationToken cancellationToken = default)
        {
            var settings = options.Value.Paystack;
            var client = this.BuildClient(settings);

            var callbackUrl = !string.IsNullOrWhiteSpace(request.CallbackUrl)
                ? request.CallbackUrl
                : settings.CallbackUrl;

            var body = new
            {
                email = request.CustomerEmail,
                amount = ToKobo(request.Amount),
                reference = request.PaymentReference,
                currency = request.Currency,
                callback_url = callbackUrl,
                metadata = new
                {
                    payment_type = request.PaymentType.ToString(),
                    description = request.Description,
                    customer_name = request.CustomerName,
                },
            };

            var json = JsonSerializer.Serialize(body);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PostAsync("/transaction/initialize", content, cancellationToken);
            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException($"Paystack transaction initialisation failed ({(int)response.StatusCode}): {responseBody}");
            }

            using var doc = JsonDocument.Parse(responseBody);
            var data = doc.RootElement.GetProperty("data");

            return new ProviderPaymentResultDto
            {
                ProviderReference = data.GetProperty("reference").GetString() ?? request.PaymentReference,
                ProviderTransactionId = data.TryGetProperty("id", out var id) ? id.GetInt64().ToString() : string.Empty,
                PaymentUrl = data.GetProperty("authorization_url").GetString() ?? string.Empty,
                ProviderStatus = "pending",
            };
        }

        /// <inheritdoc/>
        public Task<bool> ValidateWebhookAsync(PaymentWebhookRequestDto request, CancellationToken cancellationToken = default)
        {
            var secret = options.Value.Paystack.SecretKey;
            if (string.IsNullOrWhiteSpace(secret) || string.IsNullOrWhiteSpace(request.Signature))
            {
                return Task.FromResult(false);
            }

            // Paystack signs with HMAC-SHA512 using the secret key.
            var hash = HMACSHA512.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(request.Payload));
            var expected = Convert.ToHexString(hash).ToLowerInvariant();
            var isValid = CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(expected),
                Encoding.UTF8.GetBytes(request.Signature.ToLowerInvariant()));

            return Task.FromResult(isValid);
        }

        /// <inheritdoc/>
        public Task<ProviderWebhookResultDto> ParseWebhookAsync(PaymentWebhookRequestDto request, CancellationToken cancellationToken = default)
        {
            using var doc = JsonDocument.Parse(request.Payload);
            var root = doc.RootElement;
            var eventType = GetString(root, "event");
            var data = root.GetProperty("data");
            var status = GetString(data, "status");

            DateTime? paidAt = null;
            if (data.TryGetProperty("paid_at", out var paidAtProp) && paidAtProp.ValueKind != JsonValueKind.Null)
            {
                paidAt = paidAtProp.GetDateTime();
            }

            return Task.FromResult(new ProviderWebhookResultDto
            {
                EventId = string.IsNullOrWhiteSpace(request.EventId) ? GetString(data, "id") : request.EventId,
                PaymentReference = GetString(data, "reference"),
                ProviderReference = GetString(data, "reference"),
                ProviderTransactionId = data.TryGetProperty("id", out var id) ? id.GetInt64().ToString() : string.Empty,
                ProviderStatus = status,
                PaymentStatus = MapStatus(eventType, status),
                PaidAt = paidAt,
                FailureReason = GetString(data, "gateway_response"),
            });
        }

        /// <inheritdoc/>
        public async Task<ProviderWebhookResultDto> VerifyPaymentAsync(string providerReference, CancellationToken cancellationToken = default)
        {
            var settings = options.Value.Paystack;
            var client = this.BuildClient(settings);

            var response = await client.GetAsync($"/transaction/verify/{Uri.EscapeDataString(providerReference)}", cancellationToken);
            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException($"Paystack transaction verify failed ({(int)response.StatusCode}): {responseBody}");
            }

            using var doc = JsonDocument.Parse(responseBody);
            var data = doc.RootElement.GetProperty("data");
            var status = GetString(data, "status");

            DateTime? paidAt = null;
            if (data.TryGetProperty("paid_at", out var paidAtProp) && paidAtProp.ValueKind != JsonValueKind.Null)
            {
                paidAt = paidAtProp.GetDateTime();
            }

            return new ProviderWebhookResultDto
            {
                EventId = string.Empty,
                PaymentReference = GetString(data, "reference"),
                ProviderReference = GetString(data, "reference"),
                ProviderTransactionId = data.TryGetProperty("id", out var id) ? id.GetInt64().ToString() : string.Empty,
                ProviderStatus = status,
                PaymentStatus = MapStatus(string.Empty, status),
                PaidAt = paidAt,
                FailureReason = GetString(data, "gateway_response"),
            };
        }

        /// <summary>Converts a ZAR decimal amount to Paystack's integer kobo unit (×100).</summary>
        /// <param name="amountInZar">The amount in South African Rand.</param>
        /// <returns>The equivalent amount in kobo.</returns>
        private static long ToKobo(decimal amountInZar) => (long)(amountInZar * 100);

        private static string GetString(JsonElement element, string name)
        {
            return element.TryGetProperty(name, out var value) ? value.GetString() ?? string.Empty : string.Empty;
        }

        private static PaymentStatus MapStatus(string eventType, string status)
        {
            if (eventType == "charge.success" || status == "success")
            {
                return PaymentStatus.Completed;
            }

            return status switch
            {
                "failed" => PaymentStatus.Failed,
                "abandoned" or "cancelled" => PaymentStatus.Cancelled,
                "reversed" => PaymentStatus.Refunded,
                _ => PaymentStatus.Processing,
            };
        }

        /// <summary>
        /// Creates and configures an <see cref="HttpClient"/> with Paystack's base address and Bearer token.
        /// </summary>
        /// <param name="settings">The Paystack configuration containing the secret key and base URL.</param>
        /// <returns>A configured <see cref="HttpClient"/> instance.</returns>
        private HttpClient BuildClient(PaystackSettings settings)
        {
            var client = httpClientFactory.CreateClient("Paystack");
            client.BaseAddress = new Uri(settings.BaseUrl.TrimEnd('/'));
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", settings.SecretKey);
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            return client;
        }
    }
}
