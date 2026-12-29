// <copyright file="Payments.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Configuration
{
    /// <summary>
    /// Payment provider settings shared by provider implementations.
    /// </summary>
    public class Payments
    {
        /// <summary>Gets or sets the default payment provider name (e.g., "Paystack").</summary>
        public string DefaultProvider { get; set; } = "manual";

        /// <summary>Gets or sets the webhook signing secret used to verify incoming provider events.</summary>
        public string WebhookSecret { get; set; } = string.Empty;

        /// <summary>Gets or sets the base URL used to construct provider checkout redirect links.</summary>
        public string CheckoutBaseUrl { get; set; } = "https://payments.local/checkout";

        /// <summary>Gets or sets the maximum number of automatic payment retry attempts before abandoning.</summary>
        public int MaxRetryCount { get; set; } = 3;
    }
}
