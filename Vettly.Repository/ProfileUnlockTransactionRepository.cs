// <copyright file="ProfileUnlockTransactionRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository
{
    using Microsoft.EntityFrameworkCore;
    using Vettly.Data.Context;
    using Vettly.Entities;
    using Vettly.Interface.Repositories;
    using Vettly.Repository.Common;

    /// <summary>
    /// EF Core repository implementation for profile unlock transaction records, providing
    /// query methods by employer, worker, and unlock history.
    /// </summary>
    internal class ProfileUnlockTransactionRepository(VettlyContext context) : RepositoryBase<ProfileUnlockTransactionEntity>(context), IProfileUnlockTransactionRepository
    {
        /// <summary>
        /// Returns all profile unlock transactions initiated by the specified employer.
        /// </summary>
        /// <param name="employerProfileId">The employer profile identifier.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>A list of all profile unlock transactions for the employer.</returns>
        public async Task<List<ProfileUnlockTransactionEntity>> GetByEmployerIdAsync(int employerProfileId, CancellationToken cancellationToken = default)
        {
            return await this.GetAllAsync(x => x.EmployerProfileId == employerProfileId, asNoTracking: true);
        }

        /// <summary>
        /// Returns all profile unlock transactions for the specified worker profile.
        /// </summary>
        /// <param name="workerProfileId">The worker profile identifier.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>A list of all unlock transactions for the worker.</returns>
        public async Task<List<ProfileUnlockTransactionEntity>> GetByWorkerProfileIdAsync(int workerProfileId, CancellationToken cancellationToken = default)
        {
            return await this.GetAllAsync(x => x.WorkerProfileId == workerProfileId, asNoTracking: true);
        }

        /// <summary>
        /// Returns <c>true</c> if the specified employer has already unlocked the specified worker
        /// profile; otherwise <c>false</c>.
        /// </summary>
        /// <param name="employerProfileId">The employer profile identifier.</param>
        /// <param name="workerProfileId">The worker profile identifier.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns><c>true</c> if an unlock transaction exists for the pair; otherwise <c>false</c>.</returns>
        public async Task<bool> HasUnlockedWorkerAsync(int employerProfileId, int workerProfileId, CancellationToken cancellationToken = default)
        {
            return await this.GetAsync(
                x => x.EmployerProfileId == employerProfileId && x.WorkerProfileId == workerProfileId,
                asNoTracking: true) != null;
        }

        /// <summary>
        /// Returns the most recent <paramref name="count"/> profile unlock transactions for the
        /// specified employer, ordered by consumption date descending.
        /// </summary>
        /// <param name="employerProfileId">The employer profile identifier.</param>
        /// <param name="count">The maximum number of transactions to return.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>A list of the most recent unlock transactions, up to <paramref name="count"/> records.</returns>
        public async Task<List<ProfileUnlockTransactionEntity>> GetRecentByEmployerAsync(int employerProfileId, int count, CancellationToken cancellationToken = default)
        {
            var results = await this.GetAllAsync(
                x => x.EmployerProfileId == employerProfileId,
                asNoTracking: true,
                asSplitQuery: true);

            return results
                .OrderByDescending(x => x.ConsumedAt)
                .Take(count)
                .ToList();
        }
    }
}
