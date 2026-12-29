// <copyright file="DemandScoreBackgroundService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using Vettly.Dto.Configuration;
    using Vettly.Interface.Services;

    /// <summary>
    /// Hosted background service that recalculates demand scores for all active workers on a configurable interval.
    /// </summary>
    internal sealed class DemandScoreBackgroundService(
        IServiceScopeFactory scopeFactory,
        IOptions<AppSettings> options,
        ILogger<DemandScoreBackgroundService> logger) : BackgroundService
    {
        /// <summary>
        /// Starts the recalculation loop, creating a new DI scope on each iteration to ensure services are correctly scoped.
        /// </summary>
        /// <param name="stoppingToken">Token that signals the host is requesting a graceful stop.</param>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var intervalHours = Math.Max(1, options.Value.DemandScoring.RecalculationIntervalHours);
            logger.LogInformation("Demand score background service started. Recalculation interval: {Hours}h.", intervalHours);

            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(TimeSpan.FromHours(intervalHours), stoppingToken);

                if (stoppingToken.IsCancellationRequested)
                {
                    break;
                }

                logger.LogInformation("Starting scheduled demand score recalculation.");
                try
                {
                    await using var scope = scopeFactory.CreateAsyncScope();
                    var demandScoreService = scope.ServiceProvider.GetRequiredService<IDemandScoreService>();
                    var count = await demandScoreService.RecalculateAllAsync(stoppingToken);
                    logger.LogInformation("Scheduled demand score recalculation complete. Recalculated {Count} profile occupation(s).", count);
                }
                catch (Exception exception) when (exception is not OperationCanceledException)
                {
                    logger.LogError(exception, "Unhandled error during scheduled demand score recalculation.");
                }
            }

            logger.LogInformation("Demand score background service stopped.");
        }
    }
}
