// <copyright file="WorkerAccessRepository.cs" company="Vettly Powered by Jindi Holdings">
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
    /// EF Core repository implementation for worker access entitlement records, providing
    /// query methods for active, all, expired, and expiring-soon access entries.
    /// </summary>
    internal class WorkerAccessRepository(VettlyContext context) : RepositoryBase<WorkerAccessEntity>(context), IWorkerAccessRepository
    {
        /// <summary>
        /// Returns the currently active access entitlement for the specified worker, including its
        /// billing plan, or <c>null</c> if none exists.
        /// </summary>
        /// <param name="workerProfileId">The worker profile identifier.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>The active worker access entitlement with its billing plan, or <c>null</c>.</returns>
        public async Task<WorkerAccessEntity?> GetActiveByWorkerIdAsync(int workerProfileId, CancellationToken cancellationToken = default)
        {
            return await this.GetAsync(
                x => x.WorkerProfileId == workerProfileId && x.IsActive && x.Status == EntitlementStatus.Active,
                x => x.Include(a => a.BillingPlan),
                asNoTracking: true);
        }

        /// <summary>
        /// Returns all access entitlements belonging to the specified worker.
        /// </summary>
        /// <param name="workerProfileId">The worker profile identifier.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>A list of all access entitlements for the worker.</returns>
        public async Task<List<WorkerAccessEntity>> GetByWorkerIdAsync(int workerProfileId, CancellationToken cancellationToken = default)
        {
            return await this.GetAllAsync(x => x.WorkerProfileId == workerProfileId, asNoTracking: true);
        }

        /// <summary>
        /// Returns all access entitlements that are still marked active but whose expiry date
        /// has already passed.
        /// </summary>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>A list of expired but not yet deactivated worker access entitlements.</returns>
        public async Task<List<WorkerAccessEntity>> GetExpiredAccessAsync(CancellationToken cancellationToken = default)
        {
            return await this.GetAllAsync(x => x.IsActive && x.AccessExpiryDate < DateTime.UtcNow, asNoTracking: true);
        }

        /// <summary>
        /// Returns all active worker access entitlements expiring within the next
        /// <paramref name="days"/> days.
        /// </summary>
        /// <param name="days">The number of days ahead to look for expiring entitlements.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>A list of active entitlements expiring within the threshold period.</returns>
        public async Task<List<WorkerAccessEntity>> GetExpiringSoonAsync(int days, CancellationToken cancellationToken = default)
        {
            var threshold = DateTime.UtcNow.AddDays(days);
            return await this.GetAllAsync(
                x => x.IsActive && x.AccessExpiryDate <= threshold && x.AccessExpiryDate > DateTime.UtcNow && x.Status == EntitlementStatus.Active,
                x => x.Include(a => a.WorkerProfile).ThenInclude(p => p.User).Include(a => a.BillingPlan),
                asNoTracking: true);
        }

        /// <summary>
        /// Returns the worker access entitlement with the given identifier, including its associated
        /// billing plan, or <c>null</c> if not found.
        /// </summary>
        /// <param name="workerAccessId">The worker access entitlement identifier.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>The worker access entitlement with its billing plan, or <c>null</c>.</returns>
        public async Task<WorkerAccessEntity?> GetWithPlanAsync(int workerAccessId, CancellationToken cancellationToken = default)
        {
            return await this.GetAsync(
                x => x.Id == workerAccessId,
                x => x.Include(a => a.BillingPlan),
                asNoTracking: true);
        }
    }
}
