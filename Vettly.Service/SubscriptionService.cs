// <copyright file="SubscriptionService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using Vettly.Dto;
    using Vettly.Dto.Configuration;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Manages employer subscription plans, subscription payment creation, and plan changes (legacy subscription flow).
    /// </summary>
    internal class SubscriptionService(
        ILogger<SubscriptionService> logger,
        IUnitOfWork unitOfWork,
        IEnumerable<IPaymentProvider> paymentProviders,
        IOptions<AppSettings> options) : ISubscriptionService
    {
        /// <summary>
        /// Returns all active subscription plans along with the authenticated employer's currently active subscription.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Plans ordered by display order and amount, plus the current active subscription if one exists.</returns>
        public async Task<ResponseDto<SubscriptionPlansResponseDto>> GetPlans(CancellationToken cancellationToken = default)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null || currentUser.UserType != UserType.Employer)
            {
                return new ResponseDto<SubscriptionPlansResponseDto> { Validation = CustomValidation.Forbidden };
            }

            var employerProfile = await unitOfWork.EmployerProfileRepository.GetAsync(
                profile => profile.UserId == currentUser.Id,
                include: query => query.Include(profile => profile.Subscriptions).ThenInclude(subscription => subscription.SubscriptionPlan),
                asNoTracking: true);

            if (employerProfile == null)
            {
                return new ResponseDto<SubscriptionPlansResponseDto> { Validation = CustomValidation.NotFound };
            }

            var activeSubscription = employerProfile.Subscriptions
                .Where(subscription => subscription.IsCurrentlyActive)
                .OrderByDescending(subscription => subscription.EndDate)
                .FirstOrDefault();

            var plans = await unitOfWork.SubscriptionPlanRepository.GetAllAsync(plan => plan.IsActive, asNoTracking: true);
            var response = new SubscriptionPlansResponseDto
            {
                Plans = plans
                    .OrderBy(plan => plan.DisplayOrder)
                    .ThenBy(plan => plan.Amount)
                    .Select(plan => MapPlan(plan, activeSubscription))
                    .ToList(),
                ActiveSubscription = activeSubscription == null ? null : MapActiveSubscription(activeSubscription),
            };

            return new ResponseDto<SubscriptionPlansResponseDto>
            {
                Data = response,
                Validation = CustomValidation.Successful,
            };
        }

        /// <summary>
        /// Creates a pending subscription entity and initiates a payment with the selected provider. Supports idempotency via <see cref="CreateSubscriptionPaymentRequestDto.IdempotencyKey"/>.
        /// </summary>
        /// <param name="request">The subscription plan, provider, and optional auto-renew settings.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The created payment with a provider checkout URL.</returns>
        public async Task<ResponseDto<PaymentResponseDto>> CreateSubscriptionPayment(CreateSubscriptionPaymentRequestDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null || currentUser.UserType != UserType.Employer)
                {
                    return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.Forbidden };
                }

                var employerProfile = await unitOfWork.EmployerProfileRepository.GetAsync(
                    profile => profile.UserId == currentUser.Id,
                    include: query => query.Include(profile => profile.Subscriptions),
                    asNoTracking: true);

                if (employerProfile == null)
                {
                    return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.NotFound };
                }

                var existing = await unitOfWork.PaymentRepository.GetAsync(
                    payment => payment.CreatedUser == currentUser.Id && payment.IdempotencyKey == request.IdempotencyKey,
                    asNoTracking: true);

                if (existing != null)
                {
                    return new ResponseDto<PaymentResponseDto> { Data = MapPayment(existing), Validation = CustomValidation.Successful };
                }

                var checkoutPlan = await this.ResolveCheckoutPlan(request);
                if (checkoutPlan == null)
                {
                    return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.NotFound };
                }

                if (HasCurrentSubscription(employerProfile, checkoutPlan))
                {
                    return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.Conflict };
                }

                var pendingPayment = await this.GetPendingPayment(currentUser.Id, checkoutPlan);
                if (pendingPayment != null)
                {
                    return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.Conflict };
                }

                SubscriptionEntity? subscription = null;
                await unitOfWork.ExecuteInTransactionAsync(
                    async () =>
                {
                    var now = DateTime.UtcNow;
                    subscription = new SubscriptionEntity
                    {
                        UserId = currentUser.Id,
                        User = currentUser,
                        SubscriptionPlanId = checkoutPlan.SubscriptionPlanId,
                        OccupationPricingId = checkoutPlan.OccupationPricingId,
                        Tier = checkoutPlan.Tier,
                        Status = SubscriptionStatus.PendingPayment,
                        StartDate = now,
                        EndDate = now.AddMonths(1),
                        AutoRenew = request.AutoRenew,
                        AmountPaid = checkoutPlan.Amount,
                        CreatedUser = currentUser.Id,
                        CreatedDate = now,
                    };

                    await unitOfWork.SubscriptionRepository.CreateAsync(subscription, 0, cancellationToken);
                },
                    cancellationToken);

                return await this.CreateSubscriptionPaymentRecord(currentUser.Id, request, checkoutPlan, subscription!.Id, cancellationToken);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while creating subscription payment.");
                return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <summary>Returns all subscriptions belonging to the authenticated employer, ordered by creation date descending.</summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The list of subscription DTOs with plan details.</returns>
        public async Task<ResponseDto<List<SubscriptionResponseDto>>> GetMySubscriptions(CancellationToken cancellationToken = default)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null || currentUser.UserType != UserType.Employer)
            {
                return new ResponseDto<List<SubscriptionResponseDto>> { Validation = CustomValidation.Forbidden };
            }

            var subscriptions = await unitOfWork.SubscriptionRepository.GetAllAsync(
                subscription => subscription.UserId == currentUser.Id,
                include: query => query.Include(subscription => subscription.SubscriptionPlan),
                asNoTracking: true);

            return new ResponseDto<List<SubscriptionResponseDto>>
            {
                Data = subscriptions.OrderByDescending(subscription => subscription.CreatedDate).Select(MapSubscription).ToList(),
                Validation = CustomValidation.Successful,
            };
        }

        /// <summary>
        /// Initiates a plan change by creating a new pending subscription and payment for the target plan. Requires an active current subscription.
        /// </summary>
        /// <param name="request">The target subscription plan ID, provider, and optional auto-renew settings.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The created payment with a provider checkout URL.</returns>
        public async Task<ResponseDto<PaymentResponseDto>> ChangePlanAsync(ChangeSubscriptionPlanRequestDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null || currentUser.UserType != UserType.Employer)
                {
                    return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.Forbidden };
                }

                var employerProfile = await unitOfWork.EmployerProfileRepository.GetAsync(
                    profile => profile.UserId == currentUser.Id,
                    include: query => query.Include(profile => profile.Subscriptions),
                    asNoTracking: true);

                if (employerProfile == null)
                {
                    return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.NotFound };
                }

                var activeSubscription = employerProfile.Subscriptions
                    .Where(subscription => subscription.IsCurrentlyActive)
                    .OrderByDescending(subscription => subscription.EndDate)
                    .FirstOrDefault();

                if (activeSubscription == null)
                {
                    // No active subscription to change.
                    return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.NotFound };
                }

                var targetPlan = await unitOfWork.SubscriptionPlanRepository.GetAsync(
                    item => item.Id == request.SubscriptionPlanId && item.IsActive,
                    asNoTracking: true);

                if (targetPlan == null)
                {
                    return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.BadRequest };
                }

                if (activeSubscription.SubscriptionPlanId == targetPlan.Id)
                {
                    // Already on this plan.
                    return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.Conflict };
                }

                var checkoutPlan = new CheckoutPlan(targetPlan.Id, null, targetPlan.Tier, targetPlan.Amount, targetPlan.Currency, targetPlan.Name);

                var existingIdempotent = await unitOfWork.PaymentRepository.GetAsync(
                    payment => payment.CreatedUser == currentUser.Id && payment.IdempotencyKey == request.IdempotencyKey,
                    asNoTracking: true);
                if (existingIdempotent != null)
                {
                    return new ResponseDto<PaymentResponseDto> { Data = MapPayment(existingIdempotent), Validation = CustomValidation.Successful };
                }

                var pendingPayment = await this.GetPendingPayment(currentUser.Id, checkoutPlan);
                if (pendingPayment != null)
                {
                    return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.Conflict };
                }

                SubscriptionEntity? newSubscription = null;
                await unitOfWork.ExecuteInTransactionAsync(
                    async () =>
                {
                    var now = DateTime.UtcNow;
                    newSubscription = new SubscriptionEntity
                    {
                        UserId = currentUser.Id,
                        User = currentUser,
                        SubscriptionPlanId = checkoutPlan.SubscriptionPlanId,
                        OccupationPricingId = checkoutPlan.OccupationPricingId,
                        Tier = checkoutPlan.Tier,
                        Status = SubscriptionStatus.PendingPayment,
                        StartDate = now,
                        EndDate = now.AddMonths(1),
                        AutoRenew = request.AutoRenew,
                        AmountPaid = checkoutPlan.Amount,
                        CreatedUser = currentUser.Id,
                        CreatedDate = now,
                    };
                    await unitOfWork.SubscriptionRepository.CreateAsync(newSubscription, 0, cancellationToken);
                },
                    cancellationToken);

                var paymentRequest = new CreateSubscriptionPaymentRequestDto
                {
                    SubscriptionPlanId = targetPlan.Id,
                    Provider = request.Provider,
                    IdempotencyKey = request.IdempotencyKey,
                    AutoRenew = request.AutoRenew,
                };

                return await this.CreateSubscriptionPaymentRecord(currentUser.Id, paymentRequest, checkoutPlan, newSubscription!.Id, cancellationToken);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while changing subscription plan.");
                return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        private static bool HasCurrentSubscription(Entities.Account.EmployerProfileEntity employerProfile, CheckoutPlan plan)
        {
            return employerProfile.Subscriptions.Any(subscription =>
                subscription.IsCurrentlyActive &&
                ((plan.SubscriptionPlanId.HasValue && subscription.SubscriptionPlanId == plan.SubscriptionPlanId) ||
                 (plan.OccupationPricingId.HasValue && subscription.OccupationPricingId == plan.OccupationPricingId)));
        }

        private static SubscriptionPlanDto MapPlan(SubscriptionPlanEntity plan, SubscriptionEntity? activeSubscription)
        {
            return new SubscriptionPlanDto
            {
                Id = plan.Id,
                Code = plan.Code,
                Name = plan.Name,
                Description = plan.Description,
                Amount = plan.Amount,
                Currency = plan.Currency,
                BillingInterval = plan.BillingInterval,
                Features = plan.Features.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries),
                IsCurrentPlan = activeSubscription?.SubscriptionPlanId == plan.Id,
            };
        }

        private static EmployerSubscriptionStatusDto MapActiveSubscription(SubscriptionEntity subscription)
        {
            return new EmployerSubscriptionStatusDto
            {
                PlanId = subscription.SubscriptionPlanId ?? subscription.OccupationPricingId ?? 0,
                PlanName = subscription.SubscriptionPlan?.Name ?? subscription.Tier.ToString(),
                Status = subscription.Status.ToString(),
                RenewsAt = subscription.AutoRenew ? subscription.EndDate : null,
                ExpiresAt = subscription.AutoRenew ? null : subscription.EndDate,
            };
        }

        private static SubscriptionResponseDto MapSubscription(SubscriptionEntity subscription)
        {
            return new SubscriptionResponseDto
            {
                SubscriptionId = subscription.Id,
                SubscriptionPlanId = subscription.SubscriptionPlanId,
                PlanName = subscription.SubscriptionPlan?.Name ?? subscription.Tier.ToString(),
                OccupationPricingId = subscription.OccupationPricingId,
                Tier = subscription.Tier,
                Status = subscription.Status,
                StartDate = subscription.StartDate,
                EndDate = subscription.EndDate,
                AutoRenew = subscription.AutoRenew,
                AmountPaid = subscription.AmountPaid,
                IsCurrentlyActive = subscription.IsCurrentlyActive,
            };
        }

        private static PaymentResponseDto MapPayment(PaymentEntity payment)
        {
            return new PaymentResponseDto
            {
                PaymentId = payment.Id,
                PaymentReference = payment.PaymentReference,
                Provider = payment.Provider,
                ProviderReference = payment.ProviderReference,
                PaymentUrl = payment.PaymentUrl,
                Amount = payment.Amount,
                Currency = payment.Currency,
                Status = payment.Status,
                PaymentType = payment.PaymentType,
                PaidAt = payment.PaidAt,
                RetryCount = payment.RetryCount,
                NextRetryAt = payment.NextRetryAt,
            };
        }

        private async Task<CheckoutPlan?> ResolveCheckoutPlan(CreateSubscriptionPaymentRequestDto request)
        {
            if (request.SubscriptionPlanId > 0)
            {
                var plan = await unitOfWork.SubscriptionPlanRepository.GetAsync(
                    item => item.Id == request.SubscriptionPlanId && item.IsActive,
                    asNoTracking: true);

                return plan == null
                    ? null
                    : new CheckoutPlan(plan.Id, null, plan.Tier, plan.Amount, plan.Currency, plan.Name);
            }

            var pricing = await unitOfWork.OccupationPricingRequirementRepository.GetAsync(
                item => item.Id == request.OccupationPricingId,
                include: query => query.Include(pricing => pricing.Occupation),
                asNoTracking: true);

            return pricing == null || request.Tier == null
                ? null
                : new CheckoutPlan(null, pricing.Id, request.Tier.Value, pricing.MonthlySubscriptionFee, "ZAR", pricing.Occupation.Name);
        }

        private async Task<PaymentEntity?> GetPendingPayment(string userId, CheckoutPlan plan)
        {
            var payments = await unitOfWork.PaymentRepository.GetAllAsync(
                payment => payment.CreatedUser == userId &&
                           payment.PaymentType == PaymentType.Subscription &&
                           (payment.Status == PaymentStatus.Pending ||
                            payment.Status == PaymentStatus.Processing ||
                            payment.Status == PaymentStatus.RetryPending),
                include: query => query.Include(payment => payment.Subscription),
                asNoTracking: true);

            return payments.FirstOrDefault(payment =>
                payment.Subscription != null &&
                ((plan.SubscriptionPlanId.HasValue && payment.Subscription.SubscriptionPlanId == plan.SubscriptionPlanId) ||
                 (plan.OccupationPricingId.HasValue && payment.Subscription.OccupationPricingId == plan.OccupationPricingId)));
        }

        private async Task<ResponseDto<PaymentResponseDto>> CreateSubscriptionPaymentRecord(
            string userId,
            CreateSubscriptionPaymentRequestDto request,
            CheckoutPlan plan,
            int subscriptionId,
            CancellationToken cancellationToken)
        {
            var paymentReference = $"PAY-{Guid.NewGuid():N}"[..24].ToUpperInvariant();
            var providerName = string.IsNullOrWhiteSpace(request.Provider) ? options.Value.Payments.DefaultProvider : request.Provider;
            var provider = paymentProviders.FirstOrDefault(item => item.Name.Equals(providerName, StringComparison.OrdinalIgnoreCase))
                ?? throw new InvalidOperationException($"Payment provider '{providerName}' is not registered.");
            var providerResult = await provider.CreatePaymentAsync(
                new ProviderPaymentRequestDto
                {
                    PaymentReference = paymentReference,
                    Amount = plan.Amount,
                    Currency = plan.Currency,
                    PaymentType = PaymentType.Subscription,
                    Description = $"Employer subscription payment - {plan.Name}",
                },
                cancellationToken);

            var payment = new PaymentEntity
            {
                PaymentReference = paymentReference,
                IdempotencyKey = request.IdempotencyKey,
                Amount = plan.Amount,
                Currency = plan.Currency,
                Status = PaymentStatus.Processing,
                Provider = provider.Name,
                ProviderReference = providerResult.ProviderReference,
                ProviderTransactionId = providerResult.ProviderTransactionId,
                PaymentUrl = providerResult.PaymentUrl,
                ProviderStatus = providerResult.ProviderStatus,
                PaymentType = PaymentType.Subscription,
                SubscriptionId = subscriptionId,
                OccupationPricingId = plan.OccupationPricingId,
                LastAttemptAt = DateTime.UtcNow,
                CreatedUser = userId,
                CreatedDate = DateTime.UtcNow,
            };

            await unitOfWork.ExecuteInTransactionAsync(
                async () =>
            {
                await unitOfWork.PaymentRepository.CreateAsync(payment, 0, cancellationToken);
                await unitOfWork.PaymentAuditRepository.CreateAsync(
                    new PaymentAuditEntity
                    {
                        Payment = payment,
                        FromStatus = PaymentStatus.Pending,
                        ToStatus = payment.Status,
                        Provider = payment.Provider,
                        ProviderReference = payment.ProviderReference,
                        ProviderTransactionId = payment.ProviderTransactionId,
                        EventType = "created",
                        Notes = "Subscription checkout created.",
                        OccurredAt = DateTime.UtcNow,
                        CreatedUser = userId,
                        CreatedDate = DateTime.UtcNow,
                    },
                    0,
                    cancellationToken);
            },
                cancellationToken);

            return new ResponseDto<PaymentResponseDto> { Data = MapPayment(payment), Validation = CustomValidation.Successful };
        }

        /// <summary>Carries resolved plan information needed to create a subscription and payment within a single checkout flow.</summary>
        /// <param name="SubscriptionPlanId">ID of the subscription plan if the plan-based path is used.</param>
        /// <param name="OccupationPricingId">ID of the occupation pricing record if the pricing-based path is used.</param>
        /// <param name="Tier">The subscription tier resolved for this checkout.</param>
        /// <param name="Amount">The payment amount in the plan's currency.</param>
        /// <param name="Currency">The ISO 4217 currency code.</param>
        /// <param name="Name">The display name used in the payment description.</param>
        private sealed record CheckoutPlan(
            int? SubscriptionPlanId,
            int? OccupationPricingId,
            SubscriptionTier Tier,
            decimal Amount,
            string Currency,
            string Name);
    }
}
