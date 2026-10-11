// <copyright file="PaymentService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using System.Security.Cryptography;
    using System.Text;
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
    /// Coordinates provider-agnostic payment creation, webhooks, retries, and payment audit entries.
    /// </summary>
    internal class PaymentService(
        ILogger<PaymentService> logger,
        IUnitOfWork unitOfWork,
        IEnumerable<IPaymentProvider> paymentProviders,
        IEmployerService employerService,
        IOptions<AppSettings> options) : IPaymentService
    {
        /// <summary>Default worker access duration in days when the plan does not specify one.</summary>
        private const int DefaultWorkerAccessDays = 180;

        /// <summary>Default employer subscription duration in days when the plan does not specify one.</summary>
        private const int DefaultSubscriptionDays = 30;

        /// <summary>Maximum age of a processing profile-unlock payment before it is considered stale and eligible for expiry.</summary>
        private static readonly TimeSpan ProfileUnlockProcessingTimeout = TimeSpan.FromMinutes(30);

        /// <inheritdoc/>
        public async Task<ResponseDto<PaymentResponseDto>> CreateProfileUnlockPayment(CreateProfileUnlockPaymentRequestDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null || currentUser.UserType != UserType.Employer)
                {
                    return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.Forbidden };
                }

                var workerProfileId = ResolveWorkerProfileId(request);
                if (workerProfileId <= 0)
                {
                    return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.BadRequest };
                }

                var existing = await this.GetIdempotentPayment(currentUser.Id, request.IdempotencyKey);
                if (existing != null)
                {
                    return Successful(existing);
                }

                var employerProfile = await unitOfWork.EmployerProfileRepository.GetAsync(
                    profile => profile.UserId == currentUser.Id,
                    include: query => query.Include(profile => profile.Subscriptions),
                    asNoTracking: true);

                if (employerProfile == null)
                {
                    return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.NotFound };
                }

                var access = employerService.EvaluateAccess(employerProfile);
                if (!access.CanBrowseWorkers)
                {
                    return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.Forbidden };
                }

                var profile = await unitOfWork.ProfileRepository.GetAsync(
                    x => x.Id == workerProfileId && x.IsVisible && x.WorkerStatus == WorkerStatus.Verified,
                    include: query => query
                        .Include(worker => worker.Occupations)
                            .ThenInclude(occupation => occupation.Occupation)
                        .Include(worker => worker.Occupations)
                            .ThenInclude(occupation => occupation.DemandScores),
                    asNoTracking: true,
                    asSplitQuery: true);

                if (profile == null)
                {
                    return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.NotFound };
                }

                var activeUnlock = await this.GetActiveUnlock(currentUser.Id, workerProfileId);
                if (activeUnlock != null)
                {
                    return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.Conflict };
                }

                var pendingPayment = await unitOfWork.PaymentRepository.GetAsync(
                    payment => payment.CreatedUser == currentUser.Id &&
                               payment.PaymentType == PaymentType.ProfileUnlock &&
                               payment.WorkerProfileId == workerProfileId &&
                               (payment.Status == PaymentStatus.Pending ||
                                payment.Status == PaymentStatus.Processing ||
                                payment.Status == PaymentStatus.RetryPending),
                    asNoTracking: false);

                if (pendingPayment != null)
                {
                    if (IsStaleProfileUnlockProcessingPayment(pendingPayment))
                    {
                        await unitOfWork.ExecuteInTransactionAsync(
                            async () =>
                        {
                            var from = pendingPayment.Status;
                            pendingPayment.Status = PaymentStatus.Failed;
                            pendingPayment.FailureReason = "Profile unlock payment expired before completion.";
                            pendingPayment.NextRetryAt = null;
                            pendingPayment.ReconciledAt = DateTime.UtcNow;
                            await this.AddAudit(
                                pendingPayment,
                                from,
                                pendingPayment.Status,
                                "expired",
                                "Stale profile unlock payment expired before creating a new attempt.",
                                cancellationToken,
                                currentUser.Id);
                        },
                            cancellationToken);
                    }
                    else
                    {
                        return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.Conflict };
                    }
                }

                var pricing = await this.ResolveUnlockPricing(profile, request.OccupationPricingId);
                if (pricing == null)
                {
                    return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.NotFound };
                }

                var payment = await this.CreateProviderPayment(
                    currentUser.Id,
                    request.Provider,
                    request.IdempotencyKey,
                    PaymentType.ProfileUnlock,
                    pricing.ProfileUnlockFee,
                    "Profile unlock payment",
                    workerProfileId,
                    pricing.Id,
                    null,
                    currentUser.Email ?? string.Empty,
                    null,
                    request.CallbackUrl,
                    cancellationToken);

                return Successful(payment);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while creating profile unlock payment.");
                return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<PaymentResponseDto>> CreateVerificationPayment(CreateVerificationPaymentRequestDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser?.Profile == null || currentUser.UserType != UserType.Worker)
                {
                    return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.Forbidden };
                }

                var existing = await this.GetIdempotentPayment(currentUser.Id, request.IdempotencyKey);
                if (existing != null)
                {
                    return Successful(existing);
                }

                var (pricing, verificationAmount) = await this.ResolveVerificationPricing(
                    currentUser.Profile.Id,
                    request.ProfileOccupationId,
                    request.OptionalCheckTypes);
                if (pricing == null)
                {
                    return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.NotFound };
                }

                var payment = await this.CreateProviderPayment(
                    currentUser.Id,
                    request.Provider,
                    request.IdempotencyKey,
                    PaymentType.WorkerActivation,
                    verificationAmount,
                    "Worker verification activation payment",
                    currentUser.Profile.Id,
                    pricing.Id,
                    null,
                    currentUser.Email ?? string.Empty,
                    $"{currentUser.Profile.FirstName} {currentUser.Profile.LastName}".Trim(),
                    request.CallbackUrl,
                    cancellationToken);

                return Successful(payment);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while creating worker verification payment.");
                return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<PaymentResponseDto>> GetPayment(string paymentReference, CancellationToken cancellationToken = default)
        {
            var payment = await unitOfWork.PaymentRepository.GetAsync(x => x.PaymentReference == paymentReference, asNoTracking: true);
            if (payment == null)
            {
                return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.NotFound };
            }

            if (!await this.CanAccessPayment(payment))
            {
                return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.Forbidden };
            }

            return Successful(payment);
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<PaymentResponseDto>> RetryPayment(string paymentReference, CancellationToken cancellationToken = default)
        {
            try
            {
                var payment = await unitOfWork.PaymentRepository.GetAsync(x => x.PaymentReference == paymentReference);
                if (payment == null)
                {
                    return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.NotFound };
                }

                if (!await this.CanAccessPayment(payment))
                {
                    return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.Forbidden };
                }

                if (payment.RetryCount >= options.Value.Payments.MaxRetryCount ||
                    payment.Status is PaymentStatus.Pending or PaymentStatus.Processing or PaymentStatus.Completed or PaymentStatus.Refunded)
                {
                    return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.BadRequest };
                }

                var provider = this.ResolveProvider(payment.Provider);
                var providerResult = await provider.CreatePaymentAsync(
                    new ProviderPaymentRequestDto
                    {
                        PaymentReference = payment.PaymentReference,
                        Amount = payment.Amount,
                        Currency = payment.Currency,
                        PaymentType = payment.PaymentType,
                        Description = payment.PaymentType.ToString(),
                    },
                    cancellationToken);

                await unitOfWork.ExecuteInTransactionAsync(
                    async () =>
                {
                    var from = payment.Status;
                    payment.Status = PaymentStatus.Processing;
                    payment.RetryCount++;
                    payment.LastAttemptAt = DateTime.UtcNow;
                    payment.NextRetryAt = null;
                    payment.ProviderReference = providerResult.ProviderReference;
                    payment.ProviderTransactionId = providerResult.ProviderTransactionId;
                    payment.PaymentUrl = providerResult.PaymentUrl;
                    payment.ProviderStatus = providerResult.ProviderStatus;
                    await this.AddAudit(payment, from, payment.Status, "retry", "Payment retry requested.", cancellationToken);
                },
                    cancellationToken);

                return Successful(payment);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while retrying payment.");
                return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<AdminPaymentRetryItemDto>> AdminRetryPayment(string paymentReference, CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null || currentUser.UserType != UserType.Admin)
                {
                    return new ResponseDto<AdminPaymentRetryItemDto> { Validation = CustomValidation.Forbidden };
                }

                var payment = await unitOfWork.PaymentRepository.GetAsync(
                    x => x.PaymentReference == paymentReference,
                    include: query => query
                        .Include(item => item.WorkerProfile)
                            .ThenInclude(profile => profile!.User)
                        .Include(item => item.Subscription)
                            .ThenInclude(subscription => subscription!.User));

                if (payment == null)
                {
                    return new ResponseDto<AdminPaymentRetryItemDto> { Validation = CustomValidation.NotFound };
                }

                if (!CanAdminRetry(payment))
                {
                    return new ResponseDto<AdminPaymentRetryItemDto> { Validation = CustomValidation.BadRequest };
                }

                var provider = this.ResolveProvider(payment.Provider);
                var providerResult = await provider.CreatePaymentAsync(
                    new ProviderPaymentRequestDto
                    {
                        PaymentReference = payment.PaymentReference,
                        Amount = payment.Amount,
                        Currency = payment.Currency,
                        PaymentType = payment.PaymentType,
                        Description = payment.PaymentType.ToString(),
                    },
                    cancellationToken);

                await unitOfWork.ExecuteInTransactionAsync(
                    async () =>
                {
                    var from = payment.Status;
                    payment.Status = PaymentStatus.Pending;
                    payment.RetryCount++;
                    payment.LastAttemptAt = DateTime.UtcNow;
                    payment.NextRetryAt = null;
                    payment.ProviderReference = providerResult.ProviderReference;
                    payment.ProviderTransactionId = providerResult.ProviderTransactionId;
                    payment.PaymentUrl = providerResult.PaymentUrl;
                    payment.ProviderStatus = providerResult.ProviderStatus;
                    payment.UpdatedUser = currentUser.Id;
                    payment.UpdatedDate = DateTime.UtcNow;

                    await this.AddAudit(
                        payment,
                        from,
                        payment.Status,
                        "admin-retry",
                        "Admin payment retry/reconciliation requested.",
                        cancellationToken,
                        currentUser.Id);
                },
                    cancellationToken);

                var audits = await unitOfWork.PaymentAuditRepository.GetAllAsync(
                    audit => audit.PaymentId == payment.Id,
                    asNoTracking: true);

                return new ResponseDto<AdminPaymentRetryItemDto>
                {
                    Data = await this.MapAdminPaymentItem(payment, audits, cancellationToken),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while retrying payment as admin.");
                return new ResponseDto<AdminPaymentRetryItemDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<PaymentWebhookResponseDto>> ProcessWebhook(PaymentWebhookRequestDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var provider = this.ResolveProvider(request.Provider);
                var payloadHash = HashPayload(request.Payload);
                var isValid = await provider.ValidateWebhookAsync(request, cancellationToken);
                var webhook = await provider.ParseWebhookAsync(request, cancellationToken);
                var eventId = string.IsNullOrWhiteSpace(webhook.EventId) ? request.EventId : webhook.EventId;

                var existingEvent = await unitOfWork.PaymentWebhookEventRepository.GetAsync(x => x.Provider == provider.Name && x.EventId == eventId);
                if (existingEvent != null)
                {
                    existingEvent.WasReplay = true;
                    await unitOfWork.Commit(cancellationToken);

                    return new ResponseDto<PaymentWebhookResponseDto>
                    {
                        Data = new PaymentWebhookResponseDto { EventId = eventId, PaymentReference = existingEvent.PaymentReference, Processed = false, WasReplay = true },
                        Validation = CustomValidation.Successful,
                    };
                }

                PaymentEntity? payment = null;
                await unitOfWork.ExecuteInTransactionAsync(
                    async () =>
                {
                    var eventEntity = new PaymentWebhookEventEntity
                    {
                        Provider = provider.Name,
                        EventId = eventId,
                        PaymentReference = webhook.PaymentReference,
                        ProviderReference = webhook.ProviderReference,
                        PayloadHash = payloadHash,
                        Signature = request.Signature,
                        IsValid = isValid,
                        ReceivedAt = DateTime.UtcNow,
                        CreatedUser = "payment-webhook",
                        CreatedDate = DateTime.UtcNow,
                    };

                    await unitOfWork.PaymentWebhookEventRepository.CreateAsync(eventEntity, 0, cancellationToken);
                    if (!isValid)
                    {
                        return;
                    }

                    payment = await unitOfWork.PaymentRepository.GetAsync(x => x.PaymentReference == webhook.PaymentReference);
                    if (payment == null)
                    {
                        return;
                    }

                    await this.ApplyWebhook(payment, webhook, eventId, cancellationToken);
                    eventEntity.ProcessedAt = DateTime.UtcNow;
                },
                    cancellationToken);

                return new ResponseDto<PaymentWebhookResponseDto>
                {
                    Data = new PaymentWebhookResponseDto { EventId = eventId, PaymentReference = webhook.PaymentReference, Processed = isValid && payment != null, WasReplay = false },
                    Validation = isValid ? CustomValidation.Successful : CustomValidation.Unauthorized,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while processing payment webhook.");
                return new ResponseDto<PaymentWebhookResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<AdminPaymentRetryQueueResponseDto>> GetRetryQueue(AdminPaymentRetryQueueQueryDto request, CancellationToken cancellationToken = default)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null || currentUser.UserType != UserType.Admin)
            {
                return new ResponseDto<AdminPaymentRetryQueueResponseDto> { Validation = CustomValidation.Forbidden };
            }

            var page = Math.Max(request.Page, 1);
            var pageSize = Math.Clamp(request.PageSize, 1, 50);
            var requestedStatus = ResolveAdminPaymentStatus(request.Status);
            if (!string.IsNullOrWhiteSpace(request.Status) && requestedStatus == null)
            {
                return new ResponseDto<AdminPaymentRetryQueueResponseDto> { Validation = CustomValidation.BadRequest };
            }

            var payments = await unitOfWork.PaymentRepository.GetAllAsync(
                x => requestedStatus.HasValue
                    ? x.Status == requestedStatus.Value
                    : x.Status == PaymentStatus.Pending ||
                      x.Status == PaymentStatus.Processing ||
                      x.Status == PaymentStatus.Failed ||
                      x.Status == PaymentStatus.RetryPending,
                include: query => query
                    .Include(item => item.WorkerProfile)
                        .ThenInclude(profile => profile!.User)
                    .Include(item => item.Subscription)
                        .ThenInclude(subscription => subscription!.User),
                asNoTracking: true);

            var ordered = payments
                .OrderByDescending(payment => payment.LastAttemptAt ?? payment.CreatedDate)
                .ToList();

            var pagePayments = ordered
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var paymentIds = pagePayments.Select(payment => payment.Id).ToHashSet();
            var audits = paymentIds.Count == 0
                ? []
                : await unitOfWork.PaymentAuditRepository.GetAllAsync(
                    audit => paymentIds.Contains(audit.PaymentId),
                    asNoTracking: true);

            var result = new List<AdminPaymentRetryItemDto>();
            foreach (var payment in pagePayments)
            {
                result.Add(await this.MapAdminPaymentItem(
                    payment,
                    audits.Where(audit => audit.PaymentId == payment.Id),
                    cancellationToken));
            }

            return new ResponseDto<AdminPaymentRetryQueueResponseDto>
            {
                Data = new AdminPaymentRetryQueueResponseDto
                {
                    Data = result,
                    Page = page,
                    PageSize = pageSize,
                    Total = ordered.Count,
                },
                Validation = CustomValidation.Successful,
            };
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<PaymentResponseDto>> DevVerifyPaymentAsync(string paymentReference, CancellationToken cancellationToken = default)
        {
            return await this.VerifyPaymentWithProviderAsync(paymentReference, "dev-verify", cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<PaymentResponseDto>> VerifyPaymentAsync(string paymentReference, CancellationToken cancellationToken = default)
        {
            return await this.VerifyPaymentWithProviderAsync(paymentReference, "verify", cancellationToken);
        }

        private static int ResolveWorkerProfileId(CreateProfileUnlockPaymentRequestDto request)
        {
            if (int.TryParse(request.WorkerProfileId, out var workerProfileId) && workerProfileId > 0)
            {
                return workerProfileId;
            }

            return request.ProfileId;
        }

        private static PaymentStatus? ResolveAdminPaymentStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                return null;
            }

            return status.Trim().ToLowerInvariant() switch
            {
                "pending" => PaymentStatus.Pending,
                "failed" => PaymentStatus.Failed,
                "completed" => PaymentStatus.Completed,
                "cancelled" or "canceled" => PaymentStatus.Cancelled,
                _ => null,
            };
        }

        private static bool CanAdminRetry(PaymentEntity payment)
        {
            return payment.Status is PaymentStatus.Pending or PaymentStatus.Failed or PaymentStatus.RetryPending;
        }

        private static bool IsStaleProfileUnlockProcessingPayment(PaymentEntity payment)
        {
            if (payment.PaymentType != PaymentType.ProfileUnlock || payment.Status != PaymentStatus.Processing)
            {
                return false;
            }

            var lastAttempt = payment.LastAttemptAt ?? payment.CreatedDate;
            return lastAttempt <= DateTime.UtcNow.Subtract(ProfileUnlockProcessingTimeout);
        }

        private static int ResolveViewCreditAmount(BillingPlanEntity plan)
        {
            return plan.ViewCreditAmount ?? plan.CreditAmount ?? 0;
        }

        private static string FormatEmployerName(Vettly.Entities.Account.ApplicationUserEntity user)
        {
            if (!string.IsNullOrWhiteSpace(user.EmployerProfile?.CompanyName))
            {
                return user.EmployerProfile.CompanyName;
            }

            return string.IsNullOrWhiteSpace(user.UserName) ? user.Email ?? string.Empty : user.UserName;
        }

        private static string ToPaymentStatusLabel(PaymentStatus status)
        {
            return status == PaymentStatus.RetryPending ? "Pending" : status.ToString();
        }

        private static string ToPaymentTypeLabel(PaymentType paymentType)
        {
            return paymentType == PaymentType.WorkerActivation ? "Verification" : paymentType.ToString();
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

        private static ResponseDto<PaymentResponseDto> Successful(PaymentEntity payment)
        {
            return new ResponseDto<PaymentResponseDto>
            {
                Data = MapPayment(payment),
                Validation = CustomValidation.Successful,
            };
        }

        private static string HashPayload(string payload)
        {
            return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(payload))).ToLowerInvariant();
        }

        private async Task<ResponseDto<PaymentResponseDto>> VerifyPaymentWithProviderAsync(
            string paymentReference,
            string auditEventPrefix,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var payment = await unitOfWork.PaymentRepository.GetAsync(x => x.PaymentReference == paymentReference);
                if (payment == null)
                {
                    return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.NotFound };
                }

                if (!await this.CanAccessPayment(payment))
                {
                    return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.Forbidden };
                }

                var provider = this.ResolveProvider(payment.Provider);
                var result = await provider.VerifyPaymentAsync(payment.ProviderReference, cancellationToken);
                if (!string.Equals(result.PaymentReference, payment.PaymentReference, StringComparison.OrdinalIgnoreCase))
                {
                    logger.LogWarning(
                        "Provider verification reference mismatch for payment {PaymentReference}. Provider returned {ProviderPaymentReference}.",
                        payment.PaymentReference,
                        result.PaymentReference);
                    return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.BadRequest };
                }

                await unitOfWork.ExecuteInTransactionAsync(
                    async () =>
                {
                    await this.ApplyWebhook(payment, result, $"{auditEventPrefix}-{DateTime.UtcNow:yyyyMMddHHmmss}", cancellationToken);
                },
                    cancellationToken);

                return Successful(payment);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while verifying payment with provider.");
                return new ResponseDto<PaymentResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        private async Task<PaymentEntity> CreateProviderPayment(
            string userId,
            string requestedProvider,
            string idempotencyKey,
            PaymentType paymentType,
            decimal amount,
            string description,
            int? workerProfileId,
            int? occupationPricingId,
            int? subscriptionId,
            string customerEmail = "",
            string? customerName = null,
            string? callbackUrl = null,
            CancellationToken cancellationToken = default)
        {
            var provider = this.ResolveProvider(requestedProvider);
            var reference = $"PAY-{Guid.NewGuid():N}"[..24].ToUpperInvariant();
            var providerResult = await provider.CreatePaymentAsync(
                new ProviderPaymentRequestDto
                {
                    PaymentReference = reference,
                    Amount = amount,
                    Currency = "ZAR",
                    PaymentType = paymentType,
                    Description = description,
                    CustomerEmail = customerEmail,
                    CustomerName = customerName,
                    CallbackUrl = callbackUrl,
                },
                cancellationToken);

            var payment = new PaymentEntity
            {
                PaymentReference = reference,
                IdempotencyKey = idempotencyKey,
                Amount = amount,
                Currency = "ZAR",
                Status = PaymentStatus.Processing,
                Provider = provider.Name,
                ProviderReference = providerResult.ProviderReference,
                ProviderTransactionId = providerResult.ProviderTransactionId,
                PaymentUrl = providerResult.PaymentUrl,
                ProviderStatus = providerResult.ProviderStatus,
                PaymentType = paymentType,
                WorkerProfileId = workerProfileId,
                OccupationPricingId = occupationPricingId,
                SubscriptionId = subscriptionId,
                LastAttemptAt = DateTime.UtcNow,
                CreatedUser = userId,
                CreatedDate = DateTime.UtcNow,
            };

            await unitOfWork.ExecuteInTransactionAsync(
                async () =>
            {
                await unitOfWork.PaymentRepository.CreateAsync(payment, 0, cancellationToken);
                await this.AddAudit(payment, PaymentStatus.Pending, payment.Status, "created", "Payment checkout created.", cancellationToken);
            },
                cancellationToken);

            return payment;
        }

        private async Task ApplyWebhook(PaymentEntity payment, ProviderWebhookResultDto webhook, string eventId, CancellationToken cancellationToken)
        {
            var from = payment.Status;
            payment.Status = webhook.PaymentStatus;
            payment.ProviderReference = string.IsNullOrWhiteSpace(webhook.ProviderReference) ? payment.ProviderReference : webhook.ProviderReference;
            payment.ProviderTransactionId = string.IsNullOrWhiteSpace(webhook.ProviderTransactionId) ? payment.ProviderTransactionId : webhook.ProviderTransactionId;
            payment.ProviderStatus = webhook.ProviderStatus;
            payment.LastWebhookEventId = eventId;
            payment.FailureReason = webhook.FailureReason;

            if (payment.Status == PaymentStatus.Completed)
            {
                payment.PaidAt ??= webhook.PaidAt ?? DateTime.UtcNow;
                payment.ReconciledAt = DateTime.UtcNow;
                if (from != PaymentStatus.Completed)
                {
                    await this.ApplyCompletedBusinessEffect(payment, cancellationToken);
                }
            }
            else if (payment.Status == PaymentStatus.Failed)
            {
                payment.NextRetryAt = payment.RetryCount < options.Value.Payments.MaxRetryCount ? DateTime.UtcNow.AddMinutes(15) : null;
                payment.Status = payment.NextRetryAt.HasValue ? PaymentStatus.RetryPending : PaymentStatus.Failed;
            }
            else if (payment.Status is PaymentStatus.Cancelled or PaymentStatus.Refunded)
            {
                payment.NextRetryAt = null;
                payment.ReconciledAt = DateTime.UtcNow;
                await this.ReleasePendingEmployerSubscriptionAsync(payment, cancellationToken);
            }

            await this.AddAudit(payment, from, payment.Status, "webhook", $"Webhook {eventId} applied.", cancellationToken);
        }

        private async Task ApplyCompletedBusinessEffect(PaymentEntity payment, CancellationToken cancellationToken)
        {
            await this.ActivateLegacySubscriptionAsync(payment, cancellationToken);
            await this.ApplyProfileUnlockAsync(payment, cancellationToken);
            await this.ActivateWorkerProfileAsync(payment, cancellationToken);
            await this.ActivateWorkerAccessAsync(payment, cancellationToken);
            await this.MintUnlockCreditsAsync(payment, cancellationToken);
            await this.MintHireCreditsAsync(payment, cancellationToken);
            await this.ActivateEmployerSubscriptionAsync(payment, cancellationToken);
        }

        private async Task ActivateLegacySubscriptionAsync(PaymentEntity payment, CancellationToken cancellationToken)
        {
            if (payment.SubscriptionId.HasValue)
            {
                var subscription = await unitOfWork.SubscriptionRepository.GetAsync(x => x.Id == payment.SubscriptionId.Value);
                if (subscription != null)
                {
                    var now = payment.PaidAt ?? DateTime.UtcNow;
                    subscription.Status = SubscriptionStatus.Active;
                    subscription.AmountPaid = payment.Amount;
                    subscription.StartDate = now;
                    subscription.EndDate = now.AddMonths(1);

                    var employerProfile = await unitOfWork.EmployerProfileRepository.GetAsync(profile => profile.UserId == subscription.UserId);
                    if (employerProfile != null)
                    {
                        employerProfile.SubscriptionTier = subscription.Tier;
                        employerProfile.LifecycleStatus = EmployerLifecycleStatus.HiringAccess;
                        employerProfile.HiringAccessGrantedAt ??= now;
                    }

                    var otherActive = await unitOfWork.SubscriptionRepository.GetAllAsync(
                        other => other.UserId == subscription.UserId
                                 && other.Id != subscription.Id
                                 && other.Status == SubscriptionStatus.Active);

                    foreach (var other in otherActive)
                    {
                        other.Status = SubscriptionStatus.Cancelled;
                        other.UpdatedDate = DateTime.UtcNow;
                    }
                }
            }
        }

        private async Task ApplyProfileUnlockAsync(PaymentEntity payment, CancellationToken cancellationToken)
        {
            if (payment.PaymentType == PaymentType.ProfileUnlock && payment.WorkerProfileId.HasValue && payment.OccupationPricingId.HasValue && !payment.ProfileUnlockId.HasValue)
            {
                var unlock = new ProfileUnlockEntity
                {
                    ProfileId = payment.WorkerProfileId.Value,
                    OccupationPricingId = payment.OccupationPricingId.Value,
                    AmountPaid = payment.Amount,
                    UnlockedAt = DateTime.UtcNow,
                    ExpiresAt = DateTime.UtcNow.AddDays(30),
                    IsActive = true,
                    CreatedUser = payment.CreatedUser,
                    CreatedDate = DateTime.UtcNow,
                };

                await unitOfWork.ProfileUnlockRepository.CreateAsync(unlock, 0, cancellationToken);
                payment.ProfileUnlock = unlock;
            }
        }

        private async Task ActivateWorkerProfileAsync(PaymentEntity payment, CancellationToken cancellationToken)
        {
            if (payment.PaymentType == PaymentType.WorkerActivation && payment.WorkerProfileId.HasValue)
            {
                var profile = await unitOfWork.ProfileRepository.GetAsync(x => x.Id == payment.WorkerProfileId.Value);
                if (profile != null && profile.Status == ProfileStatus.PaymentPending)
                {
                    profile.Status = ProfileStatus.Submitted;
                    if (profile.WorkerStatus is not WorkerStatus.Verified and not WorkerStatus.Suspended)
                    {
                        profile.WorkerStatus = WorkerStatus.PendingVerification;
                        profile.OnboardingSubmittedAt ??= payment.PaidAt ?? DateTime.UtcNow;
                    }
                }
            }
        }

        private async Task ActivateWorkerAccessAsync(PaymentEntity payment, CancellationToken cancellationToken)
        {
            if (payment.WorkerAccessId.HasValue)
            {
                var workerAccess = await unitOfWork.WorkerAccessRepository.GetAsync(
                    x => x.Id == payment.WorkerAccessId.Value);

                if (workerAccess != null && workerAccess.Status != EntitlementStatus.Active)
                {
                    var paidAt = payment.PaidAt ?? DateTime.UtcNow;
                    var plan = payment.BillingPlanId.HasValue
                        ? await unitOfWork.BillingPlanRepository.GetAsync(x => x.Id == payment.BillingPlanId.Value)
                        : null;
                    var durationDays = plan?.DurationDays ?? DefaultWorkerAccessDays;
                    var isRenewal = workerAccess.LastRenewalDate.HasValue;

                    workerAccess.Status = EntitlementStatus.Active;
                    workerAccess.AccessStartDate = paidAt;
                    workerAccess.AccessExpiryDate = paidAt.AddDays(durationDays);
                    if (isRenewal)
                    {
                        workerAccess.LastRenewalDate = paidAt;
                    }
                }
            }
        }

        private async Task MintUnlockCreditsAsync(PaymentEntity payment, CancellationToken cancellationToken)
        {
            if (payment.PaymentType == PaymentType.UnlockCredits
                && payment.BillingPlanId.HasValue
                && !payment.EmployerSubscriptionId.HasValue)
            {
                var employerProfile = await unitOfWork.EmployerProfileRepository.GetAsync(
                    x => x.UserId == payment.CreatedUser,
                    asNoTracking: true);
                if (employerProfile == null)
                {
                    return;
                }

                var plan = await unitOfWork.BillingPlanRepository.GetAsync(x => x.Id == payment.BillingPlanId.Value);
                var viewCredits = plan == null ? 0 : ResolveViewCreditAmount(plan);
                if (plan != null && viewCredits > 0)
                {
                    var paidAt = payment.PaidAt ?? DateTime.UtcNow;
                    await unitOfWork.ProfileUnlockCreditRepository.CreateAsync(
                        new ProfileUnlockCreditEntity
                        {
                            EmployerProfileId = employerProfile.Id,
                            BillingPlanId = plan.Id,
                            TotalCredits = viewCredits,
                            RemainingCredits = viewCredits,
                            ConsumedCredits = 0,
                            IssuedAt = paidAt,
                            ExpiryDate = plan.DurationDays.HasValue ? paidAt.AddDays(plan.DurationDays.Value) : null,
                            IsActive = true,
                            CreatedUser = payment.CreatedUser,
                            CreatedDate = DateTime.UtcNow,
                        },
                        0,
                        cancellationToken);
                }
            }
        }

        private async Task MintHireCreditsAsync(PaymentEntity payment, CancellationToken cancellationToken)
        {
            if (payment.PaymentType == PaymentType.HireCreditsPurchase
                && payment.BillingPlanId.HasValue
                && !payment.EmployerSubscriptionId.HasValue)
            {
                var employerProfile = await unitOfWork.EmployerProfileRepository.GetAsync(
                    x => x.UserId == payment.CreatedUser,
                    asNoTracking: true);
                if (employerProfile == null)
                {
                    return;
                }

                var plan = await unitOfWork.BillingPlanRepository.GetAsync(x => x.Id == payment.BillingPlanId.Value);
                var hireCredits = plan?.HireCreditAmount ?? 0;
                if (plan != null && hireCredits > 0)
                {
                    var paidAt = payment.PaidAt ?? DateTime.UtcNow;
                    await unitOfWork.HireCreditPoolRepository.CreateAsync(
                        new HireCreditPoolEntity
                        {
                            EmployerProfileId = employerProfile.Id,
                            BillingPlanId = plan.Id,
                            TotalCredits = hireCredits,
                            RemainingCredits = hireCredits,
                            ConsumedCredits = 0,
                            IssuedAt = paidAt,
                            ExpiryDate = plan.DurationDays.HasValue ? paidAt.AddDays(plan.DurationDays.Value) : null,
                            IsActive = true,
                            CreatedUser = payment.CreatedUser,
                            CreatedDate = DateTime.UtcNow,
                        },
                        0,
                        cancellationToken);
                }
            }
        }

        private async Task ActivateEmployerSubscriptionAsync(PaymentEntity payment, CancellationToken cancellationToken)
        {
            if (payment.EmployerSubscriptionId.HasValue)
            {
                var employerSubscription = await unitOfWork.EmployerSubscriptionRepository.GetAsync(
                    x => x.Id == payment.EmployerSubscriptionId.Value);

                if (employerSubscription != null && employerSubscription.Status != SubscriptionStatus.Active)
                {
                    var paidAt = payment.PaidAt ?? DateTime.UtcNow;
                    var isRenewal = employerSubscription.LastRenewalDate.HasValue
                        || employerSubscription.Status == SubscriptionStatus.Expired;

                    var plan = payment.BillingPlanId.HasValue
                        ? await unitOfWork.BillingPlanRepository.GetAsync(x => x.Id == payment.BillingPlanId.Value)
                        : null;
                    var durationDays = plan?.DurationDays ?? DefaultSubscriptionDays;

                    employerSubscription.Status = SubscriptionStatus.Active;
                    employerSubscription.StartDate = paidAt;
                    employerSubscription.ExpiryDate = paidAt.AddDays(durationDays);
                    if (isRenewal)
                    {
                        employerSubscription.LastRenewalDate = paidAt;
                    }

                    if (employerSubscription.IncludedUnlockCredits > 0)
                    {
                        var existingPool = await unitOfWork.ProfileUnlockCreditRepository.GetAsync(
                            x => x.EmployerSubscriptionId == employerSubscription.Id);

                        if (existingPool == null)
                        {
                            await unitOfWork.ProfileUnlockCreditRepository.CreateAsync(
                                new ProfileUnlockCreditEntity
                                {
                                    EmployerProfileId = employerSubscription.EmployerProfileId,
                                    BillingPlanId = employerSubscription.BillingPlanId,
                                    EmployerSubscriptionId = employerSubscription.Id,
                                    TotalCredits = employerSubscription.IncludedUnlockCredits,
                                    RemainingCredits = employerSubscription.IncludedUnlockCredits,
                                    ConsumedCredits = 0,
                                    IssuedAt = paidAt,
                                    ExpiryDate = employerSubscription.ExpiryDate,
                                    IsActive = true,
                                    CreatedUser = payment.CreatedUser,
                                    CreatedDate = DateTime.UtcNow,
                                },
                                0,
                                cancellationToken);
                        }
                    }

                    if (employerSubscription.IncludedHireCredits > 0)
                    {
                        var existingHirePool = await unitOfWork.HireCreditPoolRepository.GetAsync(
                            x => x.EmployerSubscriptionId == employerSubscription.Id);

                        if (existingHirePool == null)
                        {
                            await unitOfWork.HireCreditPoolRepository.CreateAsync(
                                new HireCreditPoolEntity
                                {
                                    EmployerProfileId = employerSubscription.EmployerProfileId,
                                    BillingPlanId = employerSubscription.BillingPlanId,
                                    EmployerSubscriptionId = employerSubscription.Id,
                                    TotalCredits = employerSubscription.IncludedHireCredits,
                                    RemainingCredits = employerSubscription.IncludedHireCredits,
                                    ConsumedCredits = 0,
                                    IssuedAt = paidAt,
                                    ExpiryDate = employerSubscription.ExpiryDate,
                                    IsActive = true,
                                    CreatedUser = payment.CreatedUser,
                                    CreatedDate = DateTime.UtcNow,
                                },
                                0,
                                cancellationToken);
                        }
                    }
                }
            }
        }

        private async Task ReleasePendingEmployerSubscriptionAsync(PaymentEntity payment, CancellationToken cancellationToken)
        {
            if (!payment.EmployerSubscriptionId.HasValue)
            {
                return;
            }

            var employerSubscription = await unitOfWork.EmployerSubscriptionRepository.GetAsync(
                x => x.Id == payment.EmployerSubscriptionId.Value);

            if (employerSubscription?.Status != SubscriptionStatus.PendingPayment)
            {
                return;
            }

            employerSubscription.Status = SubscriptionStatus.Cancelled;
            employerSubscription.IsActive = false;
            employerSubscription.UpdatedUser = payment.CreatedUser;
            employerSubscription.UpdatedDate = DateTime.UtcNow;
        }

        private async Task<PaymentEntity?> GetIdempotentPayment(string userId, string idempotencyKey)
        {
            return string.IsNullOrWhiteSpace(idempotencyKey)
                ? null
                : await unitOfWork.PaymentRepository.GetAsync(x => x.CreatedUser == userId && x.IdempotencyKey == idempotencyKey, asNoTracking: true);
        }

        private async Task<ProfileUnlockEntity?> GetActiveUnlock(string employerUserId, int workerProfileId)
        {
            var unlocks = await unitOfWork.ProfileUnlockRepository.GetAllAsync(
                unlock => unlock.CreatedUser == employerUserId &&
                          unlock.ProfileId == workerProfileId &&
                          unlock.IsActive &&
                          unlock.ExpiresAt > DateTime.UtcNow,
                asNoTracking: true);

            return unlocks.OrderByDescending(unlock => unlock.ExpiresAt).FirstOrDefault();
        }

        private async Task<OccupationPricingEntity?> ResolveUnlockPricing(WorkerProfileEntity worker, int requestedOccupationPricingId)
        {
            if (requestedOccupationPricingId > 0)
            {
                var pricing = await unitOfWork.OccupationPricingRequirementRepository.GetAsync(
                    item => item.Id == requestedOccupationPricingId,
                    include: query => query.Include(item => item.Occupation),
                    asNoTracking: true);

                return pricing != null && worker.Occupations.Any(occupation => occupation.OccupationId == pricing.Occupation.Id)
                    ? pricing
                    : null;
            }

            var occupationId = worker.Occupations
                .OrderByDescending(occupation => occupation.DemandScores.Where(score => score.IsCurrent).Max(score => (decimal?)score.FinalScore) ?? 0)
                .Select(occupation => occupation.OccupationId)
                .FirstOrDefault();

            return occupationId == 0
                ? null
                : await unitOfWork.OccupationPricingRequirementRepository.GetAsync(
                    pricing => pricing.Occupation.Id == occupationId,
                    include: query => query.Include(pricing => pricing.Occupation),
                    asNoTracking: true);
        }

        private async Task<(OccupationPricingEntity? Pricing, decimal Amount)> ResolveVerificationPricing(
            int workerProfileId,
            int? profileOccupationId,
            IEnumerable<VerificationCheckType>? optionalCheckTypes = null)
        {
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
                return (null, 0);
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
                return (null, 0);
            }

            var pricing = await unitOfWork.OccupationPricingRequirementRepository.GetAsync(
                p => p.Occupation.Id == targetOccupation.OccupationId,
                include: q => q.Include(p => p.Occupation),
                asNoTracking: true);

            if (pricing == null)
            {
                return (null, 0);
            }

            var checks = await unitOfWork.OccupationVerificationCheckConfigs.GetByOccupationPricingIdAsync(pricing.Id);
            var isDriverOccupation = targetOccupation.Occupation.Name?.IndexOf("driver", StringComparison.OrdinalIgnoreCase) >= 0;
            var selectedOptionalChecks = optionalCheckTypes?.ToHashSet() ?? [];
            var requiredCheckTotal = checks
                .Where(c =>
                    (!isDriverOccupation || c.CheckType != VerificationCheckType.VehicleLookup) &&
                    (c.IsRequired || selectedOptionalChecks.Contains(c.CheckType)))
                .Sum(c => c.Price);

            var workerVerificationPlan = await unitOfWork.BillingPlanRepository.GetAsync(
                p => p.Code == "WORKER_VERIFICATION",
                asNoTracking: true);
            var baseFee = workerVerificationPlan?.Price ?? pricing.BaseVerificationFee;

            return (pricing, baseFee + requiredCheckTotal);
        }

        private async Task<bool> CanAccessPayment(PaymentEntity payment)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            return currentUser != null &&
                   (currentUser.UserType == UserType.Admin ||
                    string.Equals(payment.CreatedUser, currentUser.Id, StringComparison.OrdinalIgnoreCase));
        }

        private IPaymentProvider ResolveProvider(string requestedProvider)
        {
            var providerName = string.IsNullOrWhiteSpace(requestedProvider) ? options.Value.Payments.DefaultProvider : requestedProvider;
            return paymentProviders.FirstOrDefault(provider => provider.Name.Equals(providerName, StringComparison.OrdinalIgnoreCase))
                ?? throw new InvalidOperationException($"Payment provider '{providerName}' is not registered.");
        }

        private async Task AddAudit(PaymentEntity payment, PaymentStatus from, PaymentStatus to, string eventType, string notes, CancellationToken cancellationToken, string? createdUser = null)
        {
            await unitOfWork.PaymentAuditRepository.CreateAsync(
                new PaymentAuditEntity
                {
                    Payment = payment,
                    FromStatus = from,
                    ToStatus = to,
                    Provider = payment.Provider,
                    ProviderReference = payment.ProviderReference,
                    ProviderTransactionId = payment.ProviderTransactionId,
                    EventType = eventType,
                    Notes = notes,
                    OccurredAt = DateTime.UtcNow,
                    CreatedUser = createdUser ?? payment.CreatedUser,
                    CreatedDate = DateTime.UtcNow,
                },
                0,
                cancellationToken);
        }

        private async Task<AdminPaymentRetryItemDto> MapAdminPaymentItem(
            PaymentEntity payment,
            IEnumerable<PaymentAuditEntity> audits,
            CancellationToken cancellationToken)
        {
            var (ownerName, ownerType) = await this.ResolvePaymentOwner(payment, cancellationToken);
            var history = audits
                .OrderByDescending(audit => audit.OccurredAt)
                .Select(audit => new AdminPaymentRetryHistoryDto
                {
                    Id = audit.Id,
                    PaymentReference = payment.PaymentReference,
                    Status = ToPaymentStatusLabel(audit.ToStatus),
                    ProviderReference = audit.ProviderReference,
                    AttemptedAt = audit.OccurredAt,
                    Message = string.IsNullOrWhiteSpace(audit.Notes) ? audit.EventType : audit.Notes,
                })
                .ToList();

            return new AdminPaymentRetryItemDto
            {
                PaymentId = payment.Id,
                PaymentReference = payment.PaymentReference,
                Provider = payment.Provider,
                ProviderReference = payment.ProviderReference,
                PaymentType = ToPaymentTypeLabel(payment.PaymentType),
                Status = ToPaymentStatusLabel(payment.Status),
                Amount = payment.Amount,
                Currency = payment.Currency,
                RetryCount = payment.RetryCount,
                NextRetryAt = payment.NextRetryAt,
                LastAttemptAt = payment.LastAttemptAt,
                CreatedAt = payment.CreatedDate,
                OwnerName = ownerName,
                OwnerType = ownerType,
                CanRetry = CanAdminRetry(payment),
                RetryHistory = history,
            };
        }

        private async Task<(string OwnerName, string OwnerType)> ResolvePaymentOwner(PaymentEntity payment, CancellationToken cancellationToken)
        {
            if (payment.WorkerProfile != null && payment.PaymentType == PaymentType.WorkerActivation)
            {
                return ($"{payment.WorkerProfile.FirstName} {payment.WorkerProfile.LastName}".Trim(), "Worker");
            }

            if (payment.Subscription?.User != null)
            {
                var employerName = await this.ResolveUserDisplayName(payment.Subscription.User.Id, cancellationToken);
                return (employerName, "Employer");
            }

            if (!string.IsNullOrWhiteSpace(payment.CreatedUser))
            {
                var user = await unitOfWork.ApplicationUserRepository.GetAsync(
                    item => item.Id == payment.CreatedUser,
                    include: query => query
                        .Include(item => item.Profile)
                        .Include(item => item.EmployerProfile),
                    asNoTracking: true);

                if (user?.UserType == UserType.Worker && user.Profile != null)
                {
                    return ($"{user.Profile.FirstName} {user.Profile.LastName}".Trim(), "Worker");
                }

                if (user?.UserType == UserType.Employer)
                {
                    return (FormatEmployerName(user), "Employer");
                }
            }

            return (string.Empty, string.Empty);
        }

        private async Task<string> ResolveUserDisplayName(string userId, CancellationToken cancellationToken)
        {
            var user = await unitOfWork.ApplicationUserRepository.GetAsync(
                item => item.Id == userId,
                include: query => query
                    .Include(item => item.Profile)
                    .Include(item => item.EmployerProfile),
                asNoTracking: true);

            return user == null ? string.Empty : FormatEmployerName(user);
        }
    }
}
