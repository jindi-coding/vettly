// <copyright file="VerificationService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Mapster;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Options;
    using Vettly.Dto;
    using Vettly.Dto.Configuration;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;
    using Vettly.Entities;
    using Vettly.Entities.Account;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Repositories;
    using Vettly.Interface.Services;
    using Vettly.Interface.Services.Verification;
    using Vettly.Utilities;

    internal class VerificationService(
        IUnitOfWork unitOfWork,
        IEnumerable<IIdentityVerificationProvider> identityProviders,
        IEnumerable<IAMLProvider> amlProviders,
        IVerificationAuditService auditService,
        IDocumentStorageService documentStorageService,
        IVerificationCheckConfigurationRepository verificationCheckConfigurationRepository,
        ITransactionalEmailService transactionalEmailService,
        IOptions<VerifyNowOptions> verifyNowOptions) : IVerificationService
    {
        private readonly VerifyNowOptions verifyNowSettings = verifyNowOptions.Value;

        public async Task<ResponseDto<VerificationRequestResponseDto>> StartIdentityVerificationAsync(
            StartIdentityVerificationRequestDto request,
            CancellationToken cancellationToken = default)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null)
            {
                return new ResponseDto<VerificationRequestResponseDto> { Validation = CustomValidation.Unauthorized };
            }

            if (!await this.IsSubjectAccessible(currentUser, request.SubjectType, request.SubjectId))
            {
                return new ResponseDto<VerificationRequestResponseDto> { Validation = CustomValidation.Forbidden };
            }

            var requiredConsentTypes = new List<VerificationType> { VerificationType.Identity };
            if (request.IncludeSelfieVerification)
            {
                requiredConsentTypes.Add(VerificationType.Selfie);
            }

            if (request.IncludeAmlScreening)
            {
                requiredConsentTypes.Add(VerificationType.AML);
            }

            var consents = await unitOfWork.VerificationConsentRepository.GetAllAsync(
                x => x.SubjectType == request.SubjectType &&
                     x.SubjectId == request.SubjectId &&
                     requiredConsentTypes.Contains(x.VerificationType),
                asNoTracking: true);

            if (requiredConsentTypes.Any(type => consents.All(consent => consent.VerificationType != type)))
            {
                return BadRequest<VerificationRequestResponseDto>("Consent is required before starting every requested verification check.");
            }

            var subject = await this.GetSubjectDetails(request.SubjectType, request.SubjectId);
            if (subject == null)
            {
                return new ResponseDto<VerificationRequestResponseDto> { Validation = CustomValidation.NotFound };
            }

            VerificationRequestEntity? verificationRequest = null;
            await unitOfWork.ExecuteInTransactionAsync(
                async () =>
            {
                verificationRequest = new VerificationRequestEntity
                {
                    SubjectType = request.SubjectType,
                    SubjectId = request.SubjectId,
                    VerificationType = VerificationType.Identity,
                    Status = VerificationStatus.InProgress,
                    ProviderType = VerificationProviderType.SmileId,
                    IsManualReview = false,
                    CreatedUser = currentUser.Id,
                    CreatedDate = DateTime.UtcNow,
                };

                await unitOfWork.VerificationRequestRepository.CreateAsync(verificationRequest, 0, cancellationToken);

                var identityConsent = consents.First(consent => consent.VerificationType == VerificationType.Identity);
                var identityCheck = await this.RunIdentityCheck(verificationRequest, subject, identityConsent.ConsentReference, currentUser.Id, cancellationToken);
                verificationRequest.Status = identityCheck.Status;
                verificationRequest.ProviderReferenceId = identityCheck.ProviderReferenceId;
                verificationRequest.SummaryResult = identityCheck.SummaryResult;
                verificationRequest.FailureReason = identityCheck.FailureReason;
                verificationRequest.CompletedAt = identityCheck.CompletedAt;

                if (request.IncludeSelfieVerification)
                {
                    await this.CreatePendingProviderCheck(verificationRequest, VerificationType.Selfie, "Selfie verification queued for Smile ID.", currentUser.Id, cancellationToken);
                }

                if (request.IncludeAmlScreening)
                {
                    var amlConsent = consents.First(consent => consent.VerificationType == VerificationType.AML);
                    await this.RunAmlCheck(verificationRequest, subject, amlConsent.ConsentReference, currentUser.Id, cancellationToken);
                }

                await auditService.LogAsync(verificationRequest.Id, request.SubjectType, request.SubjectId, VerificationType.Identity, "IdentityVerificationStarted", null, verificationRequest.Status, currentUser.Id, "Identity verification request created.", cancellationToken);
            },
                cancellationToken);

            return new ResponseDto<VerificationRequestResponseDto>
            {
                Data = verificationRequest!.Adapt<VerificationRequestResponseDto>(),
                Validation = CustomValidation.Created,
            };
        }

        public async Task<ResponseDto<VerificationStatusResponseDto>> GetStatusAsync(int? verificationRequestId = null, CancellationToken cancellationToken = default)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null)
            {
                return new ResponseDto<VerificationStatusResponseDto> { Validation = CustomValidation.Unauthorized };
            }

            var requests = await unitOfWork.VerificationRequestRepository.GetAllAsync(
                verificationRequestId.HasValue ? x => x.Id == verificationRequestId.Value : null!,
                asNoTracking: true);

            if (currentUser.UserType != UserType.Admin)
            {
                requests = requests.Where(request => IsSubjectAccessibleSync(currentUser, request.SubjectType, request.SubjectId)).ToList();
            }

            return new ResponseDto<VerificationStatusResponseDto>
            {
                Data = new VerificationStatusResponseDto { Requests = requests.Adapt<List<VerificationRequestResponseDto>>() },
                Validation = CustomValidation.Successful,
            };
        }

        public async Task<ResponseDto<VerificationStatusResponseDto>> GetMineAsync(
            VerificationSubjectType? subjectType = null,
            CancellationToken cancellationToken = default)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null)
            {
                return new ResponseDto<VerificationStatusResponseDto> { Validation = CustomValidation.Unauthorized };
            }

            var resolvedSubjectType = subjectType ?? ResolveDefaultSubjectType(currentUser);
            var subjectId = ResolveSubjectId(currentUser, resolvedSubjectType);
            if (!subjectId.HasValue)
            {
                return new ResponseDto<VerificationStatusResponseDto> { Validation = CustomValidation.NotFound };
            }

            if (!await this.IsSubjectAccessible(currentUser, resolvedSubjectType, subjectId.Value))
            {
                return new ResponseDto<VerificationStatusResponseDto> { Validation = CustomValidation.Forbidden };
            }

            return new ResponseDto<VerificationStatusResponseDto>
            {
                Data = await this.ComputeSummaryAsync(resolvedSubjectType, subjectId.Value, cancellationToken),
                Validation = CustomValidation.Successful,
            };
        }

        /// <summary>Recomputes a subject's overall verification status from source records — mirrors the shape returned by <see cref="GetMineAsync"/>.</summary>
        private async Task<VerificationStatusResponseDto> ComputeSummaryAsync(
            VerificationSubjectType subjectType,
            int subjectId,
            CancellationToken cancellationToken)
        {
            var requests = await unitOfWork.VerificationRequestRepository.GetAllAsync(
                request => request.SubjectType == subjectType && request.SubjectId == subjectId,
                asNoTracking: true);
            IReadOnlyCollection<EmployerDocumentEntity> employerDocuments = [];
            EmployerProfileEntity? employerProfile = null;
            IReadOnlyCollection<VerificationCheckConfigurationEntity>? checkConfigurations = null;

            if (subjectType == VerificationSubjectType.EmployerCompany)
            {
                employerProfile = await unitOfWork.EmployerProfileRepository.GetAsync(
                    profile => profile.Id == subjectId,
                    asNoTracking: true);
                employerDocuments = await unitOfWork.EmployerDocumentRepository.GetByEmployerAsync(subjectId, cancellationToken);
                checkConfigurations = await verificationCheckConfigurationRepository.GetEnabledBySubjectTypesAsync(
                    [VerificationSubjectType.EmployerCompany],
                    cancellationToken);
            }

            var consents = await unitOfWork.VerificationConsentRepository.GetAllAsync(
                consent => consent.SubjectType == subjectType && consent.SubjectId == subjectId,
                asNoTracking: true);

            return BuildSummaryWithConfigurations(subjectType, subjectId, requests, consents, employerDocuments, employerProfile, checkConfigurations);
        }

        /// <inheritdoc/>
        public async Task<bool> IsSubjectFullyVerifiedAsync(
            VerificationSubjectType subjectType,
            int subjectId,
            CancellationToken cancellationToken = default)
        {
            var summary = await this.ComputeSummaryAsync(subjectType, subjectId, cancellationToken);
            return summary.Status == "Verified";
        }

        public async Task<ResponseDto<VerificationStatusResponseDto>> GetAdminQueueAsync(CancellationToken cancellationToken = default)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null || currentUser.UserType != UserType.Admin)
            {
                return new ResponseDto<VerificationStatusResponseDto> { Validation = CustomValidation.Forbidden };
            }

            var requests = await unitOfWork.VerificationRequestRepository.GetAllAsync(
                x => x.Status == VerificationStatus.Submitted || x.Status == VerificationStatus.UnderReview || x.Status == VerificationStatus.InProgress,
                asNoTracking: true);

            return new ResponseDto<VerificationStatusResponseDto>
            {
                Data = new VerificationStatusResponseDto { Requests = requests.OrderByDescending(x => x.RequestedAt).Adapt<List<VerificationRequestResponseDto>>() },
                Validation = CustomValidation.Successful,
            };
        }

        public async Task<ResponseDto<WorkerVerificationEvidenceDto>> GetWorkerEvidenceForAdminAsync(
            int workerProfileId,
            CancellationToken cancellationToken = default)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null || currentUser.UserType != UserType.Admin)
            {
                return new ResponseDto<WorkerVerificationEvidenceDto> { Validation = CustomValidation.Forbidden };
            }

            var profile = await unitOfWork.ProfileRepository.GetAsync(
                profile => profile.Id == workerProfileId,
                include: query => query
                    .Include(profile => profile.Occupations)
                    .ThenInclude(profileOccupation => profileOccupation.Occupation)
                    .Include(profile => profile.Addresses),
                asNoTracking: true);

            if (profile == null)
            {
                return new ResponseDto<WorkerVerificationEvidenceDto> { Validation = CustomValidation.NotFound };
            }

            var requests = await unitOfWork.VerificationRequestRepository.GetAllAsync(
                request => request.SubjectType == VerificationSubjectType.Worker && request.SubjectId == workerProfileId,
                asNoTracking: true);
            var documents = await unitOfWork.ProfileDocumentRepository.GetAllAsync(
                document => document.ProfileId == workerProfileId,
                asNoTracking: true);
            var certifications = await unitOfWork.WorkerCertificationRepository.GetAllAsync(
                certification => certification.WorkerProfileId == workerProfileId,
                asNoTracking: true);

            return new ResponseDto<WorkerVerificationEvidenceDto>
            {
                Data = MapWorkerEvidence(profile, requests, documents, certifications, maskSensitive: false),
                Validation = CustomValidation.Successful,
            };
        }

        public async Task<ResponseDto<VerificationTransactionHistoryResponseDto>> GetAdminTransactionsAsync(
            int verificationRequestId,
            CancellationToken cancellationToken = default)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null)
            {
                return new ResponseDto<VerificationTransactionHistoryResponseDto> { Validation = CustomValidation.Unauthorized };
            }

            if (currentUser.UserType != UserType.Admin)
            {
                return new ResponseDto<VerificationTransactionHistoryResponseDto> { Validation = CustomValidation.Forbidden };
            }

            var verificationRequest = await unitOfWork.VerificationRequestRepository.GetAsync(
                request => request.Id == verificationRequestId,
                asNoTracking: true);
            if (verificationRequest == null)
            {
                return new ResponseDto<VerificationTransactionHistoryResponseDto> { Validation = CustomValidation.NotFound };
            }

            var providerLogs = await unitOfWork.VerificationProviderLogRepository.GetAllAsync(
                log => log.VerificationRequestId == verificationRequestId,
                asNoTracking: true);
            var auditLogs = await unitOfWork.VerificationAuditLogRepository.GetAllAsync(
                log => log.VerificationRequestId == verificationRequestId,
                asNoTracking: true);

            return new ResponseDto<VerificationTransactionHistoryResponseDto>
            {
                Data = new VerificationTransactionHistoryResponseDto
                {
                    VerificationRequestId = verificationRequestId,
                    ProviderLogs = providerLogs
                        .OrderByDescending(log => log.OccurredAt)
                        .ThenByDescending(log => log.Id)
                        .Select(MapProviderLog)
                        .ToList(),
                    AuditLogs = auditLogs
                        .OrderByDescending(log => log.OccurredAt)
                        .ThenByDescending(log => log.Id)
                        .Select(MapAuditLog)
                        .ToList(),
                },
                Validation = CustomValidation.Successful,
            };
        }

        public async Task<ResponseDto<VerificationRequestResponseDto>> ReviewManualVerificationAsync(
            int verificationRequestId,
            ManualVerificationReviewRequestDto request,
            CancellationToken cancellationToken = default)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null || currentUser.UserType != UserType.Admin)
            {
                return new ResponseDto<VerificationRequestResponseDto> { Validation = CustomValidation.Forbidden };
            }

            var verificationRequest = await unitOfWork.VerificationRequestRepository.GetAsync(x => x.Id == verificationRequestId);
            if (verificationRequest == null)
            {
                return new ResponseDto<VerificationRequestResponseDto> { Validation = CustomValidation.NotFound };
            }

            var isEmployerSubject = verificationRequest.SubjectType is VerificationSubjectType.EmployerIndividual or VerificationSubjectType.EmployerCompany;
            var wasFullyVerified = isEmployerSubject &&
                await this.IsSubjectFullyVerifiedAsync(verificationRequest.SubjectType, verificationRequest.SubjectId, cancellationToken);

            await unitOfWork.ExecuteInTransactionAsync(
                async () =>
            {
                var fromStatus = verificationRequest.Status;
                verificationRequest.Status = request.Decision == VerificationStatus.Verified ? VerificationStatus.Approved : request.Decision;
                verificationRequest.CompletedAt = verificationRequest.Status is VerificationStatus.Approved or VerificationStatus.Rejected or VerificationStatus.Expired
                    ? DateTime.UtcNow
                    : null;
                verificationRequest.SummaryResult = verificationRequest.Status == VerificationStatus.Approved ? "Manual review approved." : request.Notes;
                verificationRequest.FailureReason = verificationRequest.Status == VerificationStatus.Rejected ? request.RejectionReason : null;

                var review = new ManualVerificationReviewEntity
                {
                    VerificationRequestId = verificationRequest.Id,
                    VerificationRequest = verificationRequest,
                    ReviewerUserId = currentUser.Id,
                    ReviewDate = DateTime.UtcNow,
                    Status = verificationRequest.Status,
                    Notes = request.Notes,
                    RejectionReason = verificationRequest.Status == VerificationStatus.Rejected ? request.RejectionReason : null,
                    ExpiryDate = request.ExpiryDate,
                    CreatedUser = currentUser.Id,
                    CreatedDate = DateTime.UtcNow,
                };

                await unitOfWork.ManualVerificationReviewRepository.CreateAsync(review, 0, cancellationToken);
                await auditService.LogAsync(verificationRequest.Id, verificationRequest.SubjectType, verificationRequest.SubjectId, verificationRequest.VerificationType, "ManualReviewUpdated", fromStatus, verificationRequest.Status, currentUser.Id, request.Notes, cancellationToken);
            },
                cancellationToken);

            if (isEmployerSubject && !wasFullyVerified &&
                await this.IsSubjectFullyVerifiedAsync(verificationRequest.SubjectType, verificationRequest.SubjectId, cancellationToken))
            {
                await this.SendEmployerProfileApprovedEmailAsync(verificationRequest.SubjectId, cancellationToken);
            }

            return new ResponseDto<VerificationRequestResponseDto>
            {
                Data = verificationRequest.Adapt<VerificationRequestResponseDto>(),
                Validation = CustomValidation.Successful,
            };
        }

        private async Task SendEmployerProfileApprovedEmailAsync(int employerProfileId, CancellationToken cancellationToken)
        {
            var employerProfile = await unitOfWork.EmployerProfileRepository.GetAsync(
                profile => profile.Id == employerProfileId,
                include: query => query.Include(profile => profile.User),
                asNoTracking: true);
            if (employerProfile == null)
            {
                return;
            }

            var name = employerProfile.EmployerType == EmployerType.Company
                ? employerProfile.CompanyName
                : $"{employerProfile.FirstName} {employerProfile.LastName}".Trim();

            await transactionalEmailService.SendEmployerProfileApprovedAsync(
                employerProfile.User.Email,
                name,
                $"employer-profile-approved-{employerProfile.Id}",
                cancellationToken);
        }

        public async Task<ResponseDto<AdminVerificationOperationResponseDto>> ReconcileAdminVerificationAsync(
            int verificationRequestId,
            CancellationToken cancellationToken = default)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null)
            {
                return new ResponseDto<AdminVerificationOperationResponseDto> { Validation = CustomValidation.Unauthorized };
            }

            if (currentUser.UserType != UserType.Admin)
            {
                return new ResponseDto<AdminVerificationOperationResponseDto> { Validation = CustomValidation.Forbidden };
            }

            var verificationRequest = await unitOfWork.VerificationRequestRepository.GetAsync(request => request.Id == verificationRequestId);
            if (verificationRequest == null)
            {
                return new ResponseDto<AdminVerificationOperationResponseDto> { Validation = CustomValidation.NotFound };
            }

            var fromStatus = verificationRequest.Status;
            var shouldClose = this.ShouldReconcileProcessingRequest(verificationRequest, out var reason);
            if (shouldClose)
            {
                verificationRequest.Status = VerificationStatus.ProviderUnavailable;
                verificationRequest.CompletedAt = DateTime.UtcNow;
                verificationRequest.FailureReason = reason;
                verificationRequest.SummaryResult = reason;
                verificationRequest.UpdatedUser = currentUser.Id;
                verificationRequest.UpdatedDate = DateTime.UtcNow;

                await auditService.LogAsync(
                    verificationRequest.Id,
                    verificationRequest.SubjectType,
                    verificationRequest.SubjectId,
                    verificationRequest.VerificationType,
                    "VerifyNowReconciled",
                    fromStatus,
                    verificationRequest.Status,
                    currentUser.Id,
                    reason,
                    cancellationToken);

                await unitOfWork.Commit(cancellationToken);
            }

            return new ResponseDto<AdminVerificationOperationResponseDto>
            {
                Data = new AdminVerificationOperationResponseDto
                {
                    Action = "Reconcile",
                    StateChanged = shouldClose,
                    Request = verificationRequest.Adapt<VerificationRequestResponseDto>(),
                },
                Validation = CustomValidation.Successful,
            };
        }

        public async Task<ResponseDto<AdminVerificationOperationResponseDto>> RetryAdminVerificationAsync(
            int verificationRequestId,
            AdminVerificationRetryRequestDto request,
            CancellationToken cancellationToken = default)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null)
            {
                return new ResponseDto<AdminVerificationOperationResponseDto> { Validation = CustomValidation.Unauthorized };
            }

            if (currentUser.UserType != UserType.Admin)
            {
                return new ResponseDto<AdminVerificationOperationResponseDto> { Validation = CustomValidation.Forbidden };
            }

            if (string.IsNullOrWhiteSpace(request.Reason))
            {
                return BadRequest<AdminVerificationOperationResponseDto>("An admin reason is required before retrying a paid verification.");
            }

            var verificationRequest = await unitOfWork.VerificationRequestRepository.GetAsync(entity => entity.Id == verificationRequestId);
            if (verificationRequest == null)
            {
                return new ResponseDto<AdminVerificationOperationResponseDto> { Validation = CustomValidation.NotFound };
            }

            var eligibility = ResolveRetryEligibility(verificationRequest);
            if (!eligibility.IsEligible)
            {
                return new ResponseDto<AdminVerificationOperationResponseDto>
                {
                    Data = new AdminVerificationOperationResponseDto
                    {
                        Action = "Retry",
                        StateChanged = false,
                        RetryEligibility = eligibility,
                        Request = verificationRequest.Adapt<VerificationRequestResponseDto>(),
                    },
                    Validation = new ValidationMessage { Code = CustomValidation.BadRequest.Code, Messages = [eligibility.Reason] },
                };
            }

            var fromStatus = verificationRequest.Status;
            verificationRequest.Status = VerificationStatus.Processing;
            verificationRequest.RetryCount += 1;
            verificationRequest.RequestedAt = DateTime.UtcNow;
            verificationRequest.CompletedAt = null;
            verificationRequest.FailureReason = null;
            verificationRequest.SummaryResult = "Admin retry requested for eligible VerifyNow failure.";
            verificationRequest.UpdatedUser = currentUser.Id;
            verificationRequest.UpdatedDate = DateTime.UtcNow;

            await unitOfWork.VerificationProviderLogRepository.CreateAsync(
                new VerificationProviderLogEntity
                {
                    VerificationRequest = verificationRequest,
                    ProviderType = verificationRequest.ProviderType,
                    ProviderReferenceId = verificationRequest.ProviderReferenceId ?? verificationRequest.ProviderTransactionId ?? verificationRequest.ProviderRequestId ?? string.Empty,
                    ProviderRequestId = verificationRequest.ProviderRequestId,
                    ProviderTransactionId = verificationRequest.ProviderTransactionId,
                    Operation = "VerifyNowAdminRetry",
                    HttpStatusCode = verificationRequest.ProviderHttpStatusCode,
                    RemainingCredits = verificationRequest.ProviderRemainingCredits,
                    Summary = $"Admin retry requested. Reason: {request.Reason.Trim()}",
                    FailureReason = verificationRequest.FailureReason,
                    WasSuccessful = false,
                    ActorUserId = currentUser.Id,
                    OccurredAt = DateTime.UtcNow,
                    CreatedUser = currentUser.Id,
                    CreatedDate = DateTime.UtcNow,
                },
                0,
                cancellationToken);

            await auditService.LogAsync(
                verificationRequest.Id,
                verificationRequest.SubjectType,
                verificationRequest.SubjectId,
                verificationRequest.VerificationType,
                "VerifyNowRetryRequested",
                fromStatus,
                verificationRequest.Status,
                currentUser.Id,
                $"RetryCount={verificationRequest.RetryCount}. Reason: {request.Reason.Trim()}",
                cancellationToken);

            await unitOfWork.Commit(cancellationToken);

            return new ResponseDto<AdminVerificationOperationResponseDto>
            {
                Data = new AdminVerificationOperationResponseDto
                {
                    Action = "Retry",
                    StateChanged = true,
                    RetryEligibility = ResolveRetryEligibility(verificationRequest),
                    Request = verificationRequest.Adapt<VerificationRequestResponseDto>(),
                },
                Validation = CustomValidation.Successful,
            };
        }

        public async Task<ResponseDto<AdminVerificationOperationResponseDto>> RestartAdminVerificationAsync(
            int verificationRequestId,
            AdminVerificationRestartRequestDto request,
            CancellationToken cancellationToken = default)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null)
            {
                return new ResponseDto<AdminVerificationOperationResponseDto> { Validation = CustomValidation.Unauthorized };
            }

            if (currentUser.UserType != UserType.Admin)
            {
                return new ResponseDto<AdminVerificationOperationResponseDto> { Validation = CustomValidation.Forbidden };
            }

            if (string.IsNullOrWhiteSpace(request.Reason))
            {
                return BadRequest<AdminVerificationOperationResponseDto>("An admin reason is required before starting a fresh paid verification attempt.");
            }

            if (!request.InputDataChanged && !request.StartFreshPaidAttempt)
            {
                return BadRequest<AdminVerificationOperationResponseDto>("Restart requires changed input data or explicit fresh paid attempt approval.");
            }

            var previousRequest = await unitOfWork.VerificationRequestRepository.GetAsync(entity => entity.Id == verificationRequestId);
            if (previousRequest == null)
            {
                return new ResponseDto<AdminVerificationOperationResponseDto> { Validation = CustomValidation.NotFound };
            }

            var now = DateTime.UtcNow;
            var restartedRequest = new VerificationRequestEntity
            {
                SubjectType = previousRequest.SubjectType,
                SubjectId = previousRequest.SubjectId,
                VerificationType = previousRequest.VerificationType,
                Status = VerificationStatus.Submitted,
                ProviderType = previousRequest.ProviderType,
                CheckType = previousRequest.CheckType,
                ProviderReportType = previousRequest.ProviderReportType,
                ProviderMode = previousRequest.ProviderMode,
                IdempotencyKey = $"{previousRequest.IdempotencyKey}:restart:{Guid.NewGuid():N}",
                RequestJson = previousRequest.RequestJson,
                RetryCount = 0,
                SummaryResult = "Fresh verification attempt created by admin restart.",
                RequestedAt = now,
                CreatedUser = currentUser.Id,
                CreatedDate = now,
                UpdatedUser = currentUser.Id,
                UpdatedDate = now,
            };

            await unitOfWork.VerificationRequestRepository.CreateAsync(restartedRequest, 0, cancellationToken);

            var notes = $"Restarted from VerificationRequestId={previousRequest.Id}. InputDataChanged={request.InputDataChanged}. FreshPaidAttempt={request.StartFreshPaidAttempt}. Reason: {request.Reason.Trim()}";
            await auditService.LogAsync(
                previousRequest.Id,
                previousRequest.SubjectType,
                previousRequest.SubjectId,
                previousRequest.VerificationType,
                "VerifyNowRestartSuperseded",
                previousRequest.Status,
                previousRequest.Status,
                currentUser.Id,
                notes,
                cancellationToken);
            await auditService.LogAsync(
                null,
                restartedRequest.SubjectType,
                restartedRequest.SubjectId,
                restartedRequest.VerificationType,
                "VerifyNowRestartCreated",
                null,
                restartedRequest.Status,
                currentUser.Id,
                notes,
                cancellationToken);

            await unitOfWork.Commit(cancellationToken);

            return new ResponseDto<AdminVerificationOperationResponseDto>
            {
                Data = new AdminVerificationOperationResponseDto
                {
                    Action = "Restart",
                    StateChanged = true,
                    Request = previousRequest.Adapt<VerificationRequestResponseDto>(),
                    NewRequest = restartedRequest.Adapt<VerificationRequestResponseDto>(),
                },
                Validation = CustomValidation.Created,
            };
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<UploadSelfieResponseDto>> UploadSelfieAsync(
            string fileName,
            string contentType,
            long length,
            Stream content,
            CancellationToken cancellationToken = default)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null)
            {
                return new ResponseDto<UploadSelfieResponseDto> { Validation = CustomValidation.Unauthorized };
            }

            var scope = new AttachmentScope("verifications", currentUser.Id, "selfie");
            try
            {
                var attachment = await documentStorageService.StoreAsync(
                    fileName, contentType, length, content, currentUser.Id, scope, cancellationToken);

                await unitOfWork.Commit(cancellationToken);

                var reference = $"attachment:{attachment.Id}";
                var selfieImageDataUrl = await this.CreateDataUrlAsync(attachment, cancellationToken);
                return new ResponseDto<UploadSelfieResponseDto>
                {
                    Data = new UploadSelfieResponseDto
                    {
                        SelfieReference = reference,
                        SelfieImageDataUrl = selfieImageDataUrl,
                    },
                    Validation = CustomValidation.Successful,
                };
            }
            catch (InvalidOperationException ex)
            {
                return new ResponseDto<UploadSelfieResponseDto>
                {
                    Validation = new ValidationMessage { Code = 400, Messages = [ex.Message] },
                };
            }
        }

        private static VerificationCheckRequest CreateProviderRequest(SubjectDetails subject, string consentReference)
        {
            return new VerificationCheckRequest(subject.SubjectReference, subject.FirstName, subject.LastName, subject.IdentityNumber, subject.PassportNumber, consentReference);
        }

        private static WorkerVerificationEvidenceDto MapWorkerEvidence(
            WorkerProfileEntity profile,
            IEnumerable<VerificationRequestEntity> requests,
            IEnumerable<ProfileDocumentEntity> documents,
            IEnumerable<WorkerCertificationEntity> certifications,
            bool maskSensitive)
        {
            var occupationNames = profile.Occupations
                .Where(occupation => occupation.IsActive)
                .Select(occupation => occupation.Occupation.Name)
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Distinct()
                .ToList();
            var address = profile.Addresses
                .Where(address => address.IsActive)
                .OrderBy(address => address.AddressType == AddressType.Home ? 0 : 1)
                .FirstOrDefault();
            var requestList = requests
                .OrderByDescending(request => request.RequestedAt)
                .ThenByDescending(request => request.Id)
                .ToList();
            var latestRequestIds = requestList
                .GroupBy(request => request.CheckType?.ToString() ?? request.VerificationType.ToString())
                .Select(group => group.First().Id)
                .ToHashSet();
            var documentList = documents
                .OrderByDescending(document => document.SubmittedAt)
                .ThenByDescending(document => document.Id)
                .ToList();
            var latestDocumentIds = documentList
                .GroupBy(document => document.DocumentType)
                .Select(group => group.First().Id)
                .ToHashSet();
            var certificationList = certifications
                .OrderByDescending(certification => certification.UploadedAt)
                .ThenByDescending(certification => certification.Id)
                .ToList();
            var latestCertificationIds = certificationList
                .GroupBy(certification => certification.CertificationTypeKey)
                .Select(group => group.First().Id)
                .ToHashSet();

            return new WorkerVerificationEvidenceDto
            {
                WorkerProfileId = profile.Id,
                WorkerName = $"{profile.FirstName} {profile.LastName}".Trim(),
                PrimaryOccupation = occupationNames.FirstOrDefault() ?? string.Empty,
                Occupations = occupationNames,
                Location = address == null ? string.Empty : string.Join(", ", new[] { address.City, address.Province }.Where(part => !string.IsNullOrWhiteSpace(part))),
                WorkerStatus = profile.WorkerStatus.ToString(),
                ProfileStatus = profile.Status.ToString(),
                OverallStatus = ResolveOverallStatus(requestList, documentList, certificationList),
                IdentityNumber = maskSensitive ? MaskReference(profile.IdentityNumber) : profile.IdentityNumber,
                PassportNumber = maskSensitive ? MaskReference(profile.PassportNumber) : profile.PassportNumber,
                IsMasked = maskSensitive,
                Checks = requestList.Select(request => new WorkerVerificationCheckEvidenceDto
                {
                    Id = request.Id,
                    VerificationType = request.VerificationType,
                    CheckType = request.CheckType,
                    Label = GetCheckLabel(request.CheckType, request.VerificationType),
                    Status = ResolveExpiry(request.Status, request.ExpiresAt),
                    ProviderType = request.ProviderType,
                    ProviderReferenceId = maskSensitive ? null : request.ProviderReferenceId,
                    ProviderStatus = request.ProviderStatus,
                    SummaryResult = request.SummaryResult,
                    FailureReason = maskSensitive ? null : request.FailureReason,
                    RetryCount = request.RetryCount,
                    RequestedAt = request.RequestedAt,
                    CompletedAt = request.CompletedAt,
                    VerifiedAt = request.VerifiedAt,
                    ExpiresAt = request.ExpiresAt,
                    IsLatestForCheckType = latestRequestIds.Contains(request.Id),
                    IsManualReview = request.IsManualReview,
                }).ToList(),
                Documents = documentList.Select(document => new WorkerVerificationDocumentEvidenceDto
                {
                    DocumentId = document.Id,
                    DocumentType = document.DocumentType,
                    Label = GetDocumentLabel(document.DocumentType),
                    Status = ResolveExpiry(document.Status, document.ExpiresAt),
                    SubmittedAt = document.SubmittedAt,
                    ReviewedAt = document.ReviewedAt,
                    ExpiresAt = document.ExpiresAt,
                    MaskedDocumentReference = $"DOC-{document.DocumentType.ToString().ToUpperInvariant()}-****-{document.Id:D4}",
                    IsLatestAttempt = latestDocumentIds.Contains(document.Id),
                }).ToList(),
                Certifications = certificationList.Select(certification => new WorkerVerificationCertificationEvidenceDto
                {
                    CertificationId = certification.Id,
                    OccupationSlug = certification.OccupationSlug,
                    CertificationTypeKey = certification.CertificationTypeKey,
                    CertificateName = certification.CertificateName,
                    IssuingAuthority = certification.IssuingAuthority,
                    CertificateNumber = maskSensitive ? MaskReference(certification.CertificateNumber) : certification.CertificateNumber,
                    Status = ResolveCertificationExpiry(certification.Status, certification.ExpiryDate),
                    UploadedAt = certification.UploadedAt,
                    VerifiedAt = certification.VerifiedAt,
                    ExpiryDate = certification.ExpiryDate,
                    IsLatestAttempt = latestCertificationIds.Contains(certification.Id),
                }).ToList(),
            };
        }

        private static string ResolveOverallStatus(
            IReadOnlyCollection<VerificationRequestEntity> requests,
            IReadOnlyCollection<ProfileDocumentEntity> documents,
            IReadOnlyCollection<WorkerCertificationEntity> certifications)
        {
            if (requests.Any(request => ResolveExpiry(request.Status, request.ExpiresAt) == VerificationStatus.Approved) ||
                documents.Any(document => ResolveExpiry(document.Status, document.ExpiresAt) == VerificationStatus.Approved) ||
                certifications.Any(certification => ResolveCertificationExpiry(certification.Status, certification.ExpiryDate) == CertificationVerificationStatus.Verified))
            {
                return "Verified evidence available";
            }

            if (requests.Any(request => request.Status is VerificationStatus.Failed or VerificationStatus.Rejected) ||
                documents.Any(document => document.Status == VerificationStatus.Rejected) ||
                certifications.Any(certification => certification.Status == CertificationVerificationStatus.Rejected))
            {
                return "Action required";
            }

            if (requests.Any() || documents.Any() || certifications.Any())
            {
                return "In review";
            }

            return "No verification evidence";
        }

        private static VerificationStatus ResolveExpiry(VerificationStatus status, DateTime? expiresAt)
        {
            return expiresAt.HasValue && expiresAt.Value <= DateTime.UtcNow && status != VerificationStatus.Rejected
                ? VerificationStatus.Expired
                : status;
        }

        private static CertificationVerificationStatus ResolveCertificationExpiry(CertificationVerificationStatus status, DateTime? expiresAt)
        {
            return expiresAt.HasValue && expiresAt.Value <= DateTime.UtcNow && status != CertificationVerificationStatus.Rejected
                ? CertificationVerificationStatus.Expired
                : status;
        }

        private static string GetCheckLabel(VerificationCheckType? checkType, VerificationType verificationType)
        {
            return checkType switch
            {
                VerificationCheckType.SAID => "SA ID verified against Home Affairs",
                VerificationCheckType.AliveDeathStatus => "Alive/death status checked",
                VerificationCheckType.FaceMatch => "Selfie face match",
                VerificationCheckType.CriminalCheck => "Criminal record check",
                VerificationCheckType.AmlPepScreening => "AML and PEP screening",
                VerificationCheckType.QualificationCheck => "Qualification verification",
                VerificationCheckType.BankAccountVerification => "Bank account verification",
                VerificationCheckType.Licence => "Driver licence verification",
                _ => verificationType.ToString(),
            };
        }

        private static string GetDocumentLabel(DocumentType documentType)
        {
            return documentType.ToString()
                .Replace("PoliceClearance", "Police clearance")
                .Replace("ProofOfAddress", "Proof of address")
                .Replace("DriverLicense", "Driver's licence");
        }

        private static string? MaskReference(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            var trimmed = value.Trim();
            return trimmed.Length <= 4 ? "****" : $"****{trimmed[^4..]}";
        }

        private static bool IsSubjectAccessibleSync(ApplicationUserEntity user, VerificationSubjectType subjectType, int subjectId)
        {
            return subjectType switch
            {
                VerificationSubjectType.Worker => user.UserType == UserType.Worker && user.Profile?.Id == subjectId,
                VerificationSubjectType.EmployerIndividual or VerificationSubjectType.EmployerCompany =>
                    user.UserType == UserType.Employer && user.EmployerProfile?.Id == subjectId,
                _ => false,
            };
        }

        private static VerificationSubjectType ResolveDefaultSubjectType(ApplicationUserEntity user)
        {
            if (user.UserType == UserType.Worker)
            {
                return VerificationSubjectType.Worker;
            }

            if (user.UserType == UserType.Employer && user.EmployerProfile?.EmployerType == EmployerType.Individual)
            {
                return VerificationSubjectType.EmployerIndividual;
            }

            return VerificationSubjectType.EmployerCompany;
        }

        private static int? ResolveSubjectId(ApplicationUserEntity user, VerificationSubjectType subjectType)
        {
            return subjectType switch
            {
                VerificationSubjectType.Worker => user.Profile?.Id,
                VerificationSubjectType.EmployerIndividual or VerificationSubjectType.EmployerCompany => user.EmployerProfile?.Id,
                _ => null,
            };
        }

        private static VerificationStatusResponseDto BuildSummaryWithConfigurations(
            VerificationSubjectType subjectType,
            int subjectId,
            IReadOnlyCollection<VerificationRequestEntity> requests,
            IReadOnlyCollection<VerificationConsentEntity> consents,
            IReadOnlyCollection<EmployerDocumentEntity>? employerDocuments = null,
            EmployerProfileEntity? employerProfile = null,
            IReadOnlyCollection<VerificationCheckConfigurationEntity>? checkConfigurations = null)
        {
            return subjectType == VerificationSubjectType.EmployerCompany
                ? BuildEmployerCompanySummary(subjectType, subjectId, requests, consents, employerDocuments ?? [], employerProfile, checkConfigurations ?? DefaultEmployerCompanyConfigurations())
                : BuildIdentitySummary(subjectType, subjectId, requests, consents);
        }

        private static VerificationStatusResponseDto BuildSummary(
            VerificationSubjectType subjectType,
            int subjectId,
            IReadOnlyCollection<VerificationRequestEntity> requests,
            IReadOnlyCollection<VerificationConsentEntity> consents,
            IReadOnlyCollection<EmployerDocumentEntity>? employerDocuments,
            EmployerProfileEntity? employerProfile)
        {
            return BuildSummaryWithConfigurations(subjectType, subjectId, requests, consents, employerDocuments, employerProfile, DefaultEmployerCompanyConfigurations());
        }

        private static VerificationStatusResponseDto BuildIdentitySummary(
            VerificationSubjectType subjectType,
            int subjectId,
            IReadOnlyCollection<VerificationRequestEntity> requests,
            IReadOnlyCollection<VerificationConsentEntity> consents)
        {
            var saId = LatestForCheck(requests, VerificationCheckType.SAID);
            var aliveDeath = LatestForCheck(requests, VerificationCheckType.AliveDeathStatus);
            var faceMatch = LatestForCheck(requests, VerificationCheckType.FaceMatch);
            var identityStatus = LatestIdentityStatus(requests);
            var consentRequired = consents.Count == 0;
            var requirements = new List<VerificationRequirementResponseDto>
            {
                Requirement("sa-id", "SA ID", saId),
                Requirement("alive-death", "Alive/death status", aliveDeath),
                Requirement("face-match", "Selfie face match", faceMatch),
            };
            var completedCount = requirements.Count(requirement => requirement.IsCompleted);
            var overallStatus = consentRequired
                ? "ConsentRequired"
                : completedCount == requirements.Count
                    ? "Verified"
                    : identityStatus;

            return new VerificationStatusResponseDto
            {
                SubjectType = subjectType,
                SubjectId = subjectId,
                Status = overallStatus,
                IdentityStatus = identityStatus,
                SaIdStatus = StatusName(saId),
                AliveDeathStatus = StatusName(aliveDeath),
                FaceMatchStatus = StatusName(faceMatch),
                SelfieStatus = StatusName(faceMatch),
                ConsentRequired = consentRequired,
                ProgressPercent = (int)Math.Round(completedCount / (double)requirements.Count * 100),
                NextAction = ResolveNextAction(consentRequired, requirements),
                RejectionReason = requirements.Select(requirement => requirement.RejectionReason).FirstOrDefault(reason => !string.IsNullOrWhiteSpace(reason)),
                UpdatedAt = requests.OrderByDescending(request => request.CompletedAt ?? request.VerifiedAt ?? request.RequestedAt).FirstOrDefault()?.RequestedAt,
                Requirements = requirements,
                MissingDocuments = requirements.Where(requirement => requirement.IsMissing).ToList(),
                Checks =
                [
                    Check("sa-id", "SA ID", saId),
                    Check("alive-death", "Alive/death status", aliveDeath),
                    Check("face-match", "Selfie face match", faceMatch),
                ],
                Requests = requests.OrderByDescending(request => request.RequestedAt).Adapt<List<VerificationRequestResponseDto>>(),
            };
        }

        private static VerificationStatusResponseDto BuildEmployerCompanySummary(
            VerificationSubjectType subjectType,
            int subjectId,
            IReadOnlyCollection<VerificationRequestEntity> requests,
            IReadOnlyCollection<VerificationConsentEntity> consents,
            IReadOnlyCollection<EmployerDocumentEntity> employerDocuments,
            EmployerProfileEntity? employerProfile,
            IReadOnlyCollection<VerificationCheckConfigurationEntity> checkConfigurations)
        {
            var enabledConfigs = checkConfigurations
                .Where(config => config.IsEnabled)
                .OrderBy(config => config.DisplayOrder)
                .ToList();
            var companyCipc = LatestForCheck(requests, VerificationCheckType.CipcCompanyMatch, VerificationType.Business);
            var companyDocumentStatus = LatestEmployerDocumentStatus(employerDocuments);
            var consentRequired = consents.All(consent => consent.VerificationType is not (VerificationType.Identity or VerificationType.Business));
            var requirements = new List<VerificationRequirementResponseDto>();
            var companyCipcConfig = enabledConfigs.FirstOrDefault(config =>
                config.SubjectType == VerificationSubjectType.EmployerCompany &&
                config.CheckType == VerificationCheckType.CipcCompanyMatch);
            if (companyCipcConfig != null)
            {
                var requirement = CompanyCipcRequirement(companyCipc, employerProfile, companyDocumentStatus);
                ApplyConfig(requirement, companyCipcConfig);
                requirements.Add(requirement);
            }

            var companyDocumentConfig = enabledConfigs.FirstOrDefault(config =>
                config.SubjectType == VerificationSubjectType.EmployerCompany &&
                config.CheckType == VerificationCheckType.ManualDocumentReview);
            if (companyDocumentConfig != null)
            {
                var requirement = DocumentRequirement("company-document", companyDocumentConfig.DisplayLabel, companyDocumentStatus, employerDocuments);
                ApplyConfig(requirement, companyDocumentConfig);
                requirements.Add(requirement);
            }

            var requiredRequirements = requirements.Where(requirement => requirement.IsMandatory).ToList();
            var completedCount = requiredRequirements.Count(requirement => requirement.IsCompleted);
            var companyStatus = ResolveRequirementSetStatus(requiredRequirements.Count == 0 ? requirements : requiredRequirements);
            var overallStatus = consentRequired
                ? "ConsentRequired"
                : requiredRequirements.Count > 0 && completedCount == requiredRequirements.Count
                    ? "Verified"
                    : companyStatus;

            return new VerificationStatusResponseDto
            {
                SubjectType = subjectType,
                SubjectId = subjectId,
                Status = overallStatus,
                CompanyStatus = companyStatus,
                CompanyCipcStatus = IsEnabled(enabledConfigs, VerificationSubjectType.EmployerCompany, VerificationCheckType.CipcCompanyMatch) ? StatusName(companyCipc) : "Disabled",
                CompanyDocumentStatus = IsEnabled(enabledConfigs, VerificationSubjectType.EmployerCompany, VerificationCheckType.ManualDocumentReview) ? companyDocumentStatus : "Disabled",
                ConsentRequired = consentRequired,
                ProgressPercent = CalculateProgressPercent(requirements),
                NextAction = ResolveCompanyNextAction(consentRequired, requirements),
                RejectionReason = requirements.Select(requirement => requirement.RejectionReason).FirstOrDefault(reason => !string.IsNullOrWhiteSpace(reason)),
                UpdatedAt = requests.OrderByDescending(request => request.CompletedAt ?? request.VerifiedAt ?? request.RequestedAt).FirstOrDefault()?.RequestedAt
                    ?? employerDocuments.OrderByDescending(document => document.ReviewedAt ?? document.UploadedAt).FirstOrDefault()?.UploadedAt,
                Requirements = requirements,
                MissingDocuments = requirements.Where(requirement => requirement.IsMissing).ToList(),
                Checks = BuildCompanyChecks(enabledConfigs, companyCipc, companyDocumentStatus, employerDocuments),
                Requests = requests.OrderByDescending(request => request.RequestedAt).Adapt<List<VerificationRequestResponseDto>>(),
            };
        }

        private static VerificationRequestEntity? LatestForCheck(IEnumerable<VerificationRequestEntity> requests, VerificationCheckType checkType, VerificationType? verificationType = VerificationType.Identity)
        {
            return requests
                .Where(request => (!verificationType.HasValue || request.VerificationType == verificationType.Value) && request.CheckType == checkType)
                .OrderByDescending(request => request.CompletedAt ?? request.VerifiedAt ?? request.RequestedAt)
                .ThenByDescending(request => request.Id)
                .FirstOrDefault();
        }

        private static string LatestIdentityStatus(IEnumerable<VerificationRequestEntity> requests)
        {
            var latest = requests
                .Where(request => request.VerificationType == VerificationType.Identity)
                .OrderByDescending(request => request.CompletedAt ?? request.VerifiedAt ?? request.RequestedAt)
                .ThenByDescending(request => request.Id)
                .FirstOrDefault();

            return StatusName(latest);
        }

        private static VerificationRequirementResponseDto Requirement(
            string code,
            string name,
            VerificationRequestEntity? request,
            string? actionHref = "/employer/verification",
            string? actionLabel = "Complete verification",
            string? actionMethod = null,
            string? actionEndpoint = null,
            Dictionary<string, object?>? actionPayload = null,
            bool isMandatory = true)
        {
            var status = StatusName(request);
            return Requirement(code, name, status, request?.FailureReason, actionHref, actionLabel, actionMethod, actionEndpoint, actionPayload, isMandatory);
        }

        private static VerificationRequirementResponseDto Requirement(
            string code,
            string name,
            string status,
            string? rejectionReason,
            string? actionHref = "/employer/verification",
            string? actionLabel = "Complete verification",
            string? actionMethod = null,
            string? actionEndpoint = null,
            Dictionary<string, object?>? actionPayload = null,
            bool isMandatory = true)
        {
            var completed = IsCompletedStatus(status);
            return new VerificationRequirementResponseDto
            {
                Code = code,
                Name = name,
                IsMandatory = isMandatory,
                Status = status,
                IsCompleted = completed,
                IsMissing = isMandatory && !completed,
                ActionHref = actionHref,
                ActionLabel = actionLabel,
                ActionMethod = actionMethod,
                ActionEndpoint = actionEndpoint,
                ActionPayload = actionPayload,
                RejectionReason = rejectionReason,
            };
        }

        private static VerificationRequirementResponseDto? CreateCompanyRequirement(
            VerificationCheckConfigurationEntity config,
            VerificationRequestEntity? companyCipc,
            string companyDocumentStatus,
            IReadOnlyCollection<EmployerDocumentEntity> employerDocuments,
            EmployerProfileEntity? employerProfile)
        {
            if (config.SubjectType == VerificationSubjectType.EmployerCompany &&
                config.CheckType == VerificationCheckType.CipcCompanyMatch)
            {
                var requirement = CompanyCipcRequirement(companyCipc, employerProfile, companyDocumentStatus);
                ApplyConfig(requirement, config);
                return requirement;
            }

            if (config.SubjectType == VerificationSubjectType.EmployerCompany &&
                config.CheckType == VerificationCheckType.ManualDocumentReview)
            {
                var requirement = DocumentRequirement("company-document", config.DisplayLabel, companyDocumentStatus, employerDocuments);
                ApplyConfig(requirement, config);
                return requirement;
            }

            return null;
        }

        private static void ApplyConfig(VerificationRequirementResponseDto requirement, VerificationCheckConfigurationEntity config)
        {
            requirement.Name = config.DisplayLabel;
            requirement.IsMandatory = config.IsRequired;
            requirement.IsMissing = config.IsRequired && !requirement.IsCompleted;
        }

        private static List<VerificationCheckSummaryResponseDto> BuildCompanyChecks(
            IReadOnlyCollection<VerificationCheckConfigurationEntity> configs,
            VerificationRequestEntity? companyCipc,
            string companyDocumentStatus,
            IReadOnlyCollection<EmployerDocumentEntity> employerDocuments)
        {
            return configs
                .Select(config =>
                {
                    if (config.SubjectType == VerificationSubjectType.EmployerCompany &&
                        config.CheckType == VerificationCheckType.CipcCompanyMatch)
                    {
                        return Check("company-cipc", config.DisplayLabel, companyCipc);
                    }

                    if (config.SubjectType == VerificationSubjectType.EmployerCompany &&
                        config.CheckType == VerificationCheckType.ManualDocumentReview)
                    {
                        return Check("company-document", config.DisplayLabel, companyDocumentStatus, LatestEmployerDocumentMessage(employerDocuments));
                    }

                    return null;
                })
                .Where(check => check != null)
                .Cast<VerificationCheckSummaryResponseDto>()
                .ToList();
        }

        private static bool IsEnabled(
            IReadOnlyCollection<VerificationCheckConfigurationEntity> configs,
            VerificationSubjectType subjectType,
            VerificationCheckType checkType)
        {
            return configs.Any(config => config.SubjectType == subjectType && config.CheckType == checkType && config.IsEnabled);
        }

        private static VerificationRequirementResponseDto CompanyCipcRequirement(
            VerificationRequestEntity? request,
            EmployerProfileEntity? employerProfile,
            string companyDocumentStatus)
        {
            var status = StatusName(request);
            if (!HasCompleteCompanyVerificationProfile(employerProfile) && !IsCompletedStatus(status))
            {
                return Requirement("company-cipc", "CIPC company match", status, request?.FailureReason, "/employer/profile", "Update company profile");
            }

            if (ShouldExposeProviderAction(status, companyDocumentStatus) && employerProfile != null)
            {
                return Requirement(
                    "company-cipc",
                    "CIPC company match",
                    status,
                    request?.FailureReason,
                    null,
                    "Run CIPC check",
                    "POST",
                    "/verifications/verifynow/company",
                    new Dictionary<string, object?>
                    {
                        ["employerProfileId"] = employerProfile.Id,
                        ["registrationNumber"] = employerProfile.RegistrationNumber,
                        ["vatNumber"] = string.IsNullOrWhiteSpace(employerProfile.VatNumber) ? null : employerProfile.VatNumber,
                        ["solePropIdNumber"] = null,
                    });
            }

            return Requirement("company-cipc", "CIPC company match", status, request?.FailureReason, null, null);
        }

        private static VerificationRequirementResponseDto DocumentRequirement(
            string code,
            string name,
            string status,
            IReadOnlyCollection<EmployerDocumentEntity> employerDocuments)
        {
            var latestRejectedDocument = employerDocuments
                .Where(document => ResolveExpiry(document.Status, document.ExpiresAt) == VerificationStatus.Rejected)
                .OrderByDescending(document => document.ReviewedAt ?? document.UploadedAt)
                .FirstOrDefault();

            var actionHref = ResolveCompanyDocumentActionHref(status);
            var actionLabel = ResolveCompanyDocumentActionLabel(status);
            return Requirement(code, name, status, latestRejectedDocument?.RejectionReason, actionHref, actionLabel);
        }

        private static VerificationCheckSummaryResponseDto Check(string key, string label, VerificationRequestEntity? request)
        {
            return new VerificationCheckSummaryResponseDto
            {
                Key = key,
                Label = label,
                Status = StatusName(request),
                Message = request?.SummaryResult ?? request?.FailureReason,
            };
        }

        private static VerificationCheckSummaryResponseDto Check(string key, string label, string status, string? message = null)
        {
            return new VerificationCheckSummaryResponseDto
            {
                Key = key,
                Label = label,
                Status = status,
                Message = message,
            };
        }

        private static string ResolveNextAction(bool consentRequired, IEnumerable<VerificationRequirementResponseDto> requirements)
        {
            if (consentRequired)
            {
                return "Capture verification consent.";
            }

            return requirements.Any(requirement => requirement.IsMissing)
                ? "Complete individual identity verification before viewing workers."
                : "Verification complete.";
        }

        private static string ResolveCompanyNextAction(bool consentRequired, IEnumerable<VerificationRequirementResponseDto> requirements)
        {
            if (consentRequired)
            {
                return "Capture company verification consent.";
            }

            var requirementList = requirements.ToList();
            var next = requirementList.FirstOrDefault(requirement => requirement.IsMissing && requirement.ActionHref == "/employer/profile")
                ?? requirementList.FirstOrDefault(requirement => requirement.IsMissing && !string.IsNullOrWhiteSpace(requirement.ActionEndpoint))
                ?? requirementList.FirstOrDefault(requirement => requirement.Code == "company-document" && requirement.IsMissing)
                ?? requirementList.FirstOrDefault(requirement => requirement.IsMissing);

            return next?.Code switch
            {
                "company-cipc" when next.ActionHref == "/employer/profile" => "Update company profile details before CIPC verification can run.",
                "company-cipc" => "Run the company CIPC verification.",
                "company-document" when next.ActionLabel == "Upload documents" => "Upload required company documents.",
                "company-document" when next.ActionLabel == "Re-upload documents" => "Re-upload rejected company documents.",
                "company-document" => "Company documents are under review.",
                _ => "Company verification complete.",
            };
        }

        private static int CalculateProgressPercent(IReadOnlyCollection<VerificationRequirementResponseDto> requirements)
        {
            var required = requirements.Where(requirement => requirement.IsMandatory).ToList();
            var progressRequirements = required.Count > 0 ? required : requirements.ToList();
            if (progressRequirements.Count == 0)
            {
                return 0;
            }

            var progress = progressRequirements.Sum(requirement =>
                requirement.IsCompleted
                    ? 1.0
                    : IsInReviewStatus(requirement.Status)
                        ? 0.5
                        : 0.0);

            return (int)Math.Round(progress / progressRequirements.Count * 100);
        }

        private static string? ResolveCompanyDocumentActionHref(string status)
        {
            return status.Equals("NotStarted", StringComparison.OrdinalIgnoreCase) ||
                IsFailedStatus(status)
                ? "/employer/documents"
                : null;
        }

        private static string? ResolveCompanyDocumentActionLabel(string status)
        {
            if (status.Equals("NotStarted", StringComparison.OrdinalIgnoreCase))
            {
                return "Upload documents";
            }

            return IsFailedStatus(status) ? "Re-upload documents" : null;
        }

        private static bool ShouldExposeProviderAction(string status, string companyDocumentStatus)
        {
            return IsDocumentSubmittedForProviderChecks(companyDocumentStatus) &&
                (status.Equals("NotStarted", StringComparison.OrdinalIgnoreCase) ||
                    IsFailedStatus(status) ||
                    status.Equals(VerificationStatus.ProviderUnavailable.ToString(), StringComparison.OrdinalIgnoreCase));
        }

        private static bool IsDocumentSubmittedForProviderChecks(string status)
        {
            return IsCompletedStatus(status) || IsInReviewStatus(status);
        }

        private static bool HasCompleteCompanyVerificationProfile(EmployerProfileEntity? employerProfile)
        {
            if (employerProfile == null)
            {
                return false;
            }

            var hasStructuredAddress =
                !string.IsNullOrWhiteSpace(employerProfile.AddressLine1) &&
                !string.IsNullOrWhiteSpace(employerProfile.City) &&
                !string.IsNullOrWhiteSpace(employerProfile.Province) &&
                !string.IsNullOrWhiteSpace(employerProfile.PostalCode);

            return !string.IsNullOrWhiteSpace(employerProfile.CompanyName) &&
                !string.IsNullOrWhiteSpace(employerProfile.RegistrationNumber) &&
                !string.IsNullOrWhiteSpace(employerProfile.CompanyEmail) &&
                !string.IsNullOrWhiteSpace(employerProfile.CompanyPhone) &&
                (hasStructuredAddress || !string.IsNullOrWhiteSpace(employerProfile.CompanyAddress));
        }

        private static string ResolveRequirementSetStatus(IReadOnlyCollection<VerificationRequirementResponseDto> requirements)
        {
            var statuses = requirements.Select(requirement => requirement.Status).ToList();
            if (statuses.Count == 0 || statuses.All(status => status == "NotStarted"))
            {
                return "NotStarted";
            }

            if (statuses.Any(IsFailedStatus))
            {
                return statuses.First(IsFailedStatus);
            }

            if (statuses.All(IsCompletedStatus))
            {
                return "Verified";
            }

            return statuses.FirstOrDefault(IsPendingStatus) ?? "InProgress";
        }

        private static bool IsApproved(VerificationRequestEntity? request)
        {
            return request != null &&
                (!request.ExpiresAt.HasValue || request.ExpiresAt.Value > DateTime.UtcNow) &&
                request.Status is VerificationStatus.Approved or VerificationStatus.Verified;
        }

        private static bool IsCompletedStatus(string status)
        {
            return status.Equals(VerificationStatus.Approved.ToString(), StringComparison.OrdinalIgnoreCase) ||
                status.Equals(VerificationStatus.Verified.ToString(), StringComparison.OrdinalIgnoreCase) ||
                status.Equals("Verified", StringComparison.OrdinalIgnoreCase);
        }

        private static string AggregateStatus(IEnumerable<VerificationRequestEntity?> requests, params string[] statuses)
        {
            var statusNames = requests.Select(StatusName)
                .Concat(statuses.Where(status => !string.IsNullOrWhiteSpace(status)))
                .Where(status => status != "NotStarted")
                .ToList();

            if (statusNames.Count == 0)
            {
                return "NotStarted";
            }

            if (statusNames.Any(IsFailedStatus))
            {
                return statusNames.First(IsFailedStatus);
            }

            if (statusNames.Any(IsPendingStatus))
            {
                return statusNames.First(IsPendingStatus);
            }

            return statusNames.All(IsCompletedStatus) ? "Verified" : statusNames.First();
        }

        private static string AggregateRequiredStatus(IReadOnlyCollection<VerificationRequestEntity?> requests)
        {
            if (requests.Count == 0 || requests.All(request => request == null))
            {
                return "NotStarted";
            }

            var statusNames = requests.Select(StatusName).ToList();
            if (statusNames.Any(IsFailedStatus))
            {
                return statusNames.First(IsFailedStatus);
            }

            if (statusNames.All(IsCompletedStatus))
            {
                return "Verified";
            }

            return statusNames.FirstOrDefault(IsPendingStatus) ?? "NotStarted";
        }

        private static bool IsFailedStatus(string status)
        {
            return status.Equals(VerificationStatus.Rejected.ToString(), StringComparison.OrdinalIgnoreCase) ||
                status.Equals(VerificationStatus.Failed.ToString(), StringComparison.OrdinalIgnoreCase) ||
                status.Equals(VerificationStatus.Expired.ToString(), StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsPendingStatus(string status)
        {
            return status.Equals(VerificationStatus.Processing.ToString(), StringComparison.OrdinalIgnoreCase) ||
                status.Equals(VerificationStatus.InProgress.ToString(), StringComparison.OrdinalIgnoreCase) ||
                status.Equals(VerificationStatus.Submitted.ToString(), StringComparison.OrdinalIgnoreCase) ||
                status.Equals(VerificationStatus.UnderReview.ToString(), StringComparison.OrdinalIgnoreCase) ||
                status.Equals(VerificationStatus.RequiresManualReview.ToString(), StringComparison.OrdinalIgnoreCase) ||
                status.Equals(VerificationStatus.ProviderUnavailable.ToString(), StringComparison.OrdinalIgnoreCase) ||
                status.Equals(VerificationStatus.RequiresResubmission.ToString(), StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsInReviewStatus(string status)
        {
            return status.Equals(VerificationStatus.Submitted.ToString(), StringComparison.OrdinalIgnoreCase) ||
                status.Equals(VerificationStatus.UnderReview.ToString(), StringComparison.OrdinalIgnoreCase) ||
                status.Equals(VerificationStatus.InReview.ToString(), StringComparison.OrdinalIgnoreCase) ||
                status.Equals(VerificationStatus.InProgress.ToString(), StringComparison.OrdinalIgnoreCase) ||
                status.Equals(VerificationStatus.Processing.ToString(), StringComparison.OrdinalIgnoreCase) ||
                status.Equals(VerificationStatus.RequiresManualReview.ToString(), StringComparison.OrdinalIgnoreCase);
        }

        private static string LatestEmployerDocumentStatus(IReadOnlyCollection<EmployerDocumentEntity> employerDocuments)
        {
            if (employerDocuments.Count == 0)
            {
                return "NotStarted";
            }

            var latestByType = employerDocuments
                .GroupBy(document => document.DocumentType)
                .Select(group => group
                    .OrderByDescending(document => document.ReviewedAt ?? document.UploadedAt)
                    .ThenByDescending(document => document.Id)
                    .First())
                .Select(document => ResolveExpiry(document.Status, document.ExpiresAt).ToString())
                .ToList();

            return latestByType.All(IsCompletedStatus)
                ? "Verified"
                : AggregateStatus([], latestByType.ToArray());
        }

        private static string? LatestEmployerDocumentMessage(IReadOnlyCollection<EmployerDocumentEntity> employerDocuments)
        {
            return employerDocuments
                .OrderByDescending(document => document.ReviewedAt ?? document.UploadedAt)
                .FirstOrDefault(document => !string.IsNullOrWhiteSpace(document.RejectionReason))
                ?.RejectionReason;
        }

        private static string? LatestFailureReason(params VerificationRequestEntity?[] requests)
        {
            return requests
                .Where(request => request != null)
                .OrderByDescending(request => request!.CompletedAt ?? request.VerifiedAt ?? request.RequestedAt)
                .Select(request => request!.FailureReason ?? request.SummaryResult)
                .FirstOrDefault(reason => !string.IsNullOrWhiteSpace(reason));
        }

        private static List<VerificationCheckConfigurationEntity> DefaultEmployerCompanyConfigurations()
        {
            return
            [
                DefaultConfig(VerificationSubjectType.EmployerCompany, VerificationCheckType.CipcCompanyMatch, VerificationProviderType.VerifyNow, "cipc_company_match", "CIPC company match", 1, true),
                DefaultConfig(VerificationSubjectType.EmployerCompany, VerificationCheckType.ManualDocumentReview, VerificationProviderType.Manual, "company_document", "Company documents", 2, false),
            ];
        }

        private static VerificationCheckConfigurationEntity DefaultConfig(
            VerificationSubjectType subjectType,
            VerificationCheckType checkType,
            VerificationProviderType providerType,
            string providerReportType,
            string displayLabel,
            int displayOrder,
            bool requiresDocuments)
        {
            return new VerificationCheckConfigurationEntity
            {
                SubjectType = subjectType,
                CheckType = checkType,
                ProviderType = providerType,
                ProviderReportType = providerReportType,
                DisplayLabel = displayLabel,
                IsEnabled = true,
                IsRequired = true,
                DisplayOrder = displayOrder,
                FreshnessDays = 30,
                MaxRetries = 3,
                CooldownSeconds = 60,
                RequiresCompanyDocumentsSubmitted = requiresDocuments,
                IsBillable = providerType != VerificationProviderType.Manual,
                CreatedUser = "Vettly",
                CreatedDate = DateTime.UtcNow,
            };
        }

        private static string StatusName(VerificationRequestEntity? request)
        {
            if (request == null)
            {
                return "NotStarted";
            }

            return request.ExpiresAt.HasValue && request.ExpiresAt.Value <= DateTime.UtcNow
                ? VerificationStatus.Expired.ToString()
                : request.Status.ToString();
        }

        private static VerificationProviderLogResponseDto MapProviderLog(VerificationProviderLogEntity log)
        {
            return new VerificationProviderLogResponseDto
            {
                Id = log.Id,
                ProviderType = log.ProviderType,
                Operation = log.Operation,
                HttpStatusCode = log.HttpStatusCode,
                ProviderReferenceId = log.ProviderReferenceId,
                ProviderRequestId = log.ProviderRequestId,
                ProviderTransactionId = log.ProviderTransactionId,
                RemainingCredits = log.RemainingCredits,
                WasSuccessful = log.WasSuccessful,
                Summary = log.Summary,
                FailureReason = log.FailureReason,
                ActorUserId = log.ActorUserId,
                OccurredAt = log.OccurredAt,
            };
        }

        private static VerificationAuditLogResponseDto MapAuditLog(VerificationAuditLogEntity log)
        {
            return new VerificationAuditLogResponseDto
            {
                Id = log.Id,
                SubjectType = log.SubjectType,
                SubjectId = log.SubjectId,
                VerificationType = log.VerificationType,
                Action = log.Action,
                FromStatus = log.FromStatus,
                ToStatus = log.ToStatus,
                ActorUserId = log.ActorUserId,
                Notes = log.Notes,
                OccurredAt = log.OccurredAt,
            };
        }

        private static VerificationRetryEligibilityDto ResolveRetryEligibility(VerificationRequestEntity request)
        {
            var isTransientFailure =
                request.Status == VerificationStatus.Failed &&
                (request.ProviderHttpStatusCode is 0 or 429 or >= 500 ||
                    string.Equals(request.ProviderStatus, "TemporaryProviderFailure", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(request.ProviderStatus, "TooManyRequests", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(request.ProviderStatus, "InternalServerError", StringComparison.OrdinalIgnoreCase));

            var isEligible = request.Status == VerificationStatus.ProviderUnavailable || isTransientFailure;
            return new VerificationRetryEligibilityDto
            {
                IsEligible = isEligible,
                Reason = isEligible
                    ? "Verification request is explicitly eligible for paid retry."
                    : "Only ProviderUnavailable or transient Failed VerifyNow requests can be retried.",
                Status = request.Status,
                ProviderHttpStatusCode = request.ProviderHttpStatusCode,
                ProviderStatus = request.ProviderStatus,
                RetryCount = request.RetryCount,
            };
        }

        private static ResponseDto<T> BadRequest<T>(string message)
        {
            return new ResponseDto<T>
            {
                Validation = new ValidationMessage
                {
                    Code = CustomValidation.BadRequest.Code,
                    Messages = [message],
                },
            };
        }

        private async Task<VerificationCheckEntity> RunIdentityCheck(VerificationRequestEntity verificationRequest, SubjectDetails subject, string consentReference, string userId, CancellationToken cancellationToken)
        {
            var provider = identityProviders.FirstOrDefault(provider => provider.ProviderName.Equals("SmileId", StringComparison.OrdinalIgnoreCase));
            if (provider == null)
            {
                return await this.CreatePendingProviderCheck(verificationRequest, VerificationType.Identity, "No identity provider is configured.", userId, cancellationToken);
            }

            var result = await provider.VerifyIdentityAsync(CreateProviderRequest(subject, consentReference), cancellationToken);
            return await this.CreateProviderResultCheck(verificationRequest, VerificationType.Identity, VerificationProviderType.SmileId, result, userId, cancellationToken);
        }

        private async Task RunAmlCheck(VerificationRequestEntity verificationRequest, SubjectDetails subject, string consentReference, string userId, CancellationToken cancellationToken)
        {
            var provider = amlProviders.FirstOrDefault(provider => provider.ProviderName.Equals("SmileId", StringComparison.OrdinalIgnoreCase));
            if (provider == null)
            {
                await this.CreatePendingProviderCheck(verificationRequest, VerificationType.AML, "No AML provider is configured.", userId, cancellationToken);
                return;
            }

            var result = await provider.RunAmlScreeningAsync(CreateProviderRequest(subject, consentReference), cancellationToken);
            await this.CreateProviderResultCheck(verificationRequest, VerificationType.AML, VerificationProviderType.SmileId, result, userId, cancellationToken);
        }

        private async Task<VerificationCheckEntity> CreateProviderResultCheck(VerificationRequestEntity verificationRequest, VerificationType type, VerificationProviderType providerType, VerificationCheckResult result, string userId, CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;
            var check = new VerificationCheckEntity
            {
                VerificationRequest = verificationRequest,
                VerificationType = type,
                Status = result.IsPass ? VerificationStatus.Approved : VerificationStatus.Rejected,
                ProviderType = providerType,
                ProviderReferenceId = result.ProviderReference,
                SummaryResult = result.IsPass ? "Provider check passed." : result.Notes,
                FailureReason = result.FailureReason,
                StartedAt = now,
                CompletedAt = now,
                CreatedUser = userId,
                CreatedDate = now,
            };

            await unitOfWork.VerificationCheckRepository.CreateAsync(check, 0, cancellationToken);
            await unitOfWork.VerificationProviderLogRepository.CreateAsync(
                new VerificationProviderLogEntity
                {
                    VerificationRequest = verificationRequest,
                    ProviderType = providerType,
                    ProviderReferenceId = result.ProviderReference,
                    Operation = type.ToString(),
                    Summary = result.Notes ?? (result.IsPass ? "Provider check passed." : "Provider check failed."),
                    FailureReason = result.FailureReason,
                    WasSuccessful = result.IsPass,
                    ActorUserId = userId,
                    CreatedUser = userId,
                    CreatedDate = now,
                },
                0,
                cancellationToken);

            return check;
        }

        private async Task<VerificationCheckEntity> CreatePendingProviderCheck(VerificationRequestEntity verificationRequest, VerificationType type, string summary, string userId, CancellationToken cancellationToken)
        {
            var check = new VerificationCheckEntity
            {
                VerificationRequest = verificationRequest,
                VerificationType = type,
                Status = VerificationStatus.InProgress,
                ProviderType = VerificationProviderType.SmileId,
                SummaryResult = summary,
                StartedAt = DateTime.UtcNow,
                CreatedUser = userId,
                CreatedDate = DateTime.UtcNow,
            };

            await unitOfWork.VerificationCheckRepository.CreateAsync(check, 0, cancellationToken);
            return check;
        }

        private async Task<SubjectDetails?> GetSubjectDetails(VerificationSubjectType subjectType, int subjectId)
        {
            return subjectType switch
            {
                VerificationSubjectType.Worker => await this.GetWorkerSubject(subjectId),
                VerificationSubjectType.EmployerIndividual or VerificationSubjectType.EmployerCompany => await this.GetEmployerSubject(subjectId),
                _ => null,
            };
        }

        private async Task<SubjectDetails?> GetWorkerSubject(int profileId)
        {
            var profile = await unitOfWork.ProfileRepository.GetAsync(x => x.Id == profileId, asNoTracking: true);
            return profile == null
                ? null
                : new SubjectDetails(profile.Id.ToString(), profile.FirstName, profile.LastName, profile.IdentityNumber, profile.PassportNumber);
        }

        private async Task<SubjectDetails?> GetEmployerSubject(int employerProfileId)
        {
            var profile = await unitOfWork.EmployerProfileRepository.GetAsync(x => x.Id == employerProfileId, asNoTracking: true);
            return profile == null
                ? null
                : new SubjectDetails(profile.Id.ToString(), profile.FirstName, profile.LastName, profile.IdentityNumber, null);
        }

        private async Task<bool> IsSubjectAccessible(ApplicationUserEntity user, VerificationSubjectType subjectType, int subjectId)
        {
            if (user.UserType == UserType.Admin)
            {
                return true;
            }

            if (IsSubjectAccessibleSync(user, subjectType, subjectId))
            {
                return true;
            }

            return subjectType == VerificationSubjectType.Vehicle &&
                   user.UserType == UserType.Employer &&
                   await unitOfWork.VehicleRepository.GetAsync(x => x.Id == subjectId && x.EmployerProfileId == user.EmployerProfile!.Id, asNoTracking: true) != null;
        }

        private bool ShouldReconcileProcessingRequest(VerificationRequestEntity request, out string reason)
        {
            reason = string.Empty;
            if (request.Status != VerificationStatus.Processing)
            {
                return false;
            }

            if (string.Equals(request.ProviderStatus, "TooManyRequests", StringComparison.OrdinalIgnoreCase))
            {
                reason = "VerifyNow request was rate-limited and cannot be polled.";
                return true;
            }

            if (string.IsNullOrWhiteSpace(request.ProviderRequestId) &&
                string.IsNullOrWhiteSpace(request.ProviderTransactionId))
            {
                reason = "VerifyNow request has no provider identifiers and cannot be polled.";
                return true;
            }

            var staleThreshold = TimeSpan.FromMinutes(Math.Max(1, this.verifyNowSettings.StaleProcessingMinutes));
            if (request.RequestedAt <= DateTime.UtcNow.Subtract(staleThreshold))
            {
                reason = $"VerifyNow request exceeded the configured stale processing threshold of {staleThreshold.TotalMinutes:0} minutes.";
                return true;
            }

            return false;
        }

        private async Task<string> CreateDataUrlAsync(AttachmentsEntity attachment, CancellationToken cancellationToken)
        {
            await using var storedContent = await documentStorageService.OpenAsync(attachment, cancellationToken);
            using var memoryStream = new MemoryStream();
            await storedContent.CopyToAsync(memoryStream, cancellationToken);
            return $"data:{attachment.Type};base64,{Convert.ToBase64String(memoryStream.ToArray())}";
        }

        private record SubjectDetails(string SubjectReference, string FirstName, string LastName, string IdentityNumber, string? PassportNumber);
    }
}
