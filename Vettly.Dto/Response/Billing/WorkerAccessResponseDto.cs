// <copyright file="WorkerAccessResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response.Billing
{
    using Vettly.Enums;

    /// <summary>
    /// Worker platform access record showing the active billing plan and access expiry details.
    /// </summary>
    public class WorkerAccessResponseDto
    {
        public int Id { get; set; }

        public int WorkerProfileId { get; set; }

        public BillingPlanResponseDto BillingPlan { get; set; } = null!;

        public DateTime AccessStartDate { get; set; }

        public DateTime AccessExpiryDate { get; set; }

        public EntitlementStatus Status { get; set; }

        public DateTime? LastRenewalDate { get; set; }

        public bool IsExpired { get; set; }

        public bool IsCurrentlyActive { get; set; }

        public int DaysUntilExpiry { get; set; }
    }
}
