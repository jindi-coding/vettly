// <copyright file="ProviderPaymentRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    using Vettly.Enums;

    /// <summary>
    /// Provider-neutral payment creation request.
    /// </summary>
    public class ProviderPaymentRequestDto
    {
        public string PaymentReference { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public string Currency { get; set; } = "ZAR";

        public PaymentType PaymentType { get; set; }

        public string Description { get; set; } = string.Empty;

        /// <summary>Customer email required by providers such as Paystack to create a checkout session.</summary>
        public string CustomerEmail { get; set; } = string.Empty;

        /// <summary>Optional display name for the customer on the provider's checkout page.</summary>
        public string? CustomerName { get; set; }

        /// <summary>
        /// Frontend URL the payment provider redirects the customer to after checkout.
        /// Overrides the server-side default when set.
        /// </summary>
        public string? CallbackUrl { get; set; }
    }
}
