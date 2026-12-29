// <copyright file="AdminCertificationService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Mapster;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Provides admin-facing certification review operations and pending queue retrieval.
    /// </summary>
    internal class AdminCertificationService(
        ILogger<AdminCertificationService> logger,
        IUnitOfWork unitOfWork,
        IDemandScoreService demandScoreService,
        ITransactionalEmailService transactionalEmailService,
        IBlobStorageService blobStorageService,
        IDocumentStorageService documentStorageService) : IAdminCertificationService
    {
        /// <inheritdoc/>
        public async Task<ResponseDto<List<AdminCertificationQueueItemResponseDto>>> GetPendingAsync(
            int page,
            int pageSize,
            string? status = null)
        {
            var statusFilter = ResolveCertificationStatus(status);
            var paidWorkerProfileIds = (await unitOfWork.PaymentRepository.GetAllAsync(
                    payment => payment.PaymentType == PaymentType.WorkerActivation &&
                               payment.Status == PaymentStatus.Completed &&
                               payment.WorkerProfileId.HasValue,
                    asNoTracking: true))
                .Select(payment => payment.WorkerProfileId!.Value)
                .ToHashSet();

            var all = await unitOfWork.WorkerCertificationRepository.GetAllAsync(
                c => c.IsActive &&
                    (statusFilter == null || statusFilter.Contains(c.Status)),
                include: q => q
                    .Include(c => c.WorkerProfile)
                    .Include(c => c.Attachment),
                asNoTracking: true);

            var latestAttemptIds = GetLatestCertificationAttemptIds(all);
            var active = all
                .Where(c => latestAttemptIds.Contains(c.Id))
                .Where(c => statusFilter != null || c.Status is CertificationVerificationStatus.Uploaded or CertificationVerificationStatus.UnderReview);

            var paged = active
                .Where(c => paidWorkerProfileIds.Contains(c.WorkerProfileId))
                .Where(c => c.WorkerProfile.WorkerStatus >= WorkerStatus.PendingVerification)
                .OrderBy(c => c.UploadedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var certTypeKeys = paged.Select(c => c.CertificationTypeKey).Distinct().ToList();
            var certTypeNames = (await unitOfWork.CertificationTypes.GetAllAsync(
                    ct => certTypeKeys.Contains(ct.Code) && ct.IsActive,
                    asNoTracking: true))
                .ToDictionary(ct => ct.Code, ct => ct.Name, StringComparer.OrdinalIgnoreCase);

            var result = new List<AdminCertificationQueueItemResponseDto>();
            foreach (var c in paged)
            {
                result.Add(new AdminCertificationQueueItemResponseDto
                {
                    CertificationId = c.Id,
                    WorkerProfileId = c.WorkerProfileId,
                    WorkerFullName = $"{c.WorkerProfile.FirstName} {c.WorkerProfile.LastName}",
                    OccupationSlug = c.OccupationSlug,
                    CertificationTypeKey = c.CertificationTypeKey,
                    CertificationName = certTypeNames.TryGetValue(c.CertificationTypeKey, out var typeName) ? typeName : c.CertificateName,
                    CertificateNumber = c.CertificateNumber,
                    IssuingAuthority = c.IssuingAuthority,
                    IssueDate = c.IssueDate?.ToString("yyyy-MM-dd"),
                    ExpiryDate = c.ExpiryDate?.ToString("yyyy-MM-dd"),
                    Status = c.Status.ToString(),
                    FileName = c.Attachment.FileName,
                    FileSize = c.Attachment.Size,
                    UploadedAt = c.UploadedAt.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                    FileUrl = await this.CreateFileUrl(c.Attachment),
                    ContentType = c.Attachment.Type,
                    IsAccountActive = c.WorkerProfile.WorkerStatus == WorkerStatus.Verified && c.WorkerProfile.IsVisible,
                    IsLatestAttempt = latestAttemptIds.Contains(c.Id),
                    ReplacementRequired = latestAttemptIds.Contains(c.Id) && c.Status is (CertificationVerificationStatus.Rejected or CertificationVerificationStatus.Expired),
                });
            }

            return new ResponseDto<List<AdminCertificationQueueItemResponseDto>>
            {
                Data = result,
                Validation = CustomValidation.Successful,
            };
        }

        /// <inheritdoc/>
        /// <remarks>The admin identity is resolved from the ambient HTTP context.</remarks>
        /// <param name="certificationId">The ID of the worker certification to review.</param>
        /// <param name="request">The review decision and optional notes.</param>
        /// <returns>An empty success object, or not-found if the certification does not exist.</returns>
        public async Task<ResponseDto<object>> ReviewAsync(
            int certificationId,
            AdminCertificationReviewRequestDto request)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null)
            {
                return new ResponseDto<object> { Validation = CustomValidation.Unauthorized };
            }

            var adminUserId = currentUser.Id;
            var cert = await unitOfWork.WorkerCertificationRepository.GetByIdAsync(certificationId);

            if (cert is null || !cert.IsActive)
            {
                return new ResponseDto<object> { Validation = CustomValidation.NotFound };
            }

            var toStatus = ResolveReviewDecision(request.Decision);
            if (toStatus == CertificationVerificationStatus.Rejected &&
                string.IsNullOrWhiteSpace(request.RejectionReason) &&
                string.IsNullOrWhiteSpace(request.Notes))
            {
                return BadRequest("A rejection reason is required when rejecting a certification.");
            }

            if (toStatus == CertificationVerificationStatus.Expired && string.IsNullOrWhiteSpace(request.Notes))
            {
                return BadRequest("An expiry note is required when marking a certification as expired.");
            }

            var reviewNote = ResolveReviewNote(request, toStatus);
            var reviewedAt = DateTime.UtcNow;

            var auditEntry = new CertificationVerificationEntity
            {
                WorkerCertificationId = certificationId,
                ReviewedByAdminUserId = adminUserId,
                FromStatus = cert.Status,
                ToStatus = toStatus,
                ReviewNotes = reviewNote,
                ReviewedDate = reviewedAt,
                WorkerCertification = cert,
                CreatedUser = adminUserId,
                CreatedDate = reviewedAt,
            };

            await unitOfWork.CertificationVerifications.CreateAsync(auditEntry, 0);

            cert.Status = toStatus;
            cert.VerifiedAt = toStatus == CertificationVerificationStatus.Verified ? DateTime.UtcNow : null;
            cert.VerifiedByAdminId = toStatus == CertificationVerificationStatus.Verified ? adminUserId : null;
            cert.VerificationNotes = reviewNote;

            if (toStatus == CertificationVerificationStatus.Verified)
            {
                var allWorkerCerts = await unitOfWork.WorkerCertificationRepository.GetAllAsync(
                    c => c.IsActive && c.WorkerProfileId == cert.WorkerProfileId);

                if (allWorkerCerts.Any() && allWorkerCerts.All(c => c.Status == CertificationVerificationStatus.Verified))
                {
                    var profile = await unitOfWork.ProfileRepository.GetAsync(s => s.Id == cert.WorkerProfileId);
                    if (profile is not null
                        && profile.WorkerStatus != WorkerStatus.Verified
                        && profile.WorkerStatus != WorkerStatus.Suspended)
                    {
                        profile.WorkerStatus = WorkerStatus.PendingVerification;
                    }
                }
            }

            await unitOfWork.Commit();

            if (toStatus is CertificationVerificationStatus.Rejected or CertificationVerificationStatus.Expired)
            {
                await this.SendCertificationActionRequiredEmail(cert, toStatus, reviewNote, reviewedAt);
            }

            try
            {
                await demandScoreService.RecalculateWorkerProfileAsync(cert.WorkerProfileId);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Demand score recalculation failed after certification review for profile {ProfileId}.", cert.WorkerProfileId);
            }

            return new ResponseDto<object> { Data = new { }, Validation = CustomValidation.Successful };
        }

        /// <summary>
        /// Maps a free-text status string to the corresponding <see cref="CertificationVerificationStatus"/> values used in repository queries.
        /// </summary>
        /// <param name="status">The human-readable status string (e.g., "pending", "approved").</param>
        /// <returns>An array of matching statuses, or <c>null</c> to retrieve all statuses.</returns>
        private static CertificationVerificationStatus[]? ResolveCertificationStatus(string? status)
        {
            if (string.IsNullOrWhiteSpace(status) || status.Equals("all", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            return status.Trim().ToLowerInvariant() switch
            {
                "pending" or "uploaded" => [CertificationVerificationStatus.Uploaded],
                "inreview" or "under review" or "underreview" => [CertificationVerificationStatus.UnderReview],
                "approved" or "verified" => [CertificationVerificationStatus.Verified],
                "rejected" => [CertificationVerificationStatus.Rejected],
                "expired" => [CertificationVerificationStatus.Expired],
                _ => null,
            };
        }

        private static CertificationVerificationStatus ResolveReviewDecision(string decision)
        {
            return decision.Trim() switch
            {
                "UnderReview" => CertificationVerificationStatus.UnderReview,
                "Approved" or "Verified" => CertificationVerificationStatus.Verified,
                "Rejected" => CertificationVerificationStatus.Rejected,
                "Expired" => CertificationVerificationStatus.Expired,
                _ => throw new ArgumentOutOfRangeException(nameof(decision), decision, "Unsupported certification review decision."),
            };
        }

        private static string ResolveReviewNote(AdminCertificationReviewRequestDto request, CertificationVerificationStatus status)
        {
            var note = status == CertificationVerificationStatus.Rejected
                ? request.RejectionReason ?? request.Notes
                : request.Notes;

            return note ?? string.Empty;
        }

        private static HashSet<int> GetLatestCertificationAttemptIds(IEnumerable<WorkerCertificationEntity> certifications)
        {
            return certifications
                .Where(certification => certification.IsActive)
                .GroupBy(certification => new
                {
                    certification.WorkerProfileId,
                    certification.OccupationSlug,
                    certification.CertificationTypeKey,
                })
                .Select(group => group
                    .OrderByDescending(certification => certification.UploadedAt)
                    .ThenByDescending(certification => certification.Id)
                    .First().Id)
                .ToHashSet();
        }

        private async Task<string> CreateFileUrl(AttachmentsEntity attachment)
        {
            if (attachment.StorageProvider == StorageProvider.Azure)
            {
                if (string.IsNullOrEmpty(attachment.BlobName) || attachment.UploadStatus != UploadStatus.Uploaded)
                {
                    return string.Empty;
                }

                var sas = await blobStorageService.GenerateDownloadSasAsync(attachment.BlobName);
                return sas.DownloadUri.ToString();
            }

            if (!string.IsNullOrWhiteSpace(attachment.Base64))
            {
                return $"data:{attachment.Type};base64,{attachment.Base64}";
            }

            await using var stream = await documentStorageService.OpenAsync(attachment);
            using var memoryStream = new MemoryStream();
            await stream.CopyToAsync(memoryStream);
            return $"data:{attachment.Type};base64,{Convert.ToBase64String(memoryStream.ToArray())}";
        }

        private static ResponseDto<object> BadRequest(string message)
        {
            return new ResponseDto<object>
            {
                Validation = new ValidationMessage
                {
                    Code = CustomValidation.BadRequest.Code,
                    Messages = [message],
                },
            };
        }

        private async Task SendCertificationActionRequiredEmail(
            WorkerCertificationEntity certification,
            CertificationVerificationStatus status,
            string note,
            DateTime reviewedAt)
        {
            var workerName = $"{certification.WorkerProfile.FirstName} {certification.WorkerProfile.LastName}".Trim();
            var idempotencyKey = $"certification-review-{certification.Id}-{status}-{reviewedAt:O}";

            await transactionalEmailService.SendWorkerCertificationActionRequiredAsync(
                certification.WorkerProfile.User.Email,
                workerName,
                certification.CertificateName,
                status,
                note,
                idempotencyKey);
        }
    }
}
