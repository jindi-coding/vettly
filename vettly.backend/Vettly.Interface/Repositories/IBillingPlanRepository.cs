// <copyright file="IBillingPlanRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories
{
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Common;

    /// <summary>
    /// Provides persistence and query operations for billing plan definitions.
    /// </summary>
    public interface IBillingPlanRepository : IRepositoryBase<BillingPlanEntity>
    {
        /// <summary>
        /// Returns the billing plan with the specified unique code, or null if not found.
        /// </summary>
        /// <param name="code">The unique plan code to look up.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<BillingPlanEntity?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all billing plans of the specified type.
        /// </summary>
        /// <param name="planType">The plan type to filter by.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<List<BillingPlanEntity>> GetByPlanTypeAsync(BillingPlanType planType, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all currently active billing plans.
        /// </summary>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<List<BillingPlanEntity>> GetActivePlansAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all active billing plans available to employers.
        /// </summary>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<List<BillingPlanEntity>> GetEmployerPlansAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all active billing plans available to workers.
        /// </summary>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<List<BillingPlanEntity>> GetWorkerPlansAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all active profile unlock credit packages.
        /// </summary>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<List<BillingPlanEntity>> GetUnlockPackagesAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all active premium support plans.
        /// </summary>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<List<BillingPlanEntity>> GetPremiumSupportPlansAsync(CancellationToken cancellationToken = default);
    }
}
