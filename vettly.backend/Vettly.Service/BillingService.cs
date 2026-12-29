// <copyright file="BillingService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vettly.Dto;
using Vettly.Dto.Response;
using Vettly.Dto.Response.Billing;
using Vettly.Entities;
using Vettly.Enums;
using Vettly.Interface.Common;
using Vettly.Interface.Repositories;
using Vettly.Interface.Services;
using Vettly.Utilities;

internal class BillingService(
    ILogger<BillingService> logger,
    IUnitOfWork unitOfWork,
    IBillingPlanRepository billingPlanRepository,
    IEmployerSubscriptionRepository employerSubscriptionRepository,
    IWorkerAccessRepository workerAccessRepository,
    IProfileUnlockCreditRepository profileUnlockCreditRepository,
    IHireCreditPoolRepository hireCreditPoolRepository,
    IPaymentRepository paymentRepository) : IBillingService
{
    public async Task<ResponseDto<BillingPlanListResponseDto>> GetAllBillingPlansAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var employerPlans = await billingPlanRepository.GetEmployerPlansAsync(cancellationToken);
            var workerPlans = await billingPlanRepository.GetWorkerPlansAsync(cancellationToken);
            var unlockPackages = await billingPlanRepository.GetUnlockPackagesAsync(cancellationToken);
            var premiumSupportPlans = await billingPlanRepository.GetPremiumSupportPlansAsync(cancellationToken);

            return new ResponseDto<BillingPlanListResponseDto>
            {
                Data = new BillingPlanListResponseDto
                {
                    EmployerPlans = employerPlans.Select(MapBillingPlan).ToList(),
                    WorkerPlans = workerPlans.Select(MapBillingPlan).ToList(),
                    UnlockPackages = unlockPackages.Select(MapBillingPlan).ToList(),
                    PremiumSupportPlans = premiumSupportPlans.Select(MapBillingPlan).ToList(),
                },
                Validation = CustomValidation.Successful,
            };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while retrieving all billing plans.");
            return new ResponseDto<BillingPlanListResponseDto> { Validation = CustomValidation.InternalServerError };
        }
    }

    public async Task<ResponseDto<BillingDashboardResponseDto>> GetEmployerBillingDashboardAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser?.EmployerProfile == null)
            {
                return new ResponseDto<BillingDashboardResponseDto> { Validation = CustomValidation.NotFound };
            }

            var employerProfileId = currentUser.EmployerProfile.Id;
            var activeSubscription = await employerSubscriptionRepository.GetActiveByEmployerIdAsync(employerProfileId, cancellationToken);
            var unlockCredits = await profileUnlockCreditRepository.GetByEmployerIdAsync(employerProfileId, cancellationToken);
            var hireCredits = await hireCreditPoolRepository.GetByEmployerIdAsync(employerProfileId, cancellationToken);
            var availablePlans = await billingPlanRepository.GetActivePlansAsync(cancellationToken);

            var subscriptionPayments = activeSubscription != null
                ? await paymentRepository.GetAllAsync(p => p.EmployerSubscriptionId == activeSubscription.Id, asNoTracking: true)
                : new List<PaymentEntity>();

            var activeCredits = unlockCredits.Where(c => !c.IsExpired && c.RemainingCredits > 0).ToList();
            var activeHireCredits = hireCredits.Where(c => !c.IsExpired && c.RemainingCredits > 0).ToList();
            var totalUnlocksRemaining = activeCredits.Sum(c => c.RemainingCredits);
            var totalHireCreditsRemaining = activeHireCredits.Sum(c => c.RemainingCredits);
            var daysUntilExpiry = activeSubscription != null
                ? (int)(activeSubscription.ExpiryDate - DateTime.UtcNow).TotalDays
                : 0;
            var hasPremiumSupport = activeSubscription?.BillingPlan.PlanType == BillingPlanType.PremiumSupport;

            return new ResponseDto<BillingDashboardResponseDto>
            {
                Data = new BillingDashboardResponseDto
                {
                    ActiveSubscription = activeSubscription != null ? MapEmployerSubscription(activeSubscription) : null,
                    UnlockCredits = activeCredits.Select(MapUnlockCredits).ToList(),
                    RecentPayments = subscriptionPayments.Take(5).Select(MapPayment).ToList(),
                    AvailablePlans = availablePlans
                        .Where(p => p.PlanType == BillingPlanType.EmployerAccess ||
                                    p.PlanType == BillingPlanType.Subscription ||
                                    p.PlanType == BillingPlanType.HireCreditsPackage)
                        .Select(MapBillingPlan)
                        .ToList(),
                    HasPremiumSupport = hasPremiumSupport,
                    TotalUnlocksRemaining = totalUnlocksRemaining,
                    TotalViewCreditsRemaining = totalUnlocksRemaining,
                    TotalHireCreditsRemaining = totalHireCreditsRemaining,
                    RemainingHireCredits = totalHireCreditsRemaining,
                    DaysUntilSubscriptionExpiry = Math.Max(0, daysUntilExpiry),
                },
                Validation = CustomValidation.Successful,
            };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while retrieving employer billing dashboard.");
            return new ResponseDto<BillingDashboardResponseDto> { Validation = CustomValidation.InternalServerError };
        }
    }

    public async Task<ResponseDto<WorkerBillingDashboardResponseDto>> GetWorkerBillingDashboardAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser?.Profile == null)
            {
                return new ResponseDto<WorkerBillingDashboardResponseDto> { Validation = CustomValidation.NotFound };
            }

            var workerProfileId = currentUser.Profile.Id;
            var activeAccess = await workerAccessRepository.GetActiveByWorkerIdAsync(workerProfileId, cancellationToken);
            var recentPayments = await paymentRepository.GetAllAsync(p => p.WorkerProfileId == workerProfileId, asNoTracking: true);
            var availablePlans = await billingPlanRepository.GetWorkerPlansAsync(cancellationToken);

            var daysUntilExpiry = activeAccess != null
                ? (int)(activeAccess.AccessExpiryDate - DateTime.UtcNow).TotalDays
                : 0;
            var needsRenewal = activeAccess != null && daysUntilExpiry <= 14;

            return new ResponseDto<WorkerBillingDashboardResponseDto>
            {
                Data = new WorkerBillingDashboardResponseDto
                {
                    ActiveAccess = activeAccess != null ? MapWorkerAccess(activeAccess) : null,
                    RecentPayments = recentPayments.Take(5).Select(MapPayment).ToList(),
                    AvailablePlans = availablePlans.Select(MapBillingPlan).ToList(),
                    DaysUntilExpiry = Math.Max(0, daysUntilExpiry),
                    NeedsRenewal = needsRenewal,
                },
                Validation = CustomValidation.Successful,
            };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while retrieving worker billing dashboard.");
            return new ResponseDto<WorkerBillingDashboardResponseDto> { Validation = CustomValidation.InternalServerError };
        }
    }

    public async Task<ResponseDto<List<BillingPlanResponseDto>>> GetEmployerPlansAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var plans = await billingPlanRepository.GetEmployerPlansAsync(cancellationToken);
            return new ResponseDto<List<BillingPlanResponseDto>>
            {
                Data = plans.Select(MapBillingPlan).ToList(),
                Validation = CustomValidation.Successful,
            };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while retrieving employer plans.");
            return new ResponseDto<List<BillingPlanResponseDto>> { Validation = CustomValidation.InternalServerError };
        }
    }

    public async Task<ResponseDto<List<BillingPlanResponseDto>>> GetWorkerPlansAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var plans = await billingPlanRepository.GetWorkerPlansAsync(cancellationToken);
            return new ResponseDto<List<BillingPlanResponseDto>>
            {
                Data = plans.Select(MapBillingPlan).ToList(),
                Validation = CustomValidation.Successful,
            };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while retrieving worker plans.");
            return new ResponseDto<List<BillingPlanResponseDto>> { Validation = CustomValidation.InternalServerError };
        }
    }

    public async Task<ResponseDto<List<BillingPlanResponseDto>>> GetUnlockPackagesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var plans = await billingPlanRepository.GetUnlockPackagesAsync(cancellationToken);
            return new ResponseDto<List<BillingPlanResponseDto>>
            {
                Data = plans.Select(MapBillingPlan).ToList(),
                Validation = CustomValidation.Successful,
            };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while retrieving unlock packages.");
            return new ResponseDto<List<BillingPlanResponseDto>> { Validation = CustomValidation.InternalServerError };
        }
    }

    public async Task<ResponseDto<List<BillingPlanResponseDto>>> GetPremiumSupportPlansAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var plans = await billingPlanRepository.GetPremiumSupportPlansAsync(cancellationToken);
            return new ResponseDto<List<BillingPlanResponseDto>>
            {
                Data = plans.Select(MapBillingPlan).ToList(),
                Validation = CustomValidation.Successful,
            };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while retrieving premium support plans.");
            return new ResponseDto<List<BillingPlanResponseDto>> { Validation = CustomValidation.InternalServerError };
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

    private static UnlockCreditsResponseDto MapUnlockCredits(ProfileUnlockCreditEntity entity) => new()
    {
        Id = entity.Id,
        EmployerProfileId = entity.EmployerProfileId,
        TotalCredits = entity.TotalCredits,
        RemainingCredits = entity.RemainingCredits,
        ConsumedCredits = entity.ConsumedCredits,
        TotalViewCredits = entity.TotalCredits,
        RemainingViewCredits = entity.RemainingCredits,
        ConsumedViewCredits = entity.ConsumedCredits,
        IssuedAt = entity.IssuedAt,
        ExpiryDate = entity.ExpiryDate,
        IsExpired = entity.IsExpired,
        BillingPlan = MapBillingPlan(entity.BillingPlan),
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

    private static PaymentResponseDto MapPayment(PaymentEntity entity) => new()
    {
        PaymentId = entity.Id,
        PaymentReference = entity.PaymentReference,
        Provider = entity.Provider,
        ProviderReference = entity.ProviderReference,
        PaymentUrl = entity.PaymentUrl,
        Amount = entity.Amount,
        Currency = entity.Currency,
        Status = entity.Status,
        PaymentType = entity.PaymentType,
        PaidAt = entity.PaidAt,
        RetryCount = entity.RetryCount,
        NextRetryAt = entity.NextRetryAt,
    };
}
