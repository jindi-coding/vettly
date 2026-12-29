// <copyright file="IEmployerSubscriptionRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories
{
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Common;

    /// <summary>
    /// Provides persistence and query operations for employer subscription records.
    /// </summary>
    public interface IEmployerSubscriptionRepository : IRepositoryBase<EmployerSubscriptionEntity>
    {
        /// <summary>
        /// Returns the currently active subscription for the specified employer, or null if none exists.
        /// </summary>
        /// <param name="employerProfileId">The numeric ID of the employer profile.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<EmployerSubscriptionEntity?> GetActiveByEmployerIdAsync(int employerProfileId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all subscriptions for the specified employer, ordered by creation date descending.
        /// </summary>
        /// <param name="employerProfileId">The numeric ID of the employer profile.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<List<EmployerSubscriptionEntity>> GetByEmployerIdAsync(int employerProfileId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all subscriptions whose end date has passed and whose status has not yet been updated to Expired.
        /// </summary>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<List<EmployerSubscriptionEntity>> GetExpiredSubscriptionsAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all active subscriptions expiring within the specified number of days.
        /// </summary>
        /// <param name="days">The number of days ahead to look for expiring subscriptions.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<List<EmployerSubscriptionEntity>> GetExpiringSoonAsync(int days, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns the subscription with its associated billing plan loaded, or null if not found.
        /// </summary>
        /// <param name="subscriptionId">The identifier of the subscription to retrieve.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<EmployerSubscriptionEntity?> GetWithPlanAsync(int subscriptionId, CancellationToken cancellationToken = default);
    }
}
