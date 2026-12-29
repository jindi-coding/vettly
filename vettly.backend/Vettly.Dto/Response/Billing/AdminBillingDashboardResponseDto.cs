// <copyright file="AdminBillingDashboardResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response.Billing;

/// <summary>
/// Admin billing dashboard aggregate metrics covering subscriptions, worker access, and revenue.
/// </summary>
public class AdminBillingDashboardResponseDto
{
    public int TotalActivePlans { get; set; }

    public int TotalInactivePlans { get; set; }

    public int TotalActiveEmployerSubscriptions { get; set; }

    public int TotalExpiredEmployerSubscriptions { get; set; }

    public int TotalActiveWorkerAccess { get; set; }

    public int TotalExpiredWorkerAccess { get; set; }

    public int SubscriptionsExpiringIn30Days { get; set; }

    public int SubscriptionsExpiringIn7Days { get; set; }

    public int WorkerAccessExpiringIn30Days { get; set; }

    public int WorkerAccessExpiringIn7Days { get; set; }

    public decimal TotalRevenueAllTime { get; set; }

    public decimal TotalRevenueThisMonth { get; set; }

    public int TotalUnlockCreditsIssued { get; set; }

    public int TotalUnlockCreditsConsumed { get; set; }
}
