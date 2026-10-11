// <copyright file="IOccupationVerificationCheckConfigRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories
{
    using Vettly.Entities;
    using Vettly.Interface.Common;

    /// <summary>
    /// Repository for occupation verification check configuration records.
    /// </summary>
    public interface IOccupationVerificationCheckConfigRepository : IRepositoryBase<OccupationVerificationCheckConfigEntity>
    {
        /// <summary>
        /// Returns all check configurations for the given occupation pricing record, ordered for display.
        /// </summary>
        /// <param name="occupationPricingId">The occupation pricing record to retrieve checks for.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>An ordered list of check configurations; empty when none are configured.</returns>
        Task<List<OccupationVerificationCheckConfigEntity>> GetByOccupationPricingIdAsync(int occupationPricingId, CancellationToken cancellationToken = default);
    }
}
