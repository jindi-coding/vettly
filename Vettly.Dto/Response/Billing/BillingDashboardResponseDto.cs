// <copyright file="BillingDashboardResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response.Billing
{
    /// <summary>
    /// Employer billing dashboard response aggregating subscription, credits, payments, and available plans.
    /// </summary>
    public class BillingDashboardResponseDto
    {
        public EmployerSubscriptionResponseDto? ActiveSubscription { get; set; }

        public List<UnlockCreditsResponseDto> UnlockCredits { get; set; } = [];

        public List<PaymentResponseDto> RecentPayments { get; set; } = [];

        public List<BillingPlanResponseDto> AvailablePlans { get; set; } = [];

        public bool HasPremiumSupport { get; set; }

        public int TotalUnlocksRemaining { get; set; }

        public int TotalViewCreditsRemaining { get; set; }

        public int TotalHireCreditsRemaining { get; set; }

        public int RemainingHireCredits { get; set; }

        public int DaysUntilSubscriptionExpiry { get; set; }
    }
}
