// <copyright file="WorkerCertificationRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository
{
    using Microsoft.EntityFrameworkCore;
    using Vettly.Data.Context;
    using Vettly.Entities;
    using Vettly.Interface.Repositories;
    using Vettly.Repository.Common;

    /// <inheritdoc cref="IWorkerCertificationRepository"/>
    internal class WorkerCertificationRepository(VettlyContext context)
        : RepositoryBase<WorkerCertificationEntity>(context), IWorkerCertificationRepository
    {
        /// <inheritdoc/>
        public async Task<WorkerCertificationEntity?> GetByIdAsync(
            int certificationId,
            CancellationToken cancellationToken = default)
        {
            return await this.GetAsync(
                c => c.Id == certificationId && c.IsActive,
                include: q => q
                    .Include(c => c.Attachment)
                    .Include(c => c.WorkerProfile)
                        .ThenInclude(profile => profile.User));
        }

        /// <inheritdoc/>
        public async Task<List<WorkerCertificationEntity>> GetByWorkerAsync(
            int workerProfileId,
            CancellationToken cancellationToken = default)
        {
            return await this.GetAllAsync(
                c => c.WorkerProfileId == workerProfileId && c.IsActive,
                include: q => q.Include(c => c.Attachment),
                asNoTracking: true);
        }

        /// <inheritdoc/>
        public async Task AddAsync(
            WorkerCertificationEntity certification,
            CancellationToken cancellationToken = default)
        {
            await this.CreateAsync(certification, 0, cancellationToken);
        }

        /// <inheritdoc/>
        public async Task DeleteAsync(
            WorkerCertificationEntity certification,
            CancellationToken cancellationToken = default)
        {
            certification.IsActive = false;
            certification.UpdatedDate = DateTime.UtcNow;
            await this.CreateAsync(certification, certification.Id, cancellationToken);
        }
    }
}
