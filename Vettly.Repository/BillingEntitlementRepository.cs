// <copyright file="BillingEntitlementRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository
{
    using Microsoft.EntityFrameworkCore;
    using Vettly.Data.Context;
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Repositories;
    using Vettly.Repository.Common;

    /// <summary>
    /// EF Core repository implementation for billing entitlement records, providing
    /// query methods scoped by user, type, and expiry status.
    /// </summary>
    internal class BillingEntitlementRepository(VettlyContext context) : RepositoryBase<BillingEntitlementEntity>(context), IBillingEntitlementRepository
    {
        /// <summary>
        /// Returns all billing entitlements belonging to the specified user.
        /// </summary>
        /// <param name="userId">The application user identifier.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>A list of all entitlements for the user.</returns>
        public async Task<List<BillingEntitlementEntity>> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default)
        {
            return await this.GetAllAsync(x => x.UserId == userId, asNoTracking: true);
        }

        /// <summary>
        /// Returns all active billing entitlements belonging to the specified user.
        /// </summary>
        /// <param name="userId">The application user identifier.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>A list of active entitlements for the user.</returns>
        public async Task<List<BillingEntitlementEntity>> GetActiveByUserIdAsync(string userId, CancellationToken cancellationToken = default)
        {
            return await this.GetAllAsync(x => x.UserId == userId && x.IsActive, asNoTracking: true);
        }

        /// <summary>
        /// Returns the active billing entitlement for the specified user and entitlement type, or
        /// <c>null</c> if none exists.
        /// </summary>
        /// <param name="userId">The application user identifier.</param>
        /// <param name="entitlementType">The entitlement type code to match.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>The matching active entitlement, or <c>null</c>.</returns>
        public async Task<BillingEntitlementEntity?> GetByUserIdAndTypeAsync(string userId, string entitlementType, CancellationToken cancellationToken = default)
        {
            return await this.GetAsync(
                x => x.UserId == userId && x.EntitlementType == entitlementType && x.IsActive,
                asNoTracking: true);
        }

        /// <summary>
        /// Returns all billing entitlements of the specified type.
        /// </summary>
        /// <param name="entitlementType">The entitlement type code to filter by.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>A list of entitlements matching the given type.</returns>
        public async Task<List<BillingEntitlementEntity>> GetByTypeAsync(string entitlementType, CancellationToken cancellationToken = default)
        {
            return await this.GetAllAsync(x => x.EntitlementType == entitlementType, asNoTracking: true);
        }

        /// <summary>
        /// Returns all billing entitlements that are still marked active but whose expiry date
        /// has already passed.
        /// </summary>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>A list of expired entitlements that have not yet been deactivated.</returns>
        public async Task<List<BillingEntitlementEntity>> GetExpiredEntitlementsAsync(CancellationToken cancellationToken = default)
        {
            return await this.GetAllAsync(x => x.IsActive && x.ExpiresAt != null && x.ExpiresAt < DateTime.UtcNow, asNoTracking: true);
        }
    }
}
