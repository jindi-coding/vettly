// <copyright file="IReputationScoreService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    /// <summary>
    /// Computes a normalized reputation score for use by the demand score engine.
    /// </summary>
    public interface IReputationScoreService
    {
        /// <summary>
        /// Returns a normalized 0–100 reputation score for the given worker, factoring in recency and dispute penalties.
        /// </summary>
        /// <param name="workerProfileId">The worker profile to score.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Score between 0 and 100; returns 0 when the worker has no ratings.</returns>
        Task<decimal> GetWorkerReputationScoreAsync(int workerProfileId, CancellationToken cancellationToken = default);
    }
}
