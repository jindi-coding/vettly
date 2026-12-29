// <copyright file="CreateWorkerVerificationPaymentRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests.Billing
{
    /// <summary>
    /// Request to initiate a worker verification payment checkout.
    /// </summary>
    public class CreateWorkerVerificationPaymentRequestDto
    {
        public required int BillingPlanId { get; set; }

        public string Provider { get; set; } = "Paystack";

        public string IdempotencyKey { get; set; } = string.Empty;

        /// <summary>
        /// Frontend URL Paystack redirects the customer to after checkout completes.
        /// When blank, the server-side default from PaystackSettings.CallbackUrl is used.
        /// </summary>
        public string? CallbackUrl { get; set; }
    }
}
