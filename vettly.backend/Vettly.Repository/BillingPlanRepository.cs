// <copyright file="BillingPlanRepository.cs" company="Vettly Powered by Jindi Holdings">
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
    /// EF Core repository implementation for billing plan definitions, providing
    /// query methods filtered by plan code, type, and active status.
    /// </summary>
    internal class BillingPlanRepository(VettlyContext context) : RepositoryBase<BillingPlanEntity>(context), IBillingPlanRepository
    {
        /// <summary>
        /// Returns the active billing plan whose unique code matches <paramref name="code"/>, or
        /// <c>null</c> if not found.
        /// </summary>
        /// <param name="code">The unique plan code to look up.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>The matching billing plan, or <c>null</c>.</returns>
        public async Task<BillingPlanEntity?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
        {
            return await this.GetAsync(x => x.Code == code, asNoTracking: true);
        }

        /// <summary>
        /// Returns all active billing plans of the specified <paramref name="planType"/>.
        /// </summary>
        /// <param name="planType">The plan type to filter by.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>A list of active plans of the given type.</returns>
        public async Task<List<BillingPlanEntity>> GetByPlanTypeAsync(BillingPlanType planType, CancellationToken cancellationToken = default)
        {
            return await this.GetAllAsync(x => x.PlanType == planType && x.IsActive, asNoTracking: true);
        }

        /// <summary>
        /// Returns all active billing plans regardless of type.
        /// </summary>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>A list of all active billing plans.</returns>
        public async Task<List<BillingPlanEntity>> GetActivePlansAsync(CancellationToken cancellationToken = default)
        {
            return await this.GetAllAsync(x => x.IsActive, asNoTracking: true);
        }

        /// <summary>
        /// Returns all active billing plans applicable to employers (EmployerAccess and Subscription types).
        /// </summary>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>A list of active employer-targeted billing plans.</returns>
        public async Task<List<BillingPlanEntity>> GetEmployerPlansAsync(CancellationToken cancellationToken = default)
        {
            return await this.GetAllAsync(
                x => x.IsActive &&
                    (x.PlanType == BillingPlanType.EmployerAccess ||
                     x.PlanType == BillingPlanType.Subscription ||
                     x.Code == "EMPLOYER_ACCESS" ||
                     x.Code == "EMPLOYER_GROWTH" ||
                     x.Code == "EMPLOYER_PRO"),
                asNoTracking: true);
        }

        /// <summary>
        /// Returns all active billing plans of type <see cref="BillingPlanType.WorkerVerification"/>.
        /// </summary>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>A list of active worker verification billing plans.</returns>
        public async Task<List<BillingPlanEntity>> GetWorkerPlansAsync(CancellationToken cancellationToken = default)
        {
            return await this.GetAllAsync(x => x.IsActive && x.PlanType == BillingPlanType.WorkerVerification, asNoTracking: true);
        }

        /// <summary>
        /// Returns all active billing plans of type <see cref="BillingPlanType.UnlockPackage"/>.
        /// </summary>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>A list of active profile unlock package plans.</returns>
        public async Task<List<BillingPlanEntity>> GetUnlockPackagesAsync(CancellationToken cancellationToken = default)
        {
            return await this.GetAllAsync(x => x.IsActive && x.PlanType == BillingPlanType.UnlockPackage, asNoTracking: true);
        }

        /// <summary>
        /// Returns all active billing plans of type <see cref="BillingPlanType.PremiumSupport"/>.
        /// </summary>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>A list of active premium support billing plans.</returns>
        public async Task<List<BillingPlanEntity>> GetPremiumSupportPlansAsync(CancellationToken cancellationToken = default)
        {
            return await this.GetAllAsync(x => x.IsActive && x.PlanType == BillingPlanType.PremiumSupport, asNoTracking: true);
        }
    }
}
