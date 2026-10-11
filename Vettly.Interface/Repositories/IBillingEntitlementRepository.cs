// <copyright file="IBillingEntitlementRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories
{
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Common;

    /// <summary>
    /// Provides persistence and query operations for billing entitlement records.
    /// </summary>
    public interface IBillingEntitlementRepository : IRepositoryBase<BillingEntitlementEntity>
    {
        /// <summary>
        /// Returns all entitlements belonging to the specified user.
        /// </summary>
        /// <param name="userId">The application user ID to query.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<List<BillingEntitlementEntity>> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns only the active entitlements for the specified user.
        /// </summary>
        /// <param name="userId">The application user ID to query.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<List<BillingEntitlementEntity>> GetActiveByUserIdAsync(string userId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns the entitlement of the specified type for the given user, or null if none exists.
        /// </summary>
        /// <param name="userId">The application user ID to query.</param>
        /// <param name="entitlementType">The entitlement type string to match.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<BillingEntitlementEntity?> GetByUserIdAndTypeAsync(string userId, string entitlementType, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all entitlements of the specified type across all users.
        /// </summary>
        /// <param name="entitlementType">The entitlement type string to match.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<List<BillingEntitlementEntity>> GetByTypeAsync(string entitlementType, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all entitlements whose expiry date has passed and whose status has not yet been updated to Expired.
        /// </summary>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<List<BillingEntitlementEntity>> GetExpiredEntitlementsAsync(CancellationToken cancellationToken = default);
    }
}
