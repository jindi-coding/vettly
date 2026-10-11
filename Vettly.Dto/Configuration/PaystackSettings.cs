// <copyright file="PaystackSettings.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Configuration
{
    /// <summary>
    /// Configuration specific to the Paystack payment provider.
    /// </summary>
    public class PaystackSettings
    {
        /// <summary>Paystack secret key used to authenticate server-to-server API calls.</summary>
        public string SecretKey { get; set; } = string.Empty;

        /// <summary>Paystack public key used on the client side (not secret).</summary>
        public string PublicKey { get; set; } = string.Empty;

        /// <summary>URL Paystack redirects the customer to after completing payment.</summary>
        public string CallbackUrl { get; set; } = string.Empty;

        /// <summary>Base URL for the Paystack API. Override only in tests.</summary>
        public string BaseUrl { get; set; } = "https://api.paystack.co";
    }
}
