// <copyright file="HireCreditPoolRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository;

using Microsoft.EntityFrameworkCore;
using Vettly.Data.Context;
using Vettly.Entities;
using Vettly.Interface.Repositories;
using Vettly.Repository.Common;

/// <summary>
/// EF Core repository implementation for employer hire credit pools, providing query methods
/// to retrieve active and all pools by employer.
/// </summary>
internal class HireCreditPoolRepository(VettlyContext context) : RepositoryBase<HireCreditPoolEntity>(context), IHireCreditPoolRepository
{
    /// <summary>
    /// Returns the active hire credit pool for the specified employer that still has remaining
    /// credits and has not expired, including its billing plan and subscription details, or
    /// <c>null</c> if none exists.
    /// </summary>
    /// <param name="employerProfileId">The employer profile identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The active hire credit pool with related entities, or <c>null</c>.</returns>
    public async Task<HireCreditPoolEntity?> GetActiveByEmployerIdAsync(int employerProfileId, CancellationToken cancellationToken = default)
    {
        return await this.GetAsync(
            x => x.EmployerProfileId == employerProfileId &&
                 x.IsActive &&
                 x.RemainingCredits > 0 &&
                 (!x.ExpiryDate.HasValue || x.ExpiryDate > DateTime.UtcNow),
            include: query => query
                .Include(c => c.BillingPlan)
                .Include(c => c.EmployerSubscription),
            asNoTracking: false);
    }

    /// <summary>
    /// Returns all hire credit pools for the specified employer, including their billing plan details.
    /// </summary>
    /// <param name="employerProfileId">The employer profile identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A list of all hire credit pools for the employer.</returns>
    public async Task<List<HireCreditPoolEntity>> GetByEmployerIdAsync(int employerProfileId, CancellationToken cancellationToken = default)
    {
        return await this.GetAllAsync(
            x => x.EmployerProfileId == employerProfileId,
            include: query => query.Include(c => c.BillingPlan),
            asNoTracking: true);
    }
}
