// <copyright file="PurchasePremiumSupportRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests.Billing
{
    /// <summary>
    /// Request to purchase a premium support add-on for an employer subscription.
    /// </summary>
    public class PurchasePremiumSupportRequestDto
    {
        public required int BillingPlanId { get; set; }

        public int? EmployerSubscriptionId { get; set; }

        public string Provider { get; set; } = "Paystack";

        public string IdempotencyKey { get; set; } = string.Empty;
    }
}
