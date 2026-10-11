// <copyright file="IWorkerCapabilityRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories
{
    using Vettly.Entities;
    using Vettly.Interface.Common;

    /// <summary>
    /// Provides persistence operations for worker technical capability profiles.
    /// </summary>
    public interface IWorkerCapabilityRepository : IRepositoryBase<WorkerCapabilityProfileEntity>
    {
        /// <summary>
        /// Returns the capability profile for a specific worker and occupation slug, or null if none exists.
        /// </summary>
        /// <param name="workerProfileId">The numeric ID of the worker profile.</param>
        /// <param name="occupationSlug">The occupation identifier, e.g. "electrician".</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The matching entity, or null if not found.</returns>
        Task<WorkerCapabilityProfileEntity?> GetByWorkerAndSlugAsync(
            int workerProfileId,
            string occupationSlug,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all active capability profiles for the specified worker.
        /// </summary>
        /// <param name="workerProfileId">The numeric ID of the worker profile.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>A list of profile entities, or an empty list if none exist.</returns>
        Task<List<WorkerCapabilityProfileEntity>> GetAllByWorkerAsync(
            int workerProfileId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Stages a new capability profile entity for insertion into the database.
        /// </summary>
        /// <param name="profile">The entity to add.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task AddAsync(WorkerCapabilityProfileEntity profile, CancellationToken cancellationToken = default);
    }
}
