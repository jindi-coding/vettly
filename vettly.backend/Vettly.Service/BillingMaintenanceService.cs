// <copyright file="BillingMaintenanceService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Vettly.Dto.Configuration;
using Vettly.Entities;
using Vettly.Entities.Account;
using Vettly.Enums;
using Vettly.Interface.Common;
using Vettly.Interface.Repositories;
using Vettly.Interface.Services;

/// <summary>
/// Performs scheduled billing housekeeping: expires overdue subscriptions and worker access, and emits renewal reminder log events.
/// </summary>
internal class BillingMaintenanceService(
    ILogger<BillingMaintenanceService> logger,
    IUnitOfWork unitOfWork,
    IEmployerSubscriptionRepository employerSubscriptionRepository,
    IWorkerAccessRepository workerAccessRepository,
    ITransactionalEmailService transactionalEmailService,
    IOptions<AppSettings> options) : IBillingMaintenanceService
{
    /// <summary>
    /// Executes all maintenance tasks in sequence and logs summary counts.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task RunMaintenanceCycleAsync(CancellationToken cancellationToken = default)
    {
        var expiredSubs = await this.ExpireSubscriptionsAsync(cancellationToken);
        var expiredAccess = await this.ExpireWorkerAccessAsync(cancellationToken);
        var subReminders = await this.SendSubscriptionRenewalRemindersAsync(cancellationToken);
        var accessReminders = await this.SendWorkerAccessRenewalRemindersAsync(cancellationToken);

        logger.LogInformation(
            "Billing maintenance cycle complete. ExpiredSubscriptions={ExpiredSubs} ExpiredWorkerAccess={ExpiredAccess} SubscriptionReminders={SubReminders} WorkerAccessReminders={AccessReminders}",
            expiredSubs,
            expiredAccess,
            subReminders,
            accessReminders);
    }

    /// <summary>
    /// Marks employer subscriptions whose expiry date plus the configured grace period has passed as expired.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The number of subscriptions expired.</returns>
    public async Task<int> ExpireSubscriptionsAsync(CancellationToken cancellationToken = default)
    {
        var gracePeriodDays = options.Value.Billing.GracePeriodDays;
        var expired = await employerSubscriptionRepository.GetExpiredSubscriptionsAsync(cancellationToken);
        var toExpire = expired
            .Where(s => s.Status == SubscriptionStatus.Active
                        && DateTime.UtcNow > s.ExpiryDate.AddDays(gracePeriodDays))
            .ToList();

        if (toExpire.Count == 0)
        {
            return 0;
        }

        foreach (var subscription in toExpire)
        {
            subscription.Status = SubscriptionStatus.Expired;
            subscription.IsActive = false;

            logger.LogInformation(
                "BillingNotification:SubscriptionExpired EmployerProfileId={EmployerProfileId} SubscriptionId={SubscriptionId} ExpiryDate={ExpiryDate}",
                subscription.EmployerProfileId,
                subscription.Id,
                subscription.ExpiryDate);
        }

        await unitOfWork.Commit(cancellationToken);
        logger.LogInformation("Expired {Count} employer subscription(s).", toExpire.Count);
        return toExpire.Count;
    }

    /// <summary>
    /// Marks worker access records whose expiry date plus the configured grace period has passed as expired.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The number of worker access records expired.</returns>
    public async Task<int> ExpireWorkerAccessAsync(CancellationToken cancellationToken = default)
    {
        var gracePeriodDays = options.Value.Billing.GracePeriodDays;
        var expired = await workerAccessRepository.GetExpiredAccessAsync(cancellationToken);
        var toExpire = expired
            .Where(a => a.Status == EntitlementStatus.Active
                        && DateTime.UtcNow > a.AccessExpiryDate.AddDays(gracePeriodDays))
            .ToList();

        if (toExpire.Count == 0)
        {
            return 0;
        }

        foreach (var access in toExpire)
        {
            access.Status = EntitlementStatus.Expired;
            access.IsActive = false;

            logger.LogInformation(
                "BillingNotification:WorkerAccessExpired WorkerProfileId={WorkerProfileId} AccessId={AccessId} ExpiryDate={ExpiryDate}",
                access.WorkerProfileId,
                access.Id,
                access.AccessExpiryDate);
        }

        await unitOfWork.Commit(cancellationToken);
        logger.LogInformation("Expired {Count} worker access record(s).", toExpire.Count);
        return toExpire.Count;
    }

    /// <summary>
    /// Emits structured log notification events for employer subscriptions approaching expiry and marks reminder flags to prevent duplicates.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The number of reminder events emitted.</returns>
    public async Task<int> SendSubscriptionRenewalRemindersAsync(CancellationToken cancellationToken = default)
    {
        var settings = options.Value.Billing;
        var sent = 0;

        // Final (urgent) reminder — 7-day window. Guard with FinalReminderSent so we send at most once.
        var urgentCandidates = await employerSubscriptionRepository.GetExpiringSoonAsync(settings.SecondReminderDays, cancellationToken);
        foreach (var subscription in urgentCandidates
                     .Where(s => s.Status == SubscriptionStatus.Active && !s.FinalReminderSent))
        {
            var daysLeft = (int)(subscription.ExpiryDate - DateTime.UtcNow).TotalDays;
            logger.LogInformation(
                "BillingNotification:SubscriptionUrgentRenewalReminder EmployerProfileId={EmployerProfileId} SubscriptionId={SubscriptionId} DaysUntilExpiry={DaysLeft}",
                subscription.EmployerProfileId,
                subscription.Id,
                daysLeft);
            await transactionalEmailService.SendSubscriptionRenewalReminderAsync(
                subscription.EmployerProfile?.Email,
                GetEmployerDisplayName(subscription.EmployerProfile),
                subscription.BillingPlan?.Name,
                daysLeft,
                isUrgent: true,
                $"subscription-renewal-urgent-{subscription.Id}",
                cancellationToken);
            subscription.FinalReminderSent = true;
            sent++;
        }

        // First reminder — 30-day window, skipping those already in the 7-day window or already reminded.
        var firstReminderCandidates = await employerSubscriptionRepository.GetExpiringSoonAsync(settings.FirstReminderDays, cancellationToken);
        foreach (var subscription in firstReminderCandidates
                     .Where(s => s.Status == SubscriptionStatus.Active
                                 && !s.RenewalReminderSent
                                 && s.ExpiryDate > DateTime.UtcNow.AddDays(settings.SecondReminderDays)))
        {
            var daysLeft = (int)(subscription.ExpiryDate - DateTime.UtcNow).TotalDays;
            logger.LogInformation(
                "BillingNotification:SubscriptionFirstRenewalReminder EmployerProfileId={EmployerProfileId} SubscriptionId={SubscriptionId} DaysUntilExpiry={DaysLeft}",
                subscription.EmployerProfileId,
                subscription.Id,
                daysLeft);
            await transactionalEmailService.SendSubscriptionRenewalReminderAsync(
                subscription.EmployerProfile?.Email,
                GetEmployerDisplayName(subscription.EmployerProfile),
                subscription.BillingPlan?.Name,
                daysLeft,
                isUrgent: false,
                $"subscription-renewal-first-{subscription.Id}",
                cancellationToken);
            subscription.RenewalReminderSent = true;
            sent++;
        }

        if (sent > 0)
        {
            await unitOfWork.Commit(cancellationToken);
        }

        logger.LogInformation("Sent {Count} employer subscription renewal reminder(s).", sent);
        return sent;
    }

    /// <summary>
    /// Emits structured log notification events for worker access records approaching expiry and marks reminder flags to prevent duplicates.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The number of reminder events emitted.</returns>
    public async Task<int> SendWorkerAccessRenewalRemindersAsync(CancellationToken cancellationToken = default)
    {
        var settings = options.Value.Billing;
        var sent = 0;

        // Final (urgent) reminder — 7-day window. Guard with FinalReminderSent so we send at most once.
        var urgentCandidates = await workerAccessRepository.GetExpiringSoonAsync(settings.SecondReminderDays, cancellationToken);
        foreach (var access in urgentCandidates
                     .Where(a => a.Status == EntitlementStatus.Active && !a.FinalReminderSent))
        {
            var daysLeft = (int)(access.AccessExpiryDate - DateTime.UtcNow).TotalDays;
            logger.LogInformation(
                "BillingNotification:WorkerAccessUrgentRenewalReminder WorkerProfileId={WorkerProfileId} AccessId={AccessId} DaysUntilExpiry={DaysLeft}",
                access.WorkerProfileId,
                access.Id,
                daysLeft);
            await transactionalEmailService.SendWorkerAccessRenewalReminderAsync(
                access.WorkerProfile?.User?.Email,
                GetWorkerDisplayName(access.WorkerProfile),
                access.BillingPlan?.Name,
                daysLeft,
                isUrgent: true,
                $"worker-access-renewal-urgent-{access.Id}",
                cancellationToken);
            access.FinalReminderSent = true;
            sent++;
        }

        // First reminder — 30-day window, skipping those already in the 7-day window or already reminded.
        var firstReminderCandidates = await workerAccessRepository.GetExpiringSoonAsync(settings.FirstReminderDays, cancellationToken);
        foreach (var access in firstReminderCandidates
                     .Where(a => a.Status == EntitlementStatus.Active
                                 && !a.RenewalReminderSent
                                 && a.AccessExpiryDate > DateTime.UtcNow.AddDays(settings.SecondReminderDays)))
        {
            var daysLeft = (int)(access.AccessExpiryDate - DateTime.UtcNow).TotalDays;
            logger.LogInformation(
                "BillingNotification:WorkerAccessFirstRenewalReminder WorkerProfileId={WorkerProfileId} AccessId={AccessId} DaysUntilExpiry={DaysLeft}",
                access.WorkerProfileId,
                access.Id,
                daysLeft);
            await transactionalEmailService.SendWorkerAccessRenewalReminderAsync(
                access.WorkerProfile?.User?.Email,
                GetWorkerDisplayName(access.WorkerProfile),
                access.BillingPlan?.Name,
                daysLeft,
                isUrgent: false,
                $"worker-access-renewal-first-{access.Id}",
                cancellationToken);
            access.RenewalReminderSent = true;
            sent++;
        }

        if (sent > 0)
        {
            await unitOfWork.Commit(cancellationToken);
        }

        logger.LogInformation("Sent {Count} worker access renewal reminder(s).", sent);
        return sent;
    }

    private static string GetEmployerDisplayName(EmployerProfileEntity? employerProfile)
    {
        if (employerProfile == null)
        {
            return "there";
        }

        if (!string.IsNullOrWhiteSpace(employerProfile.CompanyName))
        {
            return employerProfile.CompanyName;
        }

        var name = $"{employerProfile.FirstName} {employerProfile.LastName}".Trim();
        return string.IsNullOrWhiteSpace(name) ? "there" : name;
    }

    private static string GetWorkerDisplayName(WorkerProfileEntity? workerProfile)
    {
        if (workerProfile == null)
        {
            return "there";
        }

        var name = $"{workerProfile.FirstName} {workerProfile.LastName}".Trim();
        return string.IsNullOrWhiteSpace(name) ? "there" : name;
    }
}
