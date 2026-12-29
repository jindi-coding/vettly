// <copyright file="ReputationScoreService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Microsoft.Extensions.Logging;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Services;

    /// <summary>
    /// Computes a normalized 0–100 reputation score for the demand score engine from persisted reputation data.
    /// </summary>
    internal class ReputationScoreService(
        ILogger<ReputationScoreService> logger,
        IUnitOfWork unitOfWork) : IReputationScoreService
    {
        /// <inheritdoc/>
        public async Task<decimal> GetWorkerReputationScoreAsync(int workerProfileId, CancellationToken cancellationToken = default)
        {
            try
            {
                var workerProfile = await unitOfWork.ProfileRepository.GetAsync(x => x.Id == workerProfileId, asNoTracking: true);
                if (workerProfile == null)
                {
                    return 0m;
                }

                var profile = await unitOfWork.ReputationProfileRepository.GetAsync(
                    x => x.UserId == workerProfile.UserId && x.ProfileType == ReputationProfileType.Worker,
                    asNoTracking: true);

                if (profile == null || profile.TotalRatings == 0)
                {
                    return 0m;
                }

                // Trust score is already normalized 0–100 after recalculation.
                return profile.TrustScore;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Error computing reputation score for worker {WorkerProfileId}.", workerProfileId);
                return 0m;
            }
        }
    }
}
