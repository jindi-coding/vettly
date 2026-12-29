// <copyright file="PaymentProvider.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Represents the supported payment providers for billing transactions.
    /// </summary>
    public enum PaymentProvider
    {
        /// <summary>Paystack payment gateway.</summary>
        Paystack = 1,

        /// <summary>PayFast payment gateway (South Africa).</summary>
        PayFast = 2,

        /// <summary>Stripe payment gateway.</summary>
        Stripe = 3,

        /// <summary>Ozow instant EFT payment gateway (South Africa).</summary>
        Ozow = 4,

        /// <summary>Manual payment processed outside an automated gateway.</summary>
        Manual = 5,
    }
}
