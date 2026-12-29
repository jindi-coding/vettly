// <copyright file="EmployerSubscriptionRepository.cs" company="Vettly Powered by Jindi Holdings">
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
    /// EF Core repository implementation for employer subscription records, providing
    /// query methods to retrieve active, expired, and expiring subscriptions.
    /// </summary>
    internal class EmployerSubscriptionRepository(VettlyContext context) : RepositoryBase<EmployerSubscriptionEntity>(context), IEmployerSubscriptionRepository
    {
        /// <summary>
        /// Returns the currently active subscription for the specified employer, including its billing
        /// plan, or <c>null</c> if no active subscription exists.
        /// </summary>
        /// <param name="employerProfileId">The employer profile identifier.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>The active employer subscription with its billing plan, or <c>null</c>.</returns>
        public async Task<EmployerSubscriptionEntity?> GetActiveByEmployerIdAsync(int employerProfileId, CancellationToken cancellationToken = default)
        {
            return await this.GetAsync(
                x => x.EmployerProfileId == employerProfileId && x.IsActive && x.Status == SubscriptionStatus.Active,
                x => x.Include(s => s.BillingPlan),
                asNoTracking: true);
        }

        /// <summary>
        /// Returns all subscriptions belonging to the specified employer.
        /// </summary>
        /// <param name="employerProfileId">The employer profile identifier.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>A list of all employer subscriptions.</returns>
        public async Task<List<EmployerSubscriptionEntity>> GetByEmployerIdAsync(int employerProfileId, CancellationToken cancellationToken = default)
        {
            return await this.GetAllAsync(x => x.EmployerProfileId == employerProfileId, asNoTracking: true);
        }

        /// <summary>
        /// Returns all subscriptions that are still marked active but whose expiry date has passed.
        /// </summary>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>A list of expired but not yet deactivated subscriptions.</returns>
        public async Task<List<EmployerSubscriptionEntity>> GetExpiredSubscriptionsAsync(CancellationToken cancellationToken = default)
        {
            return await this.GetAllAsync(x => x.IsActive && x.ExpiryDate < DateTime.UtcNow, asNoTracking: true);
        }

        /// <summary>
        /// Returns all active subscriptions expiring within the next <paramref name="days"/> days.
        /// </summary>
        /// <param name="days">The number of days ahead to look for expiring subscriptions.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>A list of active subscriptions expiring within the threshold period.</returns>
        public async Task<List<EmployerSubscriptionEntity>> GetExpiringSoonAsync(int days, CancellationToken cancellationToken = default)
        {
            var threshold = DateTime.UtcNow.AddDays(days);
            return await this.GetAllAsync(
                x => x.IsActive && x.ExpiryDate <= threshold && x.ExpiryDate > DateTime.UtcNow && x.Status == SubscriptionStatus.Active,
                x => x.Include(s => s.EmployerProfile).Include(s => s.BillingPlan),
                asNoTracking: true);
        }

        /// <summary>
        /// Returns the subscription with the given identifier, including its associated billing plan,
        /// or <c>null</c> if not found.
        /// </summary>
        /// <param name="subscriptionId">The subscription identifier.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>The subscription with its billing plan, or <c>null</c>.</returns>
        public async Task<EmployerSubscriptionEntity?> GetWithPlanAsync(int subscriptionId, CancellationToken cancellationToken = default)
        {
            return await this.GetAsync(
                x => x.Id == subscriptionId,
                x => x.Include(s => s.BillingPlan),
                asNoTracking: true);
        }
    }
}
