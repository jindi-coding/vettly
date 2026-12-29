// <copyright file="IWorkerProfileRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories
{
    using Vettly.Dto.Requests;
    using Vettly.Entities;
    using Vettly.Interface.Common;

    /// <summary>
    /// Provides persistence and marketplace search operations for worker profile records.
    /// </summary>
    public interface IWorkerProfileRepository : IRepositoryBase<WorkerProfileEntity>
    {
        /// <summary>
        /// Searches visible worker marketplace profiles with database-side filtering, ranking, and pagination.
        /// </summary>
        /// <param name="request">Search criteria including filters, sorting, and pagination parameters.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>A tuple containing the matching worker profiles and the total unfiltered count.</returns>
        Task<(List<WorkerProfileEntity> Workers, int TotalCount)> SearchMarketplaceAsync(WorkerSearchRequestDto request, CancellationToken cancellationToken = default);
    }
}
