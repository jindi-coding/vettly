// <copyright file="SubscriptionPlanDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Subscription plan details shown on the plans selection screen.
    /// </summary>
    public class SubscriptionPlanDto
    {
        /// <summary>Gets or sets the unique plan identifier.</summary>
        public int Id { get; set; }

        /// <summary>Gets or sets the short machine-readable plan code.</summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>Gets or sets the human-readable plan name.</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>Gets or sets the marketing description of the plan.</summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>Gets or sets the plan price amount.</summary>
        public decimal Amount { get; set; }

        /// <summary>Gets or sets the ISO 4217 currency code for the plan price.</summary>
        public string Currency { get; set; } = string.Empty;

        /// <summary>Gets or sets the billing interval label (e.g., "Monthly", "Annually").</summary>
        public string BillingInterval { get; set; } = string.Empty;

        /// <summary>Gets or sets the list of feature highlights included in the plan.</summary>
        public IReadOnlyCollection<string> Features { get; set; } = [];

        /// <summary>Gets or sets a value indicating whether this plan is the employer's current active plan.</summary>
        public bool IsCurrentPlan { get; set; }
    }
}
