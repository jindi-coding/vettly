// <copyright file="AdminBillingService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service;

using Microsoft.Extensions.Logging;
using Vettly.Dto;
using Vettly.Dto.Requests.Billing;
using Vettly.Dto.Response.Billing;
using Vettly.Entities;
using Vettly.Enums;
using Vettly.Interface.Common;
using Vettly.Interface.Repositories;
using Vettly.Interface.Services;
using Vettly.Utilities;

/// <summary>
/// Provides admin-facing billing management including plan CRUD, subscription oversight, and dashboard aggregates.
/// </summary>
internal class AdminBillingService(
    ILogger<AdminBillingService> logger,
    IUnitOfWork unitOfWork,
    IBillingPlanRepository billingPlanRepository,
    IEmployerSubscriptionRepository employerSubscriptionRepository,
    IWorkerAccessRepository workerAccessRepository,
    IProfileUnlockCreditRepository profileUnlockCreditRepository,
    IPaymentRepository paymentRepository) : IAdminBillingService
{
    /// <summary>
    /// Returns aggregated billing statistics for the admin dashboard including plan counts, subscription activity, and revenue totals.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A dashboard snapshot covering all active plans, subscriptions, worker access, and revenue.</returns>
    public async Task<ResponseDto<AdminBillingDashboardResponseDto>> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var allPlans = await billingPlanRepository.GetAllAsync(asNoTracking: true);
            var allSubscriptions = await employerSubscriptionRepository.GetAllAsync(asNoTracking: true);
            var allWorkerAccess = await workerAccessRepository.GetAllAsync(asNoTracking: true);
            var allCredits = await profileUnlockCreditRepository.GetAllAsync(asNoTracking: true);
            var completedPayments = await paymentRepository.GetAllAsync(p => p.Status == PaymentStatus.Completed, asNoTracking: true);

            var now = DateTime.UtcNow;
            var startOfMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);

            return new ResponseDto<AdminBillingDashboardResponseDto>
            {
                Data = new AdminBillingDashboardResponseDto
                {
                    TotalActivePlans = allPlans.Count(p => p.IsActive),
                    TotalInactivePlans = allPlans.Count(p => !p.IsActive),
                    TotalActiveEmployerSubscriptions = allSubscriptions.Count(s => s.Status == SubscriptionStatus.Active),
                    TotalExpiredEmployerSubscriptions = allSubscriptions.Count(s => s.Status == SubscriptionStatus.Expired),
                    TotalActiveWorkerAccess = allWorkerAccess.Count(a => a.Status == EntitlementStatus.Active),
                    TotalExpiredWorkerAccess = allWorkerAccess.Count(a => a.Status == EntitlementStatus.Expired),
                    SubscriptionsExpiringIn30Days = allSubscriptions.Count(s => s.Status == SubscriptionStatus.Active && s.ExpiryDate > now && s.ExpiryDate <= now.AddDays(30)),
                    SubscriptionsExpiringIn7Days = allSubscriptions.Count(s => s.Status == SubscriptionStatus.Active && s.ExpiryDate > now && s.ExpiryDate <= now.AddDays(7)),
                    WorkerAccessExpiringIn30Days = allWorkerAccess.Count(a => a.Status == EntitlementStatus.Active && a.AccessExpiryDate > now && a.AccessExpiryDate <= now.AddDays(30)),
                    WorkerAccessExpiringIn7Days = allWorkerAccess.Count(a => a.Status == EntitlementStatus.Active && a.AccessExpiryDate > now && a.AccessExpiryDate <= now.AddDays(7)),
                    TotalRevenueAllTime = completedPayments.Sum(p => p.Amount),
                    TotalRevenueThisMonth = completedPayments.Where(p => p.PaidAt >= startOfMonth).Sum(p => p.Amount),
                    TotalUnlockCreditsIssued = allCredits.Sum(c => c.TotalCredits),
                    TotalUnlockCreditsConsumed = allCredits.Sum(c => c.ConsumedCredits),
                },
                Validation = CustomValidation.Successful,
            };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while retrieving admin billing dashboard.");
            return new ResponseDto<AdminBillingDashboardResponseDto> { Validation = CustomValidation.InternalServerError };
        }
    }

    /// <summary>
    /// Returns all billing plans ordered by display order and name.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The full list of billing plan DTOs.</returns>
    public async Task<ResponseDto<List<BillingPlanResponseDto>>> GetAllPlansAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var plans = await billingPlanRepository.GetAllAsync(asNoTracking: true);
            return new ResponseDto<List<BillingPlanResponseDto>>
            {
                Data = plans.OrderBy(p => p.DisplayOrder).ThenBy(p => p.Name).Select(MapBillingPlan).ToList(),
                Validation = CustomValidation.Successful,
            };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while retrieving all billing plans.");
            return new ResponseDto<List<BillingPlanResponseDto>> { Validation = CustomValidation.InternalServerError };
        }
    }

    /// <summary>
    /// Creates a new billing plan. Returns a conflict response if a plan with the same code already exists.
    /// </summary>
    /// <param name="request">The plan creation details.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The newly created billing plan.</returns>
    public async Task<ResponseDto<BillingPlanResponseDto>> CreatePlanAsync(
        AdminCreateBillingPlanRequestDto request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var existing = await billingPlanRepository.GetByCodeAsync(request.Code, cancellationToken);
            if (existing != null)
            {
                return new ResponseDto<BillingPlanResponseDto> { Validation = CustomValidation.Conflict };
            }

            var adminUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            var createdBy = adminUser?.Id ?? "system";

            var plan = new BillingPlanEntity
            {
                Code = request.Code.ToUpperInvariant(),
                Name = request.Name,
                Description = request.Description,
                PlanType = request.PlanType,
                DurationDays = request.DurationDays,
                CreditAmount = request.CreditAmount,
                ViewCreditAmount = request.ViewCreditAmount ?? request.CreditAmount,
                HireCreditAmount = request.HireCreditAmount,
                Price = request.Price,
                Currency = string.IsNullOrWhiteSpace(request.Currency) ? "ZAR" : request.Currency.ToUpperInvariant(),
                IsRecurring = request.IsRecurring,
                IsActive = true,
                DisplayOrder = request.DisplayOrder,
                Metadata = request.Metadata,
                CreatedUser = createdBy,
                CreatedDate = DateTime.UtcNow,
            };

            await unitOfWork.ExecuteInTransactionAsync(
                async () =>
            {
                await billingPlanRepository.CreateAsync(plan, 0, cancellationToken);
            },
                cancellationToken);

            logger.LogInformation("Admin created billing plan {Code} ({PlanType}).", plan.Code, plan.PlanType);
            return new ResponseDto<BillingPlanResponseDto>
            {
                Data = MapBillingPlan(plan),
                Validation = CustomValidation.Successful,
            };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while creating billing plan {Code}.", request.Code);
            return new ResponseDto<BillingPlanResponseDto> { Validation = CustomValidation.InternalServerError };
        }
    }

    /// <summary>
    /// Updates mutable fields of an existing billing plan identified by its ID.
    /// </summary>
    /// <param name="planId">The ID of the billing plan to update.</param>
    /// <param name="request">The fields to update; null values are ignored.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated billing plan, or not-found if the plan does not exist.</returns>
    public async Task<ResponseDto<BillingPlanResponseDto>> UpdatePlanAsync(
        int planId,
        AdminUpdateBillingPlanRequestDto request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var plan = await billingPlanRepository.GetAsync(p => p.Id == planId);
            if (plan == null)
            {
                return new ResponseDto<BillingPlanResponseDto> { Validation = CustomValidation.NotFound };
            }

            if (request.Name is not null)
            {
                plan.Name = request.Name;
            }

            if (request.Description is not null)
            {
                plan.Description = request.Description;
            }

            if (request.DurationDays.HasValue)
            {
                plan.DurationDays = request.DurationDays;
            }

            if (request.CreditAmount.HasValue)
            {
                plan.CreditAmount = request.CreditAmount;
            }

            if (request.ViewCreditAmount.HasValue)
            {
                plan.ViewCreditAmount = request.ViewCreditAmount;
            }

            if (request.HireCreditAmount.HasValue)
            {
                plan.HireCreditAmount = request.HireCreditAmount;
            }

            if (request.Price.HasValue)
            {
                plan.Price = request.Price.Value;
            }

            if (request.DisplayOrder.HasValue)
            {
                plan.DisplayOrder = request.DisplayOrder.Value;
            }

            if (request.Metadata is not null)
            {
                plan.Metadata = request.Metadata;
            }

            await unitOfWork.Commit(cancellationToken);

            logger.LogInformation("Admin updated billing plan {PlanId} ({Code}).", plan.Id, plan.Code);
            return new ResponseDto<BillingPlanResponseDto>
            {
                Data = MapBillingPlan(plan),
                Validation = CustomValidation.Successful,
            };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while updating billing plan {PlanId}.", planId);
            return new ResponseDto<BillingPlanResponseDto> { Validation = CustomValidation.InternalServerError };
        }
    }

    /// <summary>
    /// Activates or deactivates a billing plan, controlling its visibility to purchasers.
    /// </summary>
    /// <param name="planId">The ID of the billing plan to update.</param>
    /// <param name="isActive">The desired active state.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated billing plan, or not-found if the plan does not exist.</returns>
    public async Task<ResponseDto<BillingPlanResponseDto>> SetPlanActiveStateAsync(
        int planId,
        bool isActive,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var plan = await billingPlanRepository.GetAsync(p => p.Id == planId);
            if (plan == null)
            {
                return new ResponseDto<BillingPlanResponseDto> { Validation = CustomValidation.NotFound };
            }

            plan.IsActive = isActive;
            await unitOfWork.Commit(cancellationToken);

            logger.LogInformation("Admin set billing plan {PlanId} IsActive={IsActive}.", plan.Id, isActive);
            return new ResponseDto<BillingPlanResponseDto>
            {
                Data = MapBillingPlan(plan),
                Validation = CustomValidation.Successful,
            };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while updating active state for billing plan {PlanId}.", planId);
            return new ResponseDto<BillingPlanResponseDto> { Validation = CustomValidation.InternalServerError };
        }
    }

    /// <summary>
    /// Returns all employer subscriptions ordered by creation date descending, with associated plan details.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The list of employer subscription DTOs.</returns>
    public async Task<ResponseDto<List<EmployerSubscriptionResponseDto>>> GetAllEmployerSubscriptionsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var subscriptions = await employerSubscriptionRepository.GetAllAsync(asNoTracking: true);
            var result = new List<EmployerSubscriptionResponseDto>();

            foreach (var subscription in subscriptions.OrderByDescending(s => s.CreatedDate))
            {
                var full = await employerSubscriptionRepository.GetWithPlanAsync(subscription.Id, cancellationToken);
                if (full != null)
                {
                    result.Add(MapEmployerSubscription(full));
                }
            }

            return new ResponseDto<List<EmployerSubscriptionResponseDto>>
            {
                Data = result,
                Validation = CustomValidation.Successful,
            };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while retrieving all employer subscriptions.");
            return new ResponseDto<List<EmployerSubscriptionResponseDto>> { Validation = CustomValidation.InternalServerError };
        }
    }

    /// <summary>
    /// Returns all worker access records ordered by creation date descending, with associated plan details.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The list of worker access DTOs.</returns>
    public async Task<ResponseDto<List<WorkerAccessResponseDto>>> GetAllWorkerAccessAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var records = await workerAccessRepository.GetAllAsync(asNoTracking: true);
            var result = new List<WorkerAccessResponseDto>();

            foreach (var record in records.OrderByDescending(a => a.CreatedDate))
            {
                var full = await workerAccessRepository.GetWithPlanAsync(record.Id, cancellationToken);
                if (full != null)
                {
                    result.Add(MapWorkerAccess(full));
                }
            }

            return new ResponseDto<List<WorkerAccessResponseDto>>
            {
                Data = result,
                Validation = CustomValidation.Successful,
            };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while retrieving all worker access records.");
            return new ResponseDto<List<WorkerAccessResponseDto>> { Validation = CustomValidation.InternalServerError };
        }
    }

    private static BillingPlanResponseDto MapBillingPlan(BillingPlanEntity entity) => new()
    {
        Id = entity.Id,
        Code = entity.Code,
        Name = entity.Name,
        Description = entity.Description,
        PlanType = entity.PlanType,
        DurationDays = entity.DurationDays,
        CreditAmount = entity.CreditAmount,
        ViewCreditAmount = entity.ViewCreditAmount ?? entity.CreditAmount,
        HireCreditAmount = entity.HireCreditAmount,
        Price = entity.Price,
        Currency = entity.Currency,
        IsRecurring = entity.IsRecurring,
        IsActive = entity.IsActive,
        DisplayOrder = entity.DisplayOrder,
    };

    private static EmployerSubscriptionResponseDto MapEmployerSubscription(EmployerSubscriptionEntity entity) => new()
    {
        Id = entity.Id,
        EmployerProfileId = entity.EmployerProfileId,
        BillingPlan = MapBillingPlan(entity.BillingPlan),
        StartDate = entity.StartDate,
        ExpiryDate = entity.ExpiryDate,
        Status = entity.Status,
        IncludedUnlockCredits = entity.IncludedUnlockCredits,
        RemainingUnlockCredits = entity.RemainingUnlockCredits,
        IncludedViewCredits = entity.IncludedUnlockCredits,
        RemainingViewCredits = entity.RemainingUnlockCredits,
        IncludedHireCredits = entity.IncludedHireCredits,
        RemainingHireCredits = entity.RemainingHireCredits,
        LastRenewalDate = entity.LastRenewalDate,
        IsExpired = entity.IsExpired,
        IsCurrentlyActive = entity.IsCurrentlyActive,
        DaysUntilExpiry = Math.Max(0, (int)(entity.ExpiryDate - DateTime.UtcNow).TotalDays),
    };

    private static WorkerAccessResponseDto MapWorkerAccess(WorkerAccessEntity entity) => new()
    {
        Id = entity.Id,
        WorkerProfileId = entity.WorkerProfileId,
        BillingPlan = MapBillingPlan(entity.BillingPlan),
        AccessStartDate = entity.AccessStartDate,
        AccessExpiryDate = entity.AccessExpiryDate,
        Status = entity.Status,
        LastRenewalDate = entity.LastRenewalDate,
        IsExpired = entity.IsExpired,
        IsCurrentlyActive = entity.IsCurrentlyActive,
        DaysUntilExpiry = Math.Max(0, (int)(entity.AccessExpiryDate - DateTime.UtcNow).TotalDays),
    };
}
