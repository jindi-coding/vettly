// <copyright file="IBillingMaintenanceService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services;

public interface IBillingMaintenanceService
{
    /// <summary>Marks employer subscriptions past their expiry date as Expired.</summary>
    Task<int> ExpireSubscriptionsAsync(CancellationToken cancellationToken = default);

    /// <summary>Marks worker access records past their expiry date as Expired.</summary>
    Task<int> ExpireWorkerAccessAsync(CancellationToken cancellationToken = default);

    /// <summary>Sends renewal reminders for employer subscriptions expiring within the configured reminder windows.</summary>
    Task<int> SendSubscriptionRenewalRemindersAsync(CancellationToken cancellationToken = default);

    /// <summary>Sends renewal reminders for worker access records expiring within the configured reminder windows.</summary>
    Task<int> SendWorkerAccessRenewalRemindersAsync(CancellationToken cancellationToken = default);

    /// <summary>Runs the full maintenance cycle: expire stale records then dispatch reminder notifications.</summary>
    Task RunMaintenanceCycleAsync(CancellationToken cancellationToken = default);
}
