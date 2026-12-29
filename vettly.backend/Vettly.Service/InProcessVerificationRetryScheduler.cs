// <copyright file="InProcessVerificationRetryScheduler.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;
    using Vettly.Interface.Services;
    using Vettly.Interface.Services.Verification;

    internal sealed class InProcessVerificationRetryScheduler(
        IServiceScopeFactory scopeFactory,
        ILogger<InProcessVerificationRetryScheduler> logger) : IVerificationRetryScheduler
    {
        public Task ScheduleWorkerIdentityRetryAsync(int verificationRequestId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("Retry scheduled for verification request {VerificationRequestId}.", verificationRequestId);

            _ = Task.Run(
                async () =>
            {
                try
                {
                    await Task.Delay(TimeSpan.FromMinutes(2), CancellationToken.None);
                    using var scope = scopeFactory.CreateScope();
                    var service = scope.ServiceProvider.GetRequiredService<IWorkerIdentityVerificationService>();
                    await service.RetryAsync(verificationRequestId, CancellationToken.None);
                }
                catch (Exception exception)
                {
                    logger.LogError(exception, "Verification retry job failed for request {VerificationRequestId}.", verificationRequestId);
                }
            },
                CancellationToken.None);

            return Task.CompletedTask;
        }
    }
}
