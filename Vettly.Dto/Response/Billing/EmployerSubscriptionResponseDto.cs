// <copyright file="EmployerSubscriptionResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response.Billing
{
    using Vettly.Enums;

    /// <summary>
    /// Full employer subscription record including credit balances and expiry status.
    /// </summary>
    public class EmployerSubscriptionResponseDto
    {
        public int Id { get; set; }

        public int EmployerProfileId { get; set; }

        public BillingPlanResponseDto BillingPlan { get; set; } = null!;

        public DateTime StartDate { get; set; }

        public DateTime ExpiryDate { get; set; }

        public SubscriptionStatus Status { get; set; }

        public int IncludedUnlockCredits { get; set; }

        public int RemainingUnlockCredits { get; set; }

        public int IncludedViewCredits { get; set; }

        public int RemainingViewCredits { get; set; }

        public int IncludedHireCredits { get; set; }

        public int RemainingHireCredits { get; set; }

        public DateTime? LastRenewalDate { get; set; }

        public bool IsExpired { get; set; }

        public bool IsCurrentlyActive { get; set; }

        public int DaysUntilExpiry { get; set; }
    }
}
