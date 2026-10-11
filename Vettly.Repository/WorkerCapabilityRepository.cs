// <copyright file="WorkerCapabilityRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository
{
    using Vettly.Data.Context;
    using Vettly.Entities;
    using Vettly.Interface.Repositories;
    using Vettly.Repository.Common;

    /// <inheritdoc cref="IWorkerCapabilityRepository"/>
    internal class WorkerCapabilityRepository(VettlyContext context)
        : RepositoryBase<WorkerCapabilityProfileEntity>(context), IWorkerCapabilityRepository
    {
        /// <inheritdoc/>
        public async Task<WorkerCapabilityProfileEntity?> GetByWorkerAndSlugAsync(
            int workerProfileId,
            string occupationSlug,
            CancellationToken cancellationToken = default)
        {
            return await this.GetAsync(
                p => p.WorkerProfileId == workerProfileId
                     && p.OccupationSlug == occupationSlug
                     && p.IsActive);
        }

        /// <inheritdoc/>
        public async Task<List<WorkerCapabilityProfileEntity>> GetAllByWorkerAsync(
            int workerProfileId,
            CancellationToken cancellationToken = default)
        {
            return await this.GetAllAsync(
                p => p.WorkerProfileId == workerProfileId && p.IsActive,
                asNoTracking: true);
        }

        /// <inheritdoc/>
        public async Task AddAsync(
            WorkerCapabilityProfileEntity profile,
            CancellationToken cancellationToken = default)
        {
            await this.CreateAsync(profile, 0, cancellationToken);
        }
    }
}
