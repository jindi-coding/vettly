// <copyright file="HangfireVerificationRetryScheduler.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Web
{
    using Hangfire;
    using Vettly.Interface.Services;
    using Vettly.Interface.Services.Verification;

    /// <summary>
    /// Schedules worker verification retries as delayed Hangfire background jobs.
    /// </summary>
    internal sealed class HangfireVerificationRetryScheduler(
        IBackgroundJobClient backgroundJobClient,
        ILogger<HangfireVerificationRetryScheduler> logger) : IVerificationRetryScheduler
    {
        /// <summary>
        /// Schedules a worker identity verification retry to run after a delay.
        /// </summary>
        /// <param name="verificationRequestId">The identifier of the verification request to retry.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>A completed task once the retry has been scheduled.</returns>
        public Task ScheduleWorkerIdentityRetryAsync(int verificationRequestId, CancellationToken cancellationToken = default)
        {
            backgroundJobClient.Schedule<IWorkerIdentityVerificationService>(
                service => service.RetryAsync(verificationRequestId, CancellationToken.None),
                TimeSpan.FromMinutes(2));

            logger.LogInformation("Retry scheduled for verification request {VerificationRequestId}.", verificationRequestId);
            return Task.CompletedTask;
        }
    }
}
