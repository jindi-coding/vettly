// <copyright file="ChangeSubscriptionPlanRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    /// <summary>
    /// Request to switch the caller's active subscription to a different plan.
    /// </summary>
    public class ChangeSubscriptionPlanRequestDto
    {
        /// <summary>The target subscription plan to switch to.</summary>
        public int SubscriptionPlanId { get; set; }

        /// <summary>The payment provider to use (defaults to the configured provider when empty).</summary>
        public string Provider { get; set; } = string.Empty;

        /// <summary>Caller-supplied idempotency key for safe retries.</summary>
        public string IdempotencyKey { get; set; } = string.Empty;

        /// <summary>Whether the new subscription auto-renews.</summary>
        public bool AutoRenew { get; set; }
    }
}
