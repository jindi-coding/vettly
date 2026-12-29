// <copyright file="IWorkerAccessRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories
{
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Common;

    /// <summary>
    /// Provides persistence and query operations for worker marketplace access records.
    /// </summary>
    public interface IWorkerAccessRepository : IRepositoryBase<WorkerAccessEntity>
    {
        /// <summary>
        /// Returns the currently active access record for the specified worker, or null if none exists.
        /// </summary>
        /// <param name="workerProfileId">The numeric ID of the worker profile.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<WorkerAccessEntity?> GetActiveByWorkerIdAsync(int workerProfileId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all access records for the specified worker.
        /// </summary>
        /// <param name="workerProfileId">The numeric ID of the worker profile.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<List<WorkerAccessEntity>> GetByWorkerIdAsync(int workerProfileId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all access records whose expiry date has passed and whose status has not yet been updated.
        /// </summary>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<List<WorkerAccessEntity>> GetExpiredAccessAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all active access records expiring within the specified number of days.
        /// </summary>
        /// <param name="days">The number of days ahead to look for expiring records.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<List<WorkerAccessEntity>> GetExpiringSoonAsync(int days, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns the access record with its associated billing plan loaded, or null if not found.
        /// </summary>
        /// <param name="workerAccessId">The identifier of the access record to retrieve.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<WorkerAccessEntity?> GetWithPlanAsync(int workerAccessId, CancellationToken cancellationToken = default);
    }
}
