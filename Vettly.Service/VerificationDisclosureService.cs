// <copyright file="VerificationDisclosureService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vettly.Dto;
using Vettly.Dto.Response;
using Vettly.Entities;
using Vettly.Enums;
using Vettly.Interface.Common;
using Vettly.Interface.Services;
using Vettly.Utilities;

internal class VerificationDisclosureService(
    ILogger<VerificationDisclosureService> logger,
    IUnitOfWork unitOfWork,
    IRepositoryBase<VerificationDisclosureEntity> disclosureRepository,
    IRepositoryBase<SensitiveDataAccessLogEntity> accessLogRepository) : IVerificationDisclosureService
{
    private const string DisclosureType = "WorkerDocumentVerificationSummary";
    private const string EvidenceDisclosureType = "WorkerVerificationEvidence";
    private const string EmployerDisclosureConsentType = "EmployerDisclosure";

    private const string EmployerViewPurpose = "Employer viewing worker document verification summary";
    private const string EmployerEvidencePurpose = "Employer viewing worker verification evidence";

    public async Task<ResponseDto<List<EmployerWorkerDocumentSummaryDto>>> GetEmployerWorkerDocumentSummariesAsync(
        int workerProfileId,
        string ipAddress,
        string userAgent,
        CancellationToken cancellationToken = default)
    {
        var purpose = EmployerViewPurpose;
        try
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            var workerProfile = await unitOfWork.ProfileRepository.GetAsync(
                profile => profile.Id == workerProfileId,
                asNoTracking: true);
            var targetUserId = workerProfile?.UserId;

            if (currentUser == null || currentUser.UserType != UserType.Employer)
            {
                await this.LogAttempt(currentUser?.Id ?? string.Empty, targetUserId, workerProfileId, purpose, ipAddress, userAgent, false, "Only authenticated employers can view worker verification summaries.", cancellationToken);
                return new ResponseDto<List<EmployerWorkerDocumentSummaryDto>> { Validation = CustomValidation.Unauthorized };
            }

            if (workerProfile == null)
            {
                await this.LogAttempt(currentUser.Id, null, workerProfileId, purpose, ipAddress, userAgent, false, "Worker profile was not found.", cancellationToken);
                return new ResponseDto<List<EmployerWorkerDocumentSummaryDto>> { Validation = CustomValidation.NotFound };
            }

            var employerProfile = await unitOfWork.EmployerProfileRepository.GetAsync(
                profile => profile.UserId == currentUser.Id && profile.IsActive,
                asNoTracking: true);
            if (employerProfile == null)
            {
                await this.LogAttempt(currentUser.Id, targetUserId, workerProfileId, purpose, ipAddress, userAgent, false, "Employer profile was not found.", cancellationToken);
                return new ResponseDto<List<EmployerWorkerDocumentSummaryDto>> { Validation = CustomValidation.Forbidden };
            }

            var hasContext = await this.HasDisclosureContext(currentUser.Id, employerProfile.Id, workerProfileId, cancellationToken);
            if (!hasContext)
            {
                await this.LogAttempt(currentUser.Id, targetUserId, workerProfileId, purpose, ipAddress, userAgent, false, "Employer has no active unlock, hire request, or engagement context for this worker.", cancellationToken);
                return new ResponseDto<List<EmployerWorkerDocumentSummaryDto>> { Validation = CustomValidation.Forbidden };
            }

            var consents = await unitOfWork.VerificationConsentRepository.GetAllAsync(
                consent =>
                    consent.SubjectType == VerificationSubjectType.Worker &&
                    consent.SubjectId == workerProfileId &&
                    consent.ConsentType == EmployerDisclosureConsentType,
                asNoTracking: true);
            var latestConsent = consents.OrderByDescending(consent => consent.ConsentDate).FirstOrDefault();

            var documents = await unitOfWork.ProfileDocumentRepository.GetAllAsync(
                document => document.ProfileId == workerProfileId,
                include: query => query.Include(document => document.Reviews),
                asNoTracking: true);

            var latestAttemptIds = GetLatestDocumentAttemptIds(documents);
            var summaries = documents
                .OrderByDescending(document => document.SubmittedAt)
                .Select(document => MapSummary(document, latestAttemptIds.Contains(document.Id)))
                .ToList();

            var now = DateTime.UtcNow;
            await disclosureRepository.CreateAsync(
                new VerificationDisclosureEntity
                {
                    WorkerProfileId = workerProfileId,
                    EmployerUserId = currentUser.Id,
                    DisclosureType = DisclosureType,
                    Purpose = NormalizePurpose(purpose),
                    WorkerConsented = latestConsent != null,
                    ConsentedAt = latestConsent?.ConsentDate,
                    DisclosedAt = now,
                    ExpiresAt = now.AddDays(30),
                    DisclosedByUserId = currentUser.Id,
                    IsActive = true,
                    CreatedUser = currentUser.Id,
                    CreatedDate = now,
                },
                0,
                cancellationToken);

            await this.AddAccessLog(currentUser.Id, targetUserId, workerProfileId, purpose, ipAddress, userAgent, true, null, now, cancellationToken);
            await unitOfWork.Commit(cancellationToken);

            return new ResponseDto<List<EmployerWorkerDocumentSummaryDto>>
            {
                Data = summaries,
                Validation = CustomValidation.Successful,
            };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while disclosing worker document summaries for profile {WorkerProfileId}.", workerProfileId);
            return new ResponseDto<List<EmployerWorkerDocumentSummaryDto>> { Validation = CustomValidation.InternalServerError };
        }
    }

    public async Task<ResponseDto<WorkerVerificationEvidenceDto>> GetEmployerWorkerVerificationEvidenceAsync(
        int workerProfileId,
        string ipAddress,
        string userAgent,
        CancellationToken cancellationToken = default)
    {
        var purpose = EmployerEvidencePurpose;
        try
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            var workerProfile = await unitOfWork.ProfileRepository.GetAsync(
                profile => profile.Id == workerProfileId,
                include: query => query
                    .Include(profile => profile.Occupations)
                    .ThenInclude(profileOccupation => profileOccupation.Occupation)
                    .Include(profile => profile.Addresses),
                asNoTracking: true);
            var targetUserId = workerProfile?.UserId;

            if (currentUser == null || currentUser.UserType != UserType.Employer)
            {
                await this.LogAttempt(currentUser?.Id ?? string.Empty, targetUserId, workerProfileId, purpose, ipAddress, userAgent, false, "Only authenticated employers can view worker verification evidence.", cancellationToken);
                return new ResponseDto<WorkerVerificationEvidenceDto> { Validation = CustomValidation.Unauthorized };
            }

            if (workerProfile == null)
            {
                await this.LogAttempt(currentUser.Id, null, workerProfileId, purpose, ipAddress, userAgent, false, "Worker profile was not found.", cancellationToken);
                return new ResponseDto<WorkerVerificationEvidenceDto> { Validation = CustomValidation.NotFound };
            }

            var employerProfile = await unitOfWork.EmployerProfileRepository.GetAsync(
                profile => profile.UserId == currentUser.Id && profile.IsActive,
                asNoTracking: true);
            if (employerProfile == null)
            {
                await this.LogAttempt(currentUser.Id, targetUserId, workerProfileId, purpose, ipAddress, userAgent, false, "Employer profile was not found.", cancellationToken);
                return new ResponseDto<WorkerVerificationEvidenceDto> { Validation = CustomValidation.Forbidden };
            }

            var hasContext = await this.HasDisclosureContext(currentUser.Id, employerProfile.Id, workerProfileId, cancellationToken);
            if (!hasContext)
            {
                await this.LogAttempt(currentUser.Id, targetUserId, workerProfileId, purpose, ipAddress, userAgent, false, "Employer has no active unlock, hire request, or engagement context for this worker.", cancellationToken);
                return new ResponseDto<WorkerVerificationEvidenceDto> { Validation = CustomValidation.Forbidden };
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
            var consents = await unitOfWork.VerificationConsentRepository.GetAllAsync(
                consent =>
                    consent.SubjectType == VerificationSubjectType.Worker &&
                    consent.SubjectId == workerProfileId &&
                    consent.ConsentType == EmployerDisclosureConsentType,
                asNoTracking: true);
            var latestConsent = consents.OrderByDescending(consent => consent.ConsentDate).FirstOrDefault();
            var now = DateTime.UtcNow;

            await disclosureRepository.CreateAsync(
                new VerificationDisclosureEntity
                {
                    WorkerProfileId = workerProfileId,
                    EmployerUserId = currentUser.Id,
                    DisclosureType = EvidenceDisclosureType,
                    Purpose = NormalizePurpose(purpose),
                    WorkerConsented = latestConsent != null,
                    ConsentedAt = latestConsent?.ConsentDate,
                    DisclosedAt = now,
                    ExpiresAt = now.AddDays(30),
                    DisclosedByUserId = currentUser.Id,
                    IsActive = true,
                    CreatedUser = currentUser.Id,
                    CreatedDate = now,
                },
                0,
                cancellationToken);

            await this.AddAccessLog(currentUser.Id, targetUserId, workerProfileId, purpose, ipAddress, userAgent, true, null, now, cancellationToken);
            await unitOfWork.Commit(cancellationToken);

            return new ResponseDto<WorkerVerificationEvidenceDto>
            {
                Data = MapWorkerEvidence(workerProfile, requests, documents, certifications),
                Validation = CustomValidation.Successful,
            };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while disclosing worker verification evidence for profile {WorkerProfileId}.", workerProfileId);
            return new ResponseDto<WorkerVerificationEvidenceDto> { Validation = CustomValidation.InternalServerError };
        }
    }

    private static EmployerWorkerDocumentSummaryDto MapSummary(ProfileDocumentEntity document, bool isLatestAttempt)
    {
        var status = ResolveExpiry(document.Status, document.ExpiresAt);
        return new EmployerWorkerDocumentSummaryDto
        {
            DocumentId = document.Id,
            DocumentType = document.DocumentType,
            VerificationStatus = status,
            VerifiedAt = status == VerificationStatus.Approved ? document.ReviewedAt : null,
            ExpiresAt = document.ExpiresAt,
            MaskedDocumentReference = $"DOC-{document.DocumentType.ToString().ToUpperInvariant()}-****-{document.Id:D4}",
            IsLatestAttempt = isLatestAttempt,
        };
    }

    private static HashSet<int> GetLatestDocumentAttemptIds(IEnumerable<ProfileDocumentEntity> documents)
    {
        return documents
            .GroupBy(document => document.DocumentType)
            .Select(group => group.OrderByDescending(document => document.SubmittedAt).ThenByDescending(document => document.Id).First().Id)
            .ToHashSet();
    }

    private static VerificationStatus ResolveExpiry(VerificationStatus status, DateTime? expiresAt)
    {
        return expiresAt.HasValue && expiresAt.Value <= DateTime.UtcNow && status != VerificationStatus.Rejected
            ? VerificationStatus.Expired
            : status;
    }

    private static string NormalizePurpose(string purpose)
    {
        return string.IsNullOrWhiteSpace(purpose)
            ? "Employer viewing worker verification summary"
            : purpose.Trim();
    }

    private static WorkerVerificationEvidenceDto MapWorkerEvidence(
        WorkerProfileEntity profile,
        IEnumerable<VerificationRequestEntity> requests,
        IEnumerable<ProfileDocumentEntity> documents,
        IEnumerable<WorkerCertificationEntity> certifications)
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
            IdentityNumber = MaskReference(profile.IdentityNumber),
            PassportNumber = MaskReference(profile.PassportNumber),
            IsMasked = true,
            Checks = requestList.Select(request => new WorkerVerificationCheckEvidenceDto
            {
                Id = request.Id,
                VerificationType = request.VerificationType,
                CheckType = request.CheckType,
                Label = GetCheckLabel(request.CheckType, request.VerificationType),
                Status = ResolveExpiry(request.Status, request.ExpiresAt),
                ProviderType = request.ProviderType,
                ProviderReferenceId = null,
                ProviderStatus = request.ProviderStatus,
                SummaryResult = request.SummaryResult,
                FailureReason = null,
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
                CertificateNumber = MaskReference(certification.CertificateNumber),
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

    private async Task<bool> HasDisclosureContext(string employerUserId, int employerProfileId, int workerProfileId, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var hasUnlock = await unitOfWork.ProfileUnlockRepository.GetAsync(
            unlock => unlock.CreatedUser == employerUserId &&
                unlock.ProfileId == workerProfileId &&
                unlock.IsActive &&
                unlock.ExpiresAt > now,
            asNoTracking: true) != null;
        if (hasUnlock)
        {
            return true;
        }

        var hasHireRequest = await unitOfWork.HireRequestRepository.GetAsync(
            request => request.EmployerProfileId == employerProfileId &&
                request.WorkerProfileId == workerProfileId &&
                request.IsActive &&
                (request.Status == HireRequestStatus.Submitted ||
                 request.Status == HireRequestStatus.Accepted ||
                 request.Status == HireRequestStatus.HiringStarted),
            asNoTracking: true) != null;
        if (hasHireRequest)
        {
            return true;
        }

        return await unitOfWork.HireContractRepository.GetAsync(
            contract => contract.EmployerProfileId == employerProfileId &&
                contract.WorkerProfileId == workerProfileId &&
                contract.IsActive &&
                contract.Status == HireContractStatus.Active,
            asNoTracking: true) != null;
    }

    private async Task LogAttempt(
        string userId,
        string? targetUserId,
        int workerProfileId,
        string purpose,
        string ipAddress,
        string userAgent,
        bool allowed,
        string? denialReason,
        CancellationToken cancellationToken)
    {
        await this.AddAccessLog(userId, targetUserId, workerProfileId, purpose, ipAddress, userAgent, allowed, denialReason, DateTime.UtcNow, cancellationToken);
        await unitOfWork.Commit(cancellationToken);
    }

    private async Task AddAccessLog(
        string userId,
        string? targetUserId,
        int workerProfileId,
        string purpose,
        string ipAddress,
        string userAgent,
        bool allowed,
        string? denialReason,
        DateTime now,
        CancellationToken cancellationToken)
    {
        await accessLogRepository.CreateAsync(
            new SensitiveDataAccessLogEntity
            {
                UserId = userId,
                TargetUserId = targetUserId,
                WorkerProfileId = workerProfileId,
                EntityType = "WorkerProfile",
                EntityId = workerProfileId.ToString(),
                AccessType = DisclosureType,
                Purpose = NormalizePurpose(purpose),
                IpAddress = ipAddress,
                UserAgent = userAgent,
                WasAllowed = allowed,
                DenialReason = denialReason,
                IsActive = true,
                CreatedUser = string.IsNullOrWhiteSpace(userId) ? "anonymous" : userId,
                CreatedDate = now,
            },
            0,
            cancellationToken);
    }
}
