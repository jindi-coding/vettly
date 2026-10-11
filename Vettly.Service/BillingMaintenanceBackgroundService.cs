// <copyright file="BillingMaintenanceBackgroundService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Vettly.Dto.Configuration;
using Vettly.Interface.Services;

/// <summary>
/// Hosted background service that runs the billing maintenance cycle on a configurable interval.
/// </summary>
internal sealed class BillingMaintenanceBackgroundService(
    IServiceScopeFactory scopeFactory,
    IOptions<AppSettings> options,
    ILogger<BillingMaintenanceBackgroundService> logger) : BackgroundService
{
    /// <summary>
    /// Starts the recurring billing maintenance loop, creating a new DI scope for each cycle to ensure short-lived services are correctly disposed.
    /// </summary>
    /// <param name="stoppingToken">Token that signals the host is requesting a graceful stop.</param>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var intervalHours = Math.Max(1, options.Value.Billing.MaintenanceIntervalHours);
        logger.LogInformation("Billing maintenance background service started. Interval: {Hours}h.", intervalHours);

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromHours(intervalHours), stoppingToken);

            if (stoppingToken.IsCancellationRequested)
            {
                break;
            }

            logger.LogInformation("Starting billing maintenance cycle.");
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var maintenanceService = scope.ServiceProvider.GetRequiredService<IBillingMaintenanceService>();
                await maintenanceService.RunMaintenanceCycleAsync(stoppingToken);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                logger.LogError(exception, "Unhandled error during billing maintenance cycle.");
            }
        }

        logger.LogInformation("Billing maintenance background service stopped.");
    }
}
