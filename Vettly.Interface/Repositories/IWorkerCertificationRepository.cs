// <copyright file="IWorkerCertificationRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories
{
    using Vettly.Entities;
    using Vettly.Interface.Common;

    /// <summary>
    /// Provides persistence operations for worker certification documents.
    /// </summary>
    public interface IWorkerCertificationRepository : IRepositoryBase<WorkerCertificationEntity>
    {
        /// <summary>
        /// Returns a single active certification by its identifier, including the linked attachment.
        /// </summary>
        /// <param name="certificationId">The identifier of the certification to retrieve.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The entity, or null if no active record exists with the given ID.</returns>
        Task<WorkerCertificationEntity?> GetByIdAsync(
            int certificationId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all active certifications uploaded by the specified worker, including attachments.
        /// </summary>
        /// <param name="workerProfileId">The numeric ID of the worker profile.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>A list of certification entities, or an empty list if none exist.</returns>
        Task<List<WorkerCertificationEntity>> GetByWorkerAsync(
            int workerProfileId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Stages a new certification entity for insertion into the database.
        /// </summary>
        /// <param name="certification">The entity to add.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task AddAsync(WorkerCertificationEntity certification, CancellationToken cancellationToken = default);

        /// <summary>
        /// Soft-deletes a certification by marking it inactive.
        /// </summary>
        /// <param name="certification">The entity to soft-delete.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task DeleteAsync(WorkerCertificationEntity certification, CancellationToken cancellationToken = default);
    }
}
