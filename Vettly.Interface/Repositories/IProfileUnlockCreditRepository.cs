// <copyright file="IProfileUnlockCreditRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories
{
    using Vettly.Entities;
    using Vettly.Interface.Common;

    /// <summary>
    /// Provides persistence and query operations for employer profile unlock credit balances.
    /// </summary>
    public interface IProfileUnlockCreditRepository : IRepositoryBase<ProfileUnlockCreditEntity>
    {
        /// <summary>
        /// Returns the currently active unlock credit record for the specified employer, or null if none exists.
        /// </summary>
        /// <param name="employerProfileId">The numeric ID of the employer profile.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<ProfileUnlockCreditEntity?> GetActiveByEmployerIdAsync(int employerProfileId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all credit records for the specified employer.
        /// </summary>
        /// <param name="employerProfileId">The numeric ID of the employer profile.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<List<ProfileUnlockCreditEntity>> GetByEmployerIdAsync(int employerProfileId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all credit records whose expiry date has passed and whose status has not yet been updated.
        /// </summary>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<List<ProfileUnlockCreditEntity>> GetExpiredCreditsAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all credit records linked to the specified billing plan.
        /// </summary>
        /// <param name="billingPlanId">The identifier of the billing plan to filter by.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<List<ProfileUnlockCreditEntity>> GetByBillingPlanIdAsync(int billingPlanId, CancellationToken cancellationToken = default);
    }
}
