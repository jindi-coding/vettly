// <copyright file="ProfileUnlockCreditRepository.cs" company="Vettly Powered by Jindi Holdings">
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
    /// EF Core repository implementation for employer profile unlock credit pools, providing
    /// query methods for active, all, expired, and plan-specific credits.
    /// </summary>
    internal class ProfileUnlockCreditRepository(VettlyContext context) : RepositoryBase<ProfileUnlockCreditEntity>(context), IProfileUnlockCreditRepository
    {
        /// <summary>
        /// Returns the active profile unlock credit pool for the specified employer that still has
        /// remaining credits, including the associated billing plan, or <c>null</c> if none exists.
        /// </summary>
        /// <param name="employerProfileId">The employer profile identifier.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>The active credit pool with its billing plan, or <c>null</c>.</returns>
        public async Task<ProfileUnlockCreditEntity?> GetActiveByEmployerIdAsync(int employerProfileId, CancellationToken cancellationToken = default)
        {
            return await this.GetAsync(
                x => x.EmployerProfileId == employerProfileId && x.IsActive && x.RemainingCredits > 0,
                x => x.Include(c => c.BillingPlan),
                asNoTracking: true);
        }

        /// <summary>
        /// Returns all profile unlock credit pools for the specified employer, including billing plan details.
        /// </summary>
        /// <param name="employerProfileId">The employer profile identifier.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>A list of all credit pools for the employer.</returns>
        public async Task<List<ProfileUnlockCreditEntity>> GetByEmployerIdAsync(int employerProfileId, CancellationToken cancellationToken = default)
        {
            return await this.GetAllAsync(
                x => x.EmployerProfileId == employerProfileId,
                x => x.Include(c => c.BillingPlan),
                asNoTracking: true);
        }

        /// <summary>
        /// Returns all active profile unlock credit pools whose expiry date has already passed.
        /// </summary>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>A list of expired but not yet deactivated credit pools.</returns>
        public async Task<List<ProfileUnlockCreditEntity>> GetExpiredCreditsAsync(CancellationToken cancellationToken = default)
        {
            return await this.GetAllAsync(
                x => x.IsActive && x.ExpiryDate != null && x.ExpiryDate < DateTime.UtcNow,
                x => x.Include(c => c.BillingPlan),
                asNoTracking: true);
        }

        /// <summary>
        /// Returns all profile unlock credit pools associated with the specified billing plan,
        /// including billing plan details.
        /// </summary>
        /// <param name="billingPlanId">The billing plan identifier to filter by.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>A list of credit pools for the given billing plan.</returns>
        public async Task<List<ProfileUnlockCreditEntity>> GetByBillingPlanIdAsync(int billingPlanId, CancellationToken cancellationToken = default)
        {
            return await this.GetAllAsync(
                x => x.BillingPlanId == billingPlanId,
                x => x.Include(c => c.BillingPlan),
                asNoTracking: true);
        }
    }
}
