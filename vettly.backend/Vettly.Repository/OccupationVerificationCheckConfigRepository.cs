// <copyright file="OccupationVerificationCheckConfigRepository.cs" company="Vettly Powered by Jindi Holdings">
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
    /// EF Core repository implementation for occupation verification check configuration entries,
    /// providing a query method filtered by occupation pricing identifier.
    /// </summary>
    internal class OccupationVerificationCheckConfigRepository(VettlyContext context)
        : RepositoryBase<OccupationVerificationCheckConfigEntity>(context), IOccupationVerificationCheckConfigRepository
    {
        /// <summary>
        /// Returns all active verification check configurations for the specified occupation pricing
        /// record, ordered by display order.
        /// </summary>
        /// <param name="occupationPricingId">The occupation pricing identifier to filter by.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>An ordered list of active verification check configurations.</returns>
        public async Task<List<OccupationVerificationCheckConfigEntity>> GetByOccupationPricingIdAsync(
            int occupationPricingId,
            CancellationToken cancellationToken = default)
        {
            return await this.Context.Set<OccupationVerificationCheckConfigEntity>()
                .Where(c => c.OccupationPricingId == occupationPricingId && c.IsActive)
                .OrderBy(c => c.DisplayOrder)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }
    }
}
