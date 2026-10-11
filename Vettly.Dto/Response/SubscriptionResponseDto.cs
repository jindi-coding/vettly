// <copyright file="SubscriptionResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    using Vettly.Enums;

    /// <summary>
    /// Employer subscription lifecycle summary.
    /// </summary>
    public class SubscriptionResponseDto
    {
        public int SubscriptionId { get; set; }

        public int? SubscriptionPlanId { get; set; }

        public string PlanName { get; set; } = string.Empty;

        public int? OccupationPricingId { get; set; }

        public SubscriptionTier Tier { get; set; }

        public SubscriptionStatus Status { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public bool AutoRenew { get; set; }

        public decimal AmountPaid { get; set; }

        public bool IsCurrentlyActive { get; set; }
    }
}
