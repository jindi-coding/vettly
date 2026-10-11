// <copyright file="IProfileUnlockTransactionRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories
{
    using Vettly.Entities;
    using Vettly.Interface.Common;

    /// <summary>
    /// Provides persistence and query operations for profile unlock transaction records.
    /// </summary>
    public interface IProfileUnlockTransactionRepository : IRepositoryBase<ProfileUnlockTransactionEntity>
    {
        /// <summary>
        /// Returns all unlock transactions made by the specified employer.
        /// </summary>
        /// <param name="employerProfileId">The numeric ID of the employer profile.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<List<ProfileUnlockTransactionEntity>> GetByEmployerIdAsync(int employerProfileId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all unlock transactions for the specified worker profile.
        /// </summary>
        /// <param name="workerProfileId">The numeric ID of the worker profile.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<List<ProfileUnlockTransactionEntity>> GetByWorkerProfileIdAsync(int workerProfileId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns whether the specified employer has already unlocked the specified worker's profile.
        /// </summary>
        /// <param name="employerProfileId">The numeric ID of the employer profile.</param>
        /// <param name="workerProfileId">The numeric ID of the worker profile.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<bool> HasUnlockedWorkerAsync(int employerProfileId, int workerProfileId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns the most recent unlock transactions for the specified employer up to the given count.
        /// </summary>
        /// <param name="employerProfileId">The numeric ID of the employer profile.</param>
        /// <param name="count">The maximum number of records to return.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<List<ProfileUnlockTransactionEntity>> GetRecentByEmployerAsync(int employerProfileId, int count, CancellationToken cancellationToken = default);
    }
}
