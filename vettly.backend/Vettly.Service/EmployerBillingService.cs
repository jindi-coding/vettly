// <copyright file="EmployerBillingService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service;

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
/// Handles employer-facing billing operations: subscription creation and renewal, unlock credit purchase, profile unlocking, and eligibility checks.
/// </summary>
internal class EmployerBillingService(
    ILogger<EmployerBillingService> logger,
    IUnitOfWork unitOfWork,
    IEmployerSubscriptionRepository employerSubscriptionRepository,
    IProfileUnlockCreditRepository profileUnlockCreditRepository,
    IProfileUnlockTransactionRepository profileUnlockTransactionRepository,
    IPaymentRepository paymentRepository,
    IBillingPlanRepository billingPlanRepository,
    IEnumerable<IPaymentProvider> paymentProviders) : IEmployerBillingService
{
    /// <summary>
    /// Initiates a new employer subscription payment. Prevents duplicate pending subscriptions via a conflict check.
    /// </summary>
    /// <param name="request">Subscription plan, provider, and callback details.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The created payment with a provider checkout URL.</returns>
    public async Task<ResponseDto<PaymentResponseDto>> CreateSubscriptionAsync(
        CreateEmployerSubscriptionRequestDto request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser?.EmployerProfile == null)
            {
                return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.NotFound };
            }

            var employerProfileId = currentUser.EmployerProfile.Id;
            var billingPlan = await billingPlanRepository.GetAsync(
                x => x.Id == request.BillingPlanId && x.IsActive);

            if (billingPlan == null)
            {
                return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.NotFound };
            }

            if (billingPlan.PlanType != BillingPlanType.Subscription && billingPlan.PlanType != BillingPlanType.EmployerAccess)
            {
                return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.BadRequest };
            }

            var existingPending = await employerSubscriptionRepository.GetAsync(
                x => x.EmployerProfileId == employerProfileId && x.Status == SubscriptionStatus.PendingPayment);

            if (existingPending != null)
            {
                var existingPayment = await paymentRepository.GetAsync(
                    x => x.EmployerSubscriptionId == existingPending.Id &&
                         (x.Status == PaymentStatus.Processing ||
                          x.Status == PaymentStatus.Pending ||
                          x.Status == PaymentStatus.RetryPending),
                    asNoTracking: true);

                if (existingPayment != null)
                {
                    return new ResponseDto<PaymentResponseDto>
                    {
                        Data = MapPayment(existingPayment),
                        Validation = CustomValidation.Successful,
                    };
                }

                existingPending.Status = SubscriptionStatus.Cancelled;
                existingPending.IsActive = false;
                existingPending.UpdatedUser = currentUser.Id;
                existingPending.UpdatedDate = DateTime.UtcNow;
                await unitOfWork.Commit(cancellationToken);
            }

            var provider = this.ResolveProvider(request.Provider);
            var viewCredits = ResolveViewCreditAmount(billingPlan);
            var hireCredits = ResolveHireCreditAmount(billingPlan);
            var paymentReference = $"SUB-{Guid.NewGuid():N}"[..24].ToUpperInvariant();
            var customerName = !string.IsNullOrWhiteSpace(currentUser.EmployerProfile.CompanyName)
                ? currentUser.EmployerProfile.CompanyName
                : $"{currentUser.EmployerProfile.FirstName} {currentUser.EmployerProfile.LastName}".Trim();
            var providerResult = await provider.CreatePaymentAsync(
                new ProviderPaymentRequestDto
                {
                    PaymentReference = paymentReference,
                    Amount = billingPlan.Price,
                    Currency = billingPlan.Currency,
                    PaymentType = PaymentType.Subscription,
                    Description = $"Subscription to {billingPlan.Name}",
                    CustomerEmail = currentUser.Email ?? string.Empty,
                    CustomerName = customerName,
                    CallbackUrl = request.CallbackUrl,
                },
                cancellationToken);

            var subscription = new EmployerSubscriptionEntity
            {
                EmployerProfileId = employerProfileId,
                BillingPlanId = billingPlan.Id,
                StartDate = DateTime.UtcNow,
                ExpiryDate = DateTime.UtcNow.AddDays(billingPlan.DurationDays ?? 30),
                Status = SubscriptionStatus.PendingPayment,
                IncludedUnlockCredits = viewCredits,
                RemainingUnlockCredits = viewCredits,
                IncludedHireCredits = hireCredits,
                RemainingHireCredits = hireCredits,
                IsActive = true,
                CreatedUser = employerProfileId.ToString(),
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
                PaymentType = PaymentType.Subscription,
                EmployerSubscriptionId = null,
                BillingPlanId = billingPlan.Id,
                LastAttemptAt = DateTime.UtcNow,
                CreatedUser = currentUser.Id,
                CreatedDate = DateTime.UtcNow,
            };

            await unitOfWork.ExecuteInTransactionAsync(
                async () =>
            {
                await employerSubscriptionRepository.CreateAsync(subscription, 0, cancellationToken);
                await unitOfWork.Commit(cancellationToken);

                payment.EmployerSubscriptionId = subscription.Id;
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
            logger.LogError(exception, "An error occurred while creating employer subscription.");
            return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.InternalServerError };
        }
    }

    /// <summary>
    /// Creates a renewal payment for an existing active or expired employer subscription.
    /// </summary>
    /// <param name="request">The subscription ID to renew, provider, and callback details.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The renewal payment with a provider checkout URL.</returns>
    public async Task<ResponseDto<PaymentResponseDto>> RenewSubscriptionAsync(
        RenewEmployerSubscriptionRequestDto request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser?.EmployerProfile == null)
            {
                return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.NotFound };
            }

            var employerProfileId = currentUser.EmployerProfile.Id;
            var subscription = await employerSubscriptionRepository.GetWithPlanAsync(request.SubscriptionId, cancellationToken);
            if (subscription == null || subscription.EmployerProfileId != employerProfileId)
            {
                return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.NotFound };
            }

            if (subscription.Status != SubscriptionStatus.Active && subscription.Status != SubscriptionStatus.Expired)
            {
                return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.BadRequest };
            }

            var billingPlan = subscription.BillingPlan;
            var provider = this.ResolveProvider(request.Provider);
            var paymentReference = $"REN-{Guid.NewGuid():N}"[..24].ToUpperInvariant();
            var renewCustomerName = !string.IsNullOrWhiteSpace(currentUser.EmployerProfile.CompanyName)
                ? currentUser.EmployerProfile.CompanyName
                : $"{currentUser.EmployerProfile.FirstName} {currentUser.EmployerProfile.LastName}".Trim();
            var providerResult = await provider.CreatePaymentAsync(
                new ProviderPaymentRequestDto
                {
                    PaymentReference = paymentReference,
                    Amount = billingPlan.Price,
                    Currency = billingPlan.Currency,
                    PaymentType = PaymentType.Subscription,
                    Description = $"Renewal of {billingPlan.Name}",
                    CustomerEmail = currentUser.Email ?? string.Empty,
                    CustomerName = renewCustomerName,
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
                PaymentType = PaymentType.Subscription,
                EmployerSubscriptionId = subscription.Id,
                BillingPlanId = billingPlan.Id,
                LastAttemptAt = DateTime.UtcNow,
                CreatedUser = currentUser.Id,
                CreatedDate = DateTime.UtcNow,
            };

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
            logger.LogError(exception, "An error occurred while renewing subscription {SubscriptionId}.", request.SubscriptionId);
            return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.InternalServerError };
        }
    }

    /// <summary>
    /// Initiates a payment to purchase an unlock credit package for the authenticated employer.
    /// </summary>
    /// <param name="request">The unlock package plan ID, provider, and callback details.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The created payment with a provider checkout URL.</returns>
    public async Task<ResponseDto<PaymentResponseDto>> PurchaseUnlockCreditsAsync(
        PurchaseUnlockCreditsRequestDto request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser?.EmployerProfile == null)
            {
                return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.NotFound };
            }

            var employerProfileId = currentUser.EmployerProfile.Id;
            var billingPlan = await billingPlanRepository.GetAsync(
                x => x.Id == request.BillingPlanId && x.IsActive && x.PlanType == BillingPlanType.UnlockPackage);

            if (billingPlan == null)
            {
                return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.NotFound };
            }

            var provider = this.ResolveProvider(request.Provider);
            var paymentReference = $"UCR-{Guid.NewGuid():N}"[..24].ToUpperInvariant();
            var creditsCustomerName = !string.IsNullOrWhiteSpace(currentUser.EmployerProfile.CompanyName)
                ? currentUser.EmployerProfile.CompanyName
                : $"{currentUser.EmployerProfile.FirstName} {currentUser.EmployerProfile.LastName}".Trim();
            var providerResult = await provider.CreatePaymentAsync(
                new ProviderPaymentRequestDto
                {
                    PaymentReference = paymentReference,
                    Amount = billingPlan.Price,
                    Currency = billingPlan.Currency,
                    PaymentType = PaymentType.UnlockCredits,
                    Description = $"Unlock credits: {billingPlan.Name}",
                    CustomerEmail = currentUser.Email ?? string.Empty,
                    CustomerName = creditsCustomerName,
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
                PaymentType = PaymentType.UnlockCredits,
                BillingPlanId = billingPlan.Id,
                LastAttemptAt = DateTime.UtcNow,
                CreatedUser = currentUser.Id,
                CreatedDate = DateTime.UtcNow,
            };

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
            logger.LogError(exception, "An error occurred while purchasing unlock credits.");
            return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.InternalServerError };
        }
    }

    /// <summary>
    /// Initiates a payment to purchase a hire credit package for the authenticated employer.
    /// </summary>
    /// <param name="request">The hire credit package plan ID, provider, and callback details.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The created payment with a provider checkout URL.</returns>
    public async Task<ResponseDto<PaymentResponseDto>> PurchaseHireCreditsAsync(
        PurchaseHireCreditsRequestDto request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser?.EmployerProfile == null)
            {
                return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.NotFound };
            }

            var employerProfileId = currentUser.EmployerProfile.Id;
            var billingPlan = await billingPlanRepository.GetAsync(
                x => x.Id == request.PlanId && x.IsActive && x.PlanType == BillingPlanType.HireCreditsPackage);

            if (billingPlan == null)
            {
                return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.NotFound };
            }

            var provider = this.ResolveProvider(request.Provider);
            var paymentReference = $"HCR-{Guid.NewGuid():N}"[..24].ToUpperInvariant();
            var customerName = !string.IsNullOrWhiteSpace(currentUser.EmployerProfile.CompanyName)
                ? currentUser.EmployerProfile.CompanyName
                : $"{currentUser.EmployerProfile.FirstName} {currentUser.EmployerProfile.LastName}".Trim();
            var providerResult = await provider.CreatePaymentAsync(
                new ProviderPaymentRequestDto
                {
                    PaymentReference = paymentReference,
                    Amount = billingPlan.Price,
                    Currency = billingPlan.Currency,
                    PaymentType = PaymentType.HireCreditsPurchase,
                    Description = $"Hire credits: {billingPlan.Name}",
                    CustomerEmail = currentUser.Email ?? string.Empty,
                    CustomerName = customerName,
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
                PaymentType = PaymentType.HireCreditsPurchase,
                BillingPlanId = billingPlan.Id,
                LastAttemptAt = DateTime.UtcNow,
                CreatedUser = currentUser.Id,
                CreatedDate = DateTime.UtcNow,
            };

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
            logger.LogError(exception, "An error occurred while purchasing hire credits.");
            return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.InternalServerError };
        }
    }

    /// <summary>
    /// Unlocks a worker profile by consuming one credit from the employer's active unlock credit pool and creating a 30-day profile unlock record.
    /// </summary>
    /// <param name="request">The worker profile and profile occupation to unlock.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The unlock result including remaining credits, or a conflict if already unlocked.</returns>
    public async Task<ResponseDto<UnlockProfileResponseDto>> UnlockWorkerProfileAsync(
        UnlockWorkerProfileRequestDto request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser?.EmployerProfile == null)
            {
                return new ResponseDto<UnlockProfileResponseDto> { Validation = CustomValidation.NotFound };
            }

            var employerProfileId = currentUser.EmployerProfile.Id;
            var alreadyUnlocked = await profileUnlockTransactionRepository.HasUnlockedWorkerAsync(employerProfileId, request.WorkerProfileId, cancellationToken);
            var activeUnlock = await unitOfWork.ProfileUnlockRepository.GetAsync(
                x => x.CreatedUser == currentUser.Id &&
                     x.ProfileId == request.WorkerProfileId &&
                     x.IsActive &&
                     x.ExpiresAt > DateTime.UtcNow,
                asNoTracking: true);
            if (alreadyUnlocked || activeUnlock != null)
            {
                return new ResponseDto<UnlockProfileResponseDto> { Validation = CustomValidation.Conflict };
            }

            var validPool = await unitOfWork.ProfileUnlockCreditRepository.GetAsync(
                c => c.EmployerProfileId == employerProfileId &&
                     c.IsActive &&
                     c.RemainingCredits > 0 &&
                     (!c.ExpiryDate.HasValue || c.ExpiryDate > DateTime.UtcNow),
                query => query
                    .Include(c => c.BillingPlan)
                    .Include(c => c.EmployerSubscription));
            if (validPool == null)
            {
                return new ResponseDto<UnlockProfileResponseDto> { Validation = CustomValidation.BadRequest };
            }

            var workerProfile = await unitOfWork.ProfileRepository.GetAsync(
                x => x.Id == request.WorkerProfileId && x.IsVisible && x.WorkerStatus == WorkerStatus.Verified,
                query => query.Include(p => p.User),
                asNoTracking: true);

            if (workerProfile == null)
            {
                return new ResponseDto<UnlockProfileResponseDto> { Validation = CustomValidation.NotFound };
            }

            var pricing = await this.ResolveUnlockPricingAsync(request.WorkerProfileId, request.ProfileOccupationId);
            if (pricing == null)
            {
                return new ResponseDto<UnlockProfileResponseDto> { Validation = CustomValidation.NotFound };
            }

            var transaction = new ProfileUnlockTransactionEntity
            {
                ProfileUnlockCreditId = validPool.Id,
                EmployerProfileId = employerProfileId,
                WorkerProfileId = request.WorkerProfileId,
                CreditsConsumed = 1,
                ConsumedAt = DateTime.UtcNow,
                IsActive = true,
                CreatedUser = currentUser.Id,
                CreatedDate = DateTime.UtcNow,
            };

            var profileUnlock = new ProfileUnlockEntity
            {
                ProfileId = request.WorkerProfileId,
                OccupationPricingId = pricing.Id,
                AmountPaid = 0,
                UnlockedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(30),
                IsActive = true,
                CreatedUser = currentUser.Id,
                CreatedDate = DateTime.UtcNow,
            };

            var workerName = $"{workerProfile.FirstName} {workerProfile.LastName}".Trim();

            await unitOfWork.ExecuteInTransactionAsync(
                async () =>
            {
                await profileUnlockTransactionRepository.CreateAsync(transaction, 0, cancellationToken);
                validPool.ConsumedCredits++;
                validPool.RemainingCredits--;
                validPool.UpdatedUser = currentUser.Id;
                validPool.UpdatedDate = DateTime.UtcNow;

                if (validPool.EmployerSubscription != null && validPool.EmployerSubscription.RemainingUnlockCredits > 0)
                {
                    validPool.EmployerSubscription.RemainingUnlockCredits--;
                    validPool.EmployerSubscription.UpdatedUser = currentUser.Id;
                    validPool.EmployerSubscription.UpdatedDate = DateTime.UtcNow;
                }

                await unitOfWork.ProfileUnlockRepository.CreateAsync(profileUnlock, 0, cancellationToken);
            },
                cancellationToken);

            return new ResponseDto<UnlockProfileResponseDto>
            {
                Data = new UnlockProfileResponseDto
                {
                    ProfileUnlockId = profileUnlock.Id,
                    WorkerProfileId = request.WorkerProfileId,
                    WorkerName = workerName,
                    CreditsConsumed = 1,
                    RemainingCredits = validPool.RemainingCredits,
                    UnlockedAt = profileUnlock.UnlockedAt,
                    ExpiresAt = profileUnlock.ExpiresAt,
                },
                Validation = CustomValidation.Successful,
            };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while unlocking worker profile {WorkerProfileId}.", request.WorkerProfileId);
            return new ResponseDto<UnlockProfileResponseDto> { Validation = CustomValidation.InternalServerError };
        }
    }

    /// <summary>Returns all subscriptions for the authenticated employer, including plan details.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The list of employer subscription DTOs.</returns>
    public async Task<ResponseDto<List<EmployerSubscriptionResponseDto>>> GetMySubscriptionsAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser?.EmployerProfile == null)
            {
                return new ResponseDto<List<EmployerSubscriptionResponseDto>> { Validation = CustomValidation.NotFound };
            }

            var employerProfileId = currentUser.EmployerProfile.Id;
            var subscriptions = await employerSubscriptionRepository.GetByEmployerIdAsync(employerProfileId, cancellationToken);
            var result = new List<EmployerSubscriptionResponseDto>();

            foreach (var subscription in subscriptions)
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
            logger.LogError(exception, "An error occurred while retrieving employer subscriptions.");
            return new ResponseDto<List<EmployerSubscriptionResponseDto>> { Validation = CustomValidation.InternalServerError };
        }
    }

    /// <summary>Returns all unlock credit pools for the authenticated employer.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The list of unlock credit DTOs.</returns>
    public async Task<ResponseDto<List<UnlockCreditsResponseDto>>> GetMyUnlockCreditsAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser?.EmployerProfile == null)
            {
                return new ResponseDto<List<UnlockCreditsResponseDto>> { Validation = CustomValidation.NotFound };
            }

            var employerProfileId = currentUser.EmployerProfile.Id;
            var credits = await profileUnlockCreditRepository.GetByEmployerIdAsync(employerProfileId, cancellationToken);
            return new ResponseDto<List<UnlockCreditsResponseDto>>
            {
                Data = credits.Select(MapUnlockCredits).ToList(),
                Validation = CustomValidation.Successful,
            };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while retrieving unlock credits.");
            return new ResponseDto<List<UnlockCreditsResponseDto>> { Validation = CustomValidation.InternalServerError };
        }
    }

    /// <summary>
    /// Returns the most recent worker profile unlock transactions for the authenticated employer.
    /// </summary>
    /// <param name="count">The maximum number of transactions to return.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The list of recent unlock transaction DTOs including worker names.</returns>
    public async Task<ResponseDto<List<ProfileUnlockTransactionResponseDto>>> GetUnlockHistoryAsync(
        int count,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser?.EmployerProfile == null)
            {
                return new ResponseDto<List<ProfileUnlockTransactionResponseDto>> { Validation = CustomValidation.NotFound };
            }

            var employerProfileId = currentUser.EmployerProfile.Id;
            var transactions = await profileUnlockTransactionRepository.GetRecentByEmployerAsync(employerProfileId, count, cancellationToken);
            var result = new List<ProfileUnlockTransactionResponseDto>();

            foreach (var transaction in transactions)
            {
                var workerProfile = await unitOfWork.ProfileRepository.GetAsync(
                    x => x.Id == transaction.WorkerProfileId,
                    asNoTracking: true);

                result.Add(new ProfileUnlockTransactionResponseDto
                {
                    Id = transaction.Id,
                    WorkerProfileId = transaction.WorkerProfileId,
                    WorkerName = workerProfile != null ? $"{workerProfile.FirstName} {workerProfile.LastName}".Trim() : "Unknown",
                    CreditsConsumed = transaction.CreditsConsumed,
                    ConsumedAt = transaction.ConsumedAt,
                    Notes = transaction.Notes,
                });
            }

            return new ResponseDto<List<ProfileUnlockTransactionResponseDto>>
            {
                Data = result,
                Validation = CustomValidation.Successful,
            };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while retrieving unlock history.");
            return new ResponseDto<List<ProfileUnlockTransactionResponseDto>> { Validation = CustomValidation.InternalServerError };
        }
    }

    /// <summary>
    /// Returns whether the authenticated employer can unlock the specified worker profile (either already unlocked or has available credits).
    /// </summary>
    /// <param name="workerProfileId">The ID of the worker profile to check.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns><c>true</c> if the profile is already unlocked or credits are available; otherwise <c>false</c>.</returns>
    public async Task<ResponseDto<bool>> CanUnlockWorkerAsync(
        int workerProfileId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser?.EmployerProfile == null)
            {
                return new ResponseDto<bool> { Validation = CustomValidation.NotFound };
            }

            var employerProfileId = currentUser.EmployerProfile.Id;
            var hasUnlocked = await profileUnlockTransactionRepository.HasUnlockedWorkerAsync(employerProfileId, workerProfileId, cancellationToken);
            if (hasUnlocked)
            {
                return new ResponseDto<bool> { Data = true, Validation = CustomValidation.Successful };
            }

            var activeCredits = await profileUnlockCreditRepository.GetByEmployerIdAsync(employerProfileId, cancellationToken);
            var hasCredits = activeCredits.Any(c => !c.IsExpired && c.RemainingCredits > 0);

            return new ResponseDto<bool>
            {
                Data = hasCredits,
                Validation = CustomValidation.Successful,
            };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while checking unlock eligibility for worker {WorkerProfileId}.", workerProfileId);
            return new ResponseDto<bool> { Validation = CustomValidation.InternalServerError };
        }
    }

    /// <summary>
    /// Returns a detailed eligibility breakdown for unlocking a worker profile, including credit availability and whether payment is required.
    /// </summary>
    /// <param name="workerProfileId">The ID of the worker profile to check.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Detailed eligibility information including remaining credits and whether payment is required.</returns>
    public async Task<ResponseDto<CanUnlockWorkerResponseDto>> CanUnlockWorkerDetailsAsync(
        int workerProfileId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser?.EmployerProfile == null)
            {
                return new ResponseDto<CanUnlockWorkerResponseDto> { Validation = CustomValidation.NotFound };
            }

            var employerProfileId = currentUser.EmployerProfile.Id;
            var worker = await unitOfWork.ProfileRepository.GetAsync(
                x => x.Id == workerProfileId && x.IsVisible && x.WorkerStatus == WorkerStatus.Verified,
                asNoTracking: true);
            var workerUnlockable = worker != null;

            var primaryProfileOccupation = workerUnlockable
                ? await unitOfWork.ProfileOccupationRepository.GetAsync(
                    item => item.ProfileId == workerProfileId,
                    asNoTracking: true)
                : null;

            var hasTransactionUnlock = await profileUnlockTransactionRepository.HasUnlockedWorkerAsync(employerProfileId, workerProfileId, cancellationToken);
            var hasActiveUnlock = await unitOfWork.ProfileUnlockRepository.GetAsync(
                x => x.CreatedUser == currentUser.Id &&
                     x.ProfileId == workerProfileId &&
                     x.IsActive &&
                     x.ExpiresAt > DateTime.UtcNow,
                asNoTracking: true) != null;
            var isAlreadyUnlocked = hasTransactionUnlock || hasActiveUnlock;

            var activeCredits = await profileUnlockCreditRepository.GetByEmployerIdAsync(employerProfileId, cancellationToken);
            var remainingViewCredits = activeCredits
                .Where(c => !c.IsExpired && c.RemainingCredits > 0)
                .Sum(c => c.RemainingCredits);
            var hasViewCredits = remainingViewCredits > 0;
            var requiresPayment = workerUnlockable && !isAlreadyUnlocked && !hasViewCredits;

            return new ResponseDto<CanUnlockWorkerResponseDto>
            {
                Data = new CanUnlockWorkerResponseDto
                {
                    WorkerUnlockable = workerUnlockable,
                    IsAlreadyUnlocked = isAlreadyUnlocked,
                    HasViewCredits = hasViewCredits,
                    RemainingViewCredits = remainingViewCredits,
                    RequiresPayment = requiresPayment,
                    CanUnlock = workerUnlockable && (isAlreadyUnlocked || hasViewCredits || requiresPayment),
                    ProfileOccupationId = primaryProfileOccupation?.Id,
                },
                Validation = CustomValidation.Successful,
            };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while checking detailed unlock eligibility for worker {WorkerProfileId}.", workerProfileId);
            return new ResponseDto<CanUnlockWorkerResponseDto> { Validation = CustomValidation.InternalServerError };
        }
    }

    /// <summary>
    /// Returns the most recent pending subscription payment for the authenticated employer, if one exists.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The pending payment DTO, or <c>null</c> data if no pending payment exists.</returns>
    public async Task<ResponseDto<PaymentResponseDto>> GetPendingSubscriptionPaymentAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser?.EmployerProfile == null)
            {
                return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.NotFound };
            }

            var employerProfileId = currentUser.EmployerProfile.Id;

            var pendingSubscription = await employerSubscriptionRepository.GetAsync(
                x => x.EmployerProfileId == employerProfileId && x.Status == SubscriptionStatus.PendingPayment,
                asNoTracking: true);

            if (pendingSubscription == null)
            {
                return new ResponseDto<PaymentResponseDto> { Data = null, Validation = CustomValidation.Successful };
            }

            var payment = await paymentRepository.GetAsync(
                x => x.EmployerSubscriptionId == pendingSubscription.Id &&
                     (x.Status == PaymentStatus.Processing || x.Status == PaymentStatus.Pending),
                asNoTracking: true);

            return new ResponseDto<PaymentResponseDto>
            {
                Data = payment != null ? MapPayment(payment) : null,
                Validation = CustomValidation.Successful,
            };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while retrieving pending subscription payment.");
            return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.InternalServerError };
        }
    }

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

    private static int ResolveViewCreditAmount(BillingPlanEntity plan)
    {
        return plan.ViewCreditAmount ?? plan.CreditAmount ?? 0;
    }

    private static int ResolveHireCreditAmount(BillingPlanEntity plan)
    {
        return plan.HireCreditAmount ?? 0;
    }

    private IPaymentProvider ResolveProvider(string requestedProvider)
    {
        var providerName = string.IsNullOrWhiteSpace(requestedProvider) ? "Paystack" : requestedProvider;
        return paymentProviders.FirstOrDefault(p => p.Name.Equals(providerName, StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException($"Payment provider '{providerName}' is not registered.");
    }

    private async Task<OccupationPricingEntity?> ResolveUnlockPricingAsync(int workerProfileId, int profileOccupationId)
    {
        if (profileOccupationId <= 0)
        {
            return null;
        }

        var profileOccupation = await unitOfWork.ProfileOccupationRepository.GetAsync(
            item => item.Id == profileOccupationId && item.ProfileId == workerProfileId,
            include: query => query.Include(item => item.Occupation),
            asNoTracking: true);

        if (profileOccupation == null)
        {
            return null;
        }

        return await unitOfWork.OccupationPricingRequirementRepository.GetAsync(
            pricing => pricing.Occupation.Id == profileOccupation.OccupationId,
            include: query => query.Include(pricing => pricing.Occupation),
            asNoTracking: true);
    }
}
