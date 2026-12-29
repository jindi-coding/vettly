// <copyright file="IVerificationRetryScheduler.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services.Verification
{
    public interface IVerificationRetryScheduler
    {
        Task ScheduleWorkerIdentityRetryAsync(int verificationRequestId, CancellationToken cancellationToken = default);
    }
}
