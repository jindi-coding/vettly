// <copyright file="CreateSubscriptionPaymentRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    using Vettly.Enums;

    /// <summary>
    /// Request to start an employer subscription checkout.
    /// </summary>
    public class CreateSubscriptionPaymentRequestDto
    {
        public int SubscriptionPlanId { get; set; }

        public int OccupationPricingId { get; set; }

        public SubscriptionTier? Tier { get; set; }

        public bool AutoRenew { get; set; }

        public string Provider { get; set; } = string.Empty;

        public string IdempotencyKey { get; set; } = string.Empty;
    }
}
