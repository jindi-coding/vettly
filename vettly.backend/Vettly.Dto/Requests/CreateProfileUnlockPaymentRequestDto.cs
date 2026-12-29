// <copyright file="CreateProfileUnlockPaymentRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    /// <summary>
    /// Request to start a pay-per-profile unlock checkout.
    /// </summary>
    public class CreateProfileUnlockPaymentRequestDto
    {
        public string WorkerProfileId { get; set; } = string.Empty;

        public int ProfileId { get; set; }

        public int OccupationPricingId { get; set; }

        public string Provider { get; set; } = string.Empty;

        public string IdempotencyKey { get; set; } = string.Empty;

        /// <summary>
        /// Frontend URL Paystack redirects the customer to after checkout completes.
        /// When blank, the server-side default from PaystackSettings.CallbackUrl is used.
        /// </summary>
        public string? CallbackUrl { get; set; }
    }
}
