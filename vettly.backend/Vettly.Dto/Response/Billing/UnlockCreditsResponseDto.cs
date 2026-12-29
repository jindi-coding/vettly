// <copyright file="UnlockCreditsResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response.Billing
{
    /// <summary>
    /// Employer unlock credit balance record, tracking total, consumed, and remaining credits.
    /// </summary>
    public class UnlockCreditsResponseDto
    {
        public int Id { get; set; }

        public int EmployerProfileId { get; set; }

        public int TotalCredits { get; set; }

        public int RemainingCredits { get; set; }

        public int ConsumedCredits { get; set; }

        public int TotalViewCredits { get; set; }

        public int RemainingViewCredits { get; set; }

        public int ConsumedViewCredits { get; set; }

        public DateTime IssuedAt { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public bool IsExpired { get; set; }

        public BillingPlanResponseDto BillingPlan { get; set; } = null!;
    }
}
