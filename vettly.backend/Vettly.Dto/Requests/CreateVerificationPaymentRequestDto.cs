// <copyright file="CreateVerificationPaymentRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    using Vettly.Enums;

    /// <summary>
    /// Request to start a worker verification activation checkout.
    /// Occupation pricing is resolved from the worker's profile — no ID required from the caller.
    /// </summary>
    public class CreateVerificationPaymentRequestDto
    {
        /// <summary>
        /// Optional: target a specific profile occupation. When omitted the service picks the occupation
        /// with the highest demand score.
        /// </summary>
        public int? ProfileOccupationId { get; set; }

        /// <summary>Payment provider to use. Defaults to "Paystack" when blank.</summary>
        public string Provider { get; set; } = string.Empty;

        /// <summary>Caller-supplied key for idempotent retries.</summary>
        public string IdempotencyKey { get; set; } = string.Empty;

        /// <summary>
        /// Frontend URL Paystack redirects the customer to after checkout completes.
        /// When blank, the server-side default from PaystackSettings.CallbackUrl is used.
        /// </summary>
        public string? CallbackUrl { get; set; }

        /// <summary>Optional verification checks the worker chose to include in this payment.</summary>
        public List<VerificationCheckType> OptionalCheckTypes { get; set; } = [];
    }
}
