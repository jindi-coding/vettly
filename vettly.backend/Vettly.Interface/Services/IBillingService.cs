// <copyright file="IBillingService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services;

using Vettly.Dto;
using Vettly.Dto.Response.Billing;

/// <summary>
/// Provides billing plan discovery and user billing dashboard data.
/// </summary>
public interface IBillingService
{
    /// <summary>
    /// Returns all billing plans available on the platform.
    /// </summary>
    /// <param name="cancellationToken">Token to observe for cancellation.</param>
    /// <returns>A response containing all active billing plans.</returns>
    Task<ResponseDto<BillingPlanListResponseDto>> GetAllBillingPlansAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the billing dashboard summary for the currently authenticated employer.
    /// </summary>
    /// <param name="cancellationToken">Token to observe for cancellation.</param>
    /// <returns>Subscription, unlock credits, and payment history for the employer.</returns>
    Task<ResponseDto<BillingDashboardResponseDto>> GetEmployerBillingDashboardAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the billing dashboard summary for the currently authenticated worker.
    /// </summary>
    /// <param name="cancellationToken">Token to observe for cancellation.</param>
    /// <returns>Activation status and payment history for the worker.</returns>
    Task<ResponseDto<WorkerBillingDashboardResponseDto>> GetWorkerBillingDashboardAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns all active billing plans available to employers.
    /// </summary>
    /// <param name="cancellationToken">Token to observe for cancellation.</param>
    Task<ResponseDto<List<BillingPlanResponseDto>>> GetEmployerPlansAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns all active billing plans available to workers.
    /// </summary>
    /// <param name="cancellationToken">Token to observe for cancellation.</param>
    Task<ResponseDto<List<BillingPlanResponseDto>>> GetWorkerPlansAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns all active profile unlock credit packages.
    /// </summary>
    /// <param name="cancellationToken">Token to observe for cancellation.</param>
    Task<ResponseDto<List<BillingPlanResponseDto>>> GetUnlockPackagesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns all active premium support plans.
    /// </summary>
    /// <param name="cancellationToken">Token to observe for cancellation.</param>
    Task<ResponseDto<List<BillingPlanResponseDto>>> GetPremiumSupportPlansAsync(CancellationToken cancellationToken = default);
}
