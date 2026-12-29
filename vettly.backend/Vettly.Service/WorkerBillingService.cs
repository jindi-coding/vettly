// <copyright file="WorkerBillingService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service;

using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vettly.Dto;
using Vettly.Dto.Requests;
using Vettly.Dto.Requests.Billing;
using Vettly.Dto.Response;
using Vettly.Dto.Response.Billing;
using Vettly.Entities;
using Vettly.Enums;
using Vettly.Interface.Common;
using Vettly.Interface.Repositories;
using Vettly.Interface.Services;
using Vettly.Utilities;

/// <summary>
/// Handles worker-facing billing operations: verification access purchase, access renewal, and access status queries.
/// </summary>
internal class WorkerBillingService(
    ILogger<WorkerBillingService> logger,
    IUnitOfWork unitOfWork,
    IWorkerAccessRepository workerAccessRepository,
    IBillingPlanRepository billingPlanRepository,
    IPaymentRepository paymentRepository,
    IOccupationVerificationCheckConfigRepository checkConfigRepository,
    IEnumerable<IPaymentProvider> paymentProviders) : IWorkerBillingService
{
    /// <inheritdoc/>
    public async Task<ResponseDto<VerificationPricingBreakdownResponseDto?>> GetVerificationPricingAsync(
        int? profileOccupationId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser?.Profile == null)
            {
                return new ResponseDto<VerificationPricingBreakdownResponseDto?> { Validation = CustomValidation.NotFound };
            }

            var workerProfileId = currentUser.Profile.Id;
            var profile = await unitOfWork.ProfileRepository.GetAsync(
                p => p.Id == workerProfileId,
                include: q => q
                    .Include(p => p.Occupations)
                        .ThenInclude(o => o.Occupation)
                    .Include(p => p.Occupations)
                        .ThenInclude(o => o.DemandScores),
                asNoTracking: true,
                asSplitQuery: true);

            if (profile == null)
            {
                return new ResponseDto<VerificationPricingBreakdownResponseDto?> { Validation = CustomValidation.NotFound };
            }

            var targetOccupation = profileOccupationId.HasValue
                ? profile.Occupations.FirstOrDefault(o => o.Id == profileOccupationId.Value)
                : profile.Occupations
                    .OrderByDescending(o => o.DemandScores
                        .Where(s => s.IsCurrent)
                        .Max(s => (decimal?)s.FinalScore) ?? 0)
                    .FirstOrDefault();

            if (targetOccupation == null)
            {
                return new ResponseDto<VerificationPricingBreakdownResponseDto?>
                {
                    Data = null,
                    Validation = CustomValidation.Successful,
                };
            }

            var pricing = await unitOfWork.OccupationPricingRequirementRepository.GetAsync(
                p => p.Occupation.Id == targetOccupation.OccupationId,
                asNoTracking: true);

            if (pricing == null)
            {
                return new ResponseDto<VerificationPricingBreakdownResponseDto?>
                {
                    Data = null,
                    Validation = CustomValidation.Successful,
                };
            }

            var checks = await checkConfigRepository.GetByOccupationPricingIdAsync(pricing.Id, cancellationToken);
            var isDriverOccupation = targetOccupation.Occupation.Name?.IndexOf("driver", StringComparison.OrdinalIgnoreCase) >= 0;
            var applicableChecks = checks
                .Where(c => !isDriverOccupation || c.CheckType != VerificationCheckType.VehicleLookup)
                .ToList();

            var requiredCheckTotal = applicableChecks.Where(c => c.IsRequired).Sum(c => c.Price);

            var workerVerificationPlan = await billingPlanRepository.GetAsync(
                p => p.Code == "WORKER_VERIFICATION",
                asNoTracking: true);
            var baseFee = workerVerificationPlan?.Price ?? pricing.BaseVerificationFee;

            var breakdown = new VerificationPricingBreakdownResponseDto
            {
                OccupationName = targetOccupation.Occupation.Name ?? string.Empty,
                OccupationPricingId = pricing.Id,
                BaseVerificationFee = baseFee,
                TotalAmount = baseFee + requiredCheckTotal,
                Currency = "ZAR",
                Checks = applicableChecks.Select(c => new VerificationCheckLineItemDto
                {
                    CheckType = c.CheckType,
                    Label = c.DisplayLabel,
                    Price = c.Price,
                    IsRequired = c.IsRequired,
                }).ToList(),
            };

            return new ResponseDto<VerificationPricingBreakdownResponseDto?>
            {
                Data = breakdown,
                Validation = CustomValidation.Successful,
            };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while retrieving verification pricing.");
            return new ResponseDto<VerificationPricingBreakdownResponseDto?> { Validation = CustomValidation.InternalServerError };
        }
    }

    /// <summary>
    /// Initiates a worker verification access payment, creating a pending access record linked to the payment.
    /// </summary>
    /// <param name="request">The billing plan ID, provider, and callback details.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The created payment with a provider checkout URL.</returns>
    public async Task<ResponseDto<PaymentResponseDto>> PurchaseVerificationAccessAsync(
        CreateWorkerVerificationPaymentRequestDto request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser?.Profile == null)
            {
                return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.NotFound };
            }

            var workerProfileId = currentUser.Profile.Id;
            var existingActive = await workerAccessRepository.GetActiveByWorkerIdAsync(workerProfileId, cancellationToken);
            if (existingActive != null && existingActive.IsCurrentlyActive)
            {
                return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.Conflict };
            }

            var billingPlan = await billingPlanRepository.GetAsync(
                x => x.Id == request.BillingPlanId && x.IsActive && x.PlanType == BillingPlanType.WorkerVerification);

            if (billingPlan == null)
            {
                return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.NotFound };
            }

            var provider = this.ResolveProvider(request.Provider);
            var paymentReference = $"WRK-{Guid.NewGuid():N}"[..24].ToUpperInvariant();
            var providerResult = await provider.CreatePaymentAsync(
                new ProviderPaymentRequestDto
                {
                    PaymentReference = paymentReference,
                    Amount = billingPlan.Price,
                    Currency = billingPlan.Currency,
                    PaymentType = PaymentType.WorkerActivation,
                    Description = $"Worker verification access: {billingPlan.Name}",
                    CallbackUrl = request.CallbackUrl,
                },
                cancellationToken);

            var workerAccess = new WorkerAccessEntity
            {
                WorkerProfileId = workerProfileId,
                BillingPlanId = billingPlan.Id,
                AccessStartDate = DateTime.UtcNow,
                AccessExpiryDate = DateTime.UtcNow.AddDays(billingPlan.DurationDays ?? 180),
                Status = EntitlementStatus.Pending,
                IsActive = true,
                CreatedUser = workerProfileId.ToString(),
                CreatedDate = DateTime.UtcNow,
            };

            var payment = new PaymentEntity
            {
                PaymentReference = paymentReference,
                IdempotencyKey = request.IdempotencyKey,
                Amount = billingPlan.Price,
                Currency = billingPlan.Currency,
                Status = PaymentStatus.Processing,
                Provider = provider.Name,
                ProviderReference = providerResult.ProviderReference,
                ProviderTransactionId = providerResult.ProviderTransactionId,
                PaymentUrl = providerResult.PaymentUrl,
                ProviderStatus = providerResult.ProviderStatus,
                PaymentType = PaymentType.WorkerActivation,
                WorkerProfileId = workerProfileId,
                LastAttemptAt = DateTime.UtcNow,
                CreatedUser = workerProfileId.ToString(),
                CreatedDate = DateTime.UtcNow,
            };

            await unitOfWork.ExecuteInTransactionAsync(
                async () =>
            {
                await workerAccessRepository.CreateAsync(workerAccess, 0, cancellationToken);
                payment.WorkerAccessId = workerAccess.Id;
                await paymentRepository.CreateAsync(payment, 0, cancellationToken);
            },
                cancellationToken);

            return new ResponseDto<PaymentResponseDto>
            {
                Data = MapPayment(payment),
                Validation = CustomValidation.Successful,
            };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while purchasing verification access.");
            return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.InternalServerError };
        }
    }

    /// <summary>
    /// Creates a renewal payment for an existing worker access record using the original billing plan.
    /// </summary>
    /// <param name="request">The worker access ID to renew, provider, and callback details.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The renewal payment with a provider checkout URL.</returns>
    public async Task<ResponseDto<PaymentResponseDto>> RenewAccessAsync(
        RenewWorkerAccessRequestDto request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser?.Profile == null)
            {
                return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.NotFound };
            }

            var workerProfileId = currentUser.Profile.Id;
            var existingAccess = await workerAccessRepository.GetWithPlanAsync(request.WorkerAccessId, cancellationToken);
            if (existingAccess == null || existingAccess.WorkerProfileId != workerProfileId)
            {
                return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.NotFound };
            }

            var billingPlan = existingAccess.BillingPlan;
            var provider = this.ResolveProvider(request.Provider);
            var paymentReference = $"RRW-{Guid.NewGuid():N}"[..24].ToUpperInvariant();
            var providerResult = await provider.CreatePaymentAsync(
                new ProviderPaymentRequestDto
                {
                    PaymentReference = paymentReference,
                    Amount = billingPlan.Price,
                    Currency = billingPlan.Currency,
                    PaymentType = PaymentType.WorkerActivation,
                    Description = $"Renewal of worker access: {billingPlan.Name}",
                    CallbackUrl = request.CallbackUrl,
                },
                cancellationToken);

            var payment = new PaymentEntity
            {
                PaymentReference = paymentReference,
                IdempotencyKey = request.IdempotencyKey,
                Amount = billingPlan.Price,
                Currency = billingPlan.Currency,
                Status = PaymentStatus.Processing,
                Provider = provider.Name,
                ProviderReference = providerResult.ProviderReference,
                ProviderTransactionId = providerResult.ProviderTransactionId,
                PaymentUrl = providerResult.PaymentUrl,
                ProviderStatus = providerResult.ProviderStatus,
                PaymentType = PaymentType.WorkerActivation,
                WorkerProfileId = workerProfileId,
                LastAttemptAt = DateTime.UtcNow,
                CreatedUser = workerProfileId.ToString(),
                CreatedDate = DateTime.UtcNow,
            };
            payment.WorkerAccessId = existingAccess.Id;

            await unitOfWork.ExecuteInTransactionAsync(
                async () =>
            {
                await paymentRepository.CreateAsync(payment, 0, cancellationToken);
            },
                cancellationToken);

            return new ResponseDto<PaymentResponseDto>
            {
                Data = MapPayment(payment),
                Validation = CustomValidation.Successful,
            };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while renewing worker access.");
            return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.InternalServerError };
        }
    }

    /// <summary>Returns the currently active worker access record for the authenticated worker, or <c>null</c> if none exists.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The active access DTO, or <c>null</c> data when the worker has no active access.</returns>
    public async Task<ResponseDto<WorkerAccessResponseDto?>> GetMyActiveAccessAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser?.Profile == null)
            {
                return new ResponseDto<WorkerAccessResponseDto?> { Validation = CustomValidation.NotFound };
            }

            var workerProfileId = currentUser.Profile.Id;
            var activeAccess = await workerAccessRepository.GetActiveByWorkerIdAsync(workerProfileId, cancellationToken);
            return new ResponseDto<WorkerAccessResponseDto?>
            {
                Data = activeAccess != null ? MapWorkerAccess(activeAccess) : null,
                Validation = CustomValidation.Successful,
            };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while retrieving active worker access.");
            return new ResponseDto<WorkerAccessResponseDto?> { Validation = CustomValidation.InternalServerError };
        }
    }

    /// <summary>Returns all worker access records for the authenticated worker, including plan details.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The list of worker access DTOs.</returns>
    public async Task<ResponseDto<List<WorkerAccessResponseDto>>> GetMyAccessHistoryAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser?.Profile == null)
            {
                return new ResponseDto<List<WorkerAccessResponseDto>> { Validation = CustomValidation.NotFound };
            }

            var workerProfileId = currentUser.Profile.Id;
            var accessList = await workerAccessRepository.GetByWorkerIdAsync(workerProfileId, cancellationToken);
            var result = new List<WorkerAccessResponseDto>();

            foreach (var access in accessList)
            {
                var full = await workerAccessRepository.GetWithPlanAsync(access.Id, cancellationToken);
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
            logger.LogError(exception, "An error occurred while retrieving worker access history.");
            return new ResponseDto<List<WorkerAccessResponseDto>> { Validation = CustomValidation.InternalServerError };
        }
    }

    /// <summary>Returns whether the authenticated worker currently has active marketplace access.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns><c>true</c> if the worker has an active, unexpired access record; otherwise <c>false</c>.</returns>
    public async Task<ResponseDto<bool>> HasActiveAccessAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser?.Profile == null)
            {
                return new ResponseDto<bool> { Validation = CustomValidation.NotFound };
            }

            var workerProfileId = currentUser.Profile.Id;
            var activeAccess = await workerAccessRepository.GetActiveByWorkerIdAsync(workerProfileId, cancellationToken);
            return new ResponseDto<bool>
            {
                Data = activeAccess != null && activeAccess.IsCurrentlyActive,
                Validation = CustomValidation.Successful,
            };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while checking worker active access.");
            return new ResponseDto<bool> { Validation = CustomValidation.InternalServerError };
        }
    }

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

    private IPaymentProvider ResolveProvider(string requestedProvider)
    {
        var providerName = string.IsNullOrWhiteSpace(requestedProvider) ? "Paystack" : requestedProvider;
        return paymentProviders.FirstOrDefault(p => p.Name.Equals(providerName, StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException($"Payment provider '{providerName}' is not registered.");
    }
}
