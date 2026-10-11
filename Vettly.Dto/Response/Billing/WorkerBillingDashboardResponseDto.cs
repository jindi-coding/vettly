// <copyright file="WorkerBillingDashboardResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response.Billing
{
    /// <summary>
    /// Worker billing dashboard response containing access status, recent payments, and available plans.
    /// </summary>
    public class WorkerBillingDashboardResponseDto
    {
        public WorkerAccessResponseDto? ActiveAccess { get; set; }

        public List<PaymentResponseDto> RecentPayments { get; set; } = [];

        public List<BillingPlanResponseDto> AvailablePlans { get; set; } = [];

        public int DaysUntilExpiry { get; set; }

        public bool NeedsRenewal { get; set; }
    }
}
