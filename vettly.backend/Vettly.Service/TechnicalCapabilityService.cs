// <copyright file="TechnicalCapabilityService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using System.Text.Json;
    using Microsoft.Extensions.Logging;
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Services;
    using Vettly.Service.Storage;
    using Vettly.Utilities;

    /// <summary>
    /// Handles technical capability profiles and occupation-specific certification documents for workers.
    /// </summary>
    internal class TechnicalCapabilityService(
        IUnitOfWork unitOfWork,
        IDocumentStorageService documentStorageService,
        IBlobStorageService blobStorageService,
        ILogger<TechnicalCapabilityService> logger) : ITechnicalCapabilityService
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
        };

        /// <inheritdoc/>
        public async Task<ResponseDto<TechCapabilityProfileResponseDto>> GetCapabilityProfileAsync(
            CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null)
                {
                    return new ResponseDto<TechCapabilityProfileResponseDto> { Validation = CustomValidation.Unauthorized };
                }

                var profile = await this.GetWorkerProfileAsync(currentUser.Id, cancellationToken);
                if (profile is null)
                {
                    return new ResponseDto<TechCapabilityProfileResponseDto> { Validation = CustomValidation.NotFound };
                }

                var capabilityProfiles = await unitOfWork.WorkerCapabilityRepository
                    .GetAllByWorkerAsync(profile.Id, cancellationToken);

                var certifications = await unitOfWork.WorkerCertificationRepository
                    .GetByWorkerAsync(profile.Id, cancellationToken);

                // Auto-expire certifications whose expiry date has passed
                var now = DateTime.UtcNow;
                var toExpire = certifications
                    .Where(c => c.ExpiryDate.HasValue
                                && c.ExpiryDate.Value < now
                                && c.Status != CertificationVerificationStatus.Expired)
                    .ToList();

                if (toExpire.Count > 0)
                {
                    foreach (var cert in toExpire)
                    {
                        cert.Status = CertificationVerificationStatus.Expired;
                        cert.UpdatedDate = now;
                    }

                    await unitOfWork.Commit(cancellationToken);
                }

                var profileDict = capabilityProfiles.ToDictionary(
                    p => p.OccupationSlug,
                    MapProfileToResponse);

                var latestAttemptIds = GetLatestCertificationAttemptIds(certifications);
                var certDtos = certifications
                    .OrderByDescending(c => c.UploadedAt)
                    .Select(c => MapCertificationToResponse(c, now, latestAttemptIds.Contains(c.Id)))
                    .ToList();

                return new ResponseDto<TechCapabilityProfileResponseDto>
                {
                    Data = new TechCapabilityProfileResponseDto
                    {
                        WorkerProfileId = profile.Id,
                        Profiles = profileDict,
                        Certifications = certDtos,
                    },
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error loading capability profile for authenticated worker.");
                return new ResponseDto<TechCapabilityProfileResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<WorkerCapabilityProfileResponseDto>> SaveCapabilityProfileAsync(
            string slug,
            SaveCapabilityProfileRequestDto request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                request.OccupationSlug = slug;
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null)
                {
                    return new ResponseDto<WorkerCapabilityProfileResponseDto> { Validation = CustomValidation.Unauthorized };
                }

                var profile = await this.GetWorkerProfileAsync(currentUser.Id, cancellationToken);
                if (profile is null)
                {
                    return new ResponseDto<WorkerCapabilityProfileResponseDto> { Validation = CustomValidation.NotFound };
                }

                var normalizedOccupationSpecificData = NormalizeOccupationSpecificData(request.OccupationSpecificData);
                var occupationData = normalizedOccupationSpecificData is not null
                    ? JsonSerializer.Serialize(normalizedOccupationSpecificData)
                    : null;

                var workTypesJson = JsonSerializer.Serialize(request.WorkTypes);

                var existing = await unitOfWork.WorkerCapabilityRepository
                    .GetByWorkerAndSlugAsync(profile.Id, request.OccupationSlug, cancellationToken);

                if (existing is not null)
                {
                    existing.YearsExperience = request.YearsExperience;
                    existing.ExperienceLevel = request.ExperienceLevel;
                    existing.WorkTypes = workTypesJson;
                    existing.EmergencyCallout = request.EmergencyCallout;
                    existing.OwnTools = request.OwnTools;
                    existing.OccupationSpecificData = occupationData;
                    existing.UpdatedDate = DateTime.UtcNow;
                    existing.UpdatedUser = currentUser.Id;
                    await unitOfWork.Commit(cancellationToken);
                    return new ResponseDto<WorkerCapabilityProfileResponseDto>
                    {
                        Data = MapProfileToResponse(existing),
                        Validation = CustomValidation.Successful,
                    };
                }

                var newProfile = new WorkerCapabilityProfileEntity
                {
                    WorkerProfileId = profile.Id,
                    WorkerProfile = profile,
                    OccupationSlug = request.OccupationSlug,
                    YearsExperience = request.YearsExperience,
                    ExperienceLevel = request.ExperienceLevel,
                    WorkTypes = workTypesJson,
                    EmergencyCallout = request.EmergencyCallout,
                    OwnTools = request.OwnTools,
                    OccupationSpecificData = occupationData,
                    CreatedUser = currentUser.Id,
                    CreatedDate = DateTime.UtcNow,
                };

                await unitOfWork.WorkerCapabilityRepository.AddAsync(newProfile, cancellationToken);
                await unitOfWork.Commit(cancellationToken);

                return new ResponseDto<WorkerCapabilityProfileResponseDto>
                {
                    Data = MapProfileToResponse(newProfile),
                    Validation = CustomValidation.Created,
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error saving capability profile for authenticated worker.");
                return new ResponseDto<WorkerCapabilityProfileResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<List<WorkerCertificationResponseDto>>> GetWorkerCertificationsAsync(
            CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null)
                {
                    return new ResponseDto<List<WorkerCertificationResponseDto>> { Validation = CustomValidation.Unauthorized };
                }

                var profile = await this.GetWorkerProfileAsync(currentUser.Id, cancellationToken);
                if (profile is null)
                {
                    return new ResponseDto<List<WorkerCertificationResponseDto>> { Validation = CustomValidation.NotFound };
                }

                var certifications = await unitOfWork.WorkerCertificationRepository
                    .GetByWorkerAsync(profile.Id, cancellationToken);

                var now = DateTime.UtcNow;
                var latestAttemptIds = GetLatestCertificationAttemptIds(certifications);
                var dtos = certifications
                    .OrderByDescending(c => c.UploadedAt)
                    .Select(c => MapCertificationToResponse(c, now, latestAttemptIds.Contains(c.Id)))
                    .ToList();

                return new ResponseDto<List<WorkerCertificationResponseDto>>
                {
                    Data = dtos,
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error loading certifications for authenticated worker.");
                return new ResponseDto<List<WorkerCertificationResponseDto>> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<DocumentUploadUrlResponseDto>> RequestCertificationUploadUrlAsync(
            UploadCertificationRequestDto dto,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null)
                {
                    return new ResponseDto<DocumentUploadUrlResponseDto> { Validation = CustomValidation.Unauthorized };
                }

                var profile = await this.GetWorkerProfileAsync(currentUser.Id, cancellationToken);
                if (profile is null)
                {
                    return new ResponseDto<DocumentUploadUrlResponseDto> { Validation = CustomValidation.NotFound };
                }

                var validationError = DocumentUploadPolicy.Validate(dto.FileName, dto.ContentType, dto.FileSize);
                if (validationError != null)
                {
                    return new ResponseDto<DocumentUploadUrlResponseDto>
                    {
                        Validation = new ValidationMessage { Code = 400, Messages = [validationError] },
                    };
                }

                var attachment = new AttachmentsEntity
                {
                    FileName = Path.GetFileName(dto.FileName),
                    Size = (int)dto.FileSize,
                    Type = dto.ContentType,
                    StorageProvider = StorageProvider.Azure,
                    UploadStatus = UploadStatus.PendingUpload,
                    IsPublic = false,
                    CreatedUser = currentUser.Id,
                    CreatedDate = DateTime.UtcNow,
                };

                await unitOfWork.AttachmentsRepository.CreateAsync(attachment, 0, cancellationToken);
                await unitOfWork.Commit(cancellationToken);

                var blobName = DocumentUploadPolicy.BuildBlobName("workers", profile.Id.ToString(), "certifications", attachment.Id, dto.FileName);
                attachment.BlobName = blobName;

                var now = DateTime.UtcNow;
                var certification = new WorkerCertificationEntity
                {
                    WorkerProfileId = profile.Id,
                    WorkerProfile = profile,
                    AttachmentId = attachment.Id,
                    Attachment = attachment,
                    OccupationSlug = dto.OccupationSlug,
                    CertificationTypeKey = dto.CertificationTypeKey,
                    CertificateName = ResolveCertificateName(dto.CertificationTypeKey),
                    CertificateNumber = dto.CertificateNumber,
                    IssueDate = dto.IssueDate,
                    ExpiryDate = dto.ExpiryDate,
                    Status = CertificationVerificationStatus.Uploaded,
                    UploadedAt = now,
                    CreatedUser = currentUser.Id,
                    CreatedDate = now,
                    IsActive = true,
                };

                await unitOfWork.WorkerCertificationRepository.AddAsync(certification, cancellationToken);
                await unitOfWork.Commit(cancellationToken);

                var sas = await blobStorageService.GenerateUploadSasAsync(blobName, dto.ContentType, cancellationToken);

                return new ResponseDto<DocumentUploadUrlResponseDto>
                {
                    Data = new DocumentUploadUrlResponseDto
                    {
                        DocumentId = certification.Id,
                        BlobName = blobName,
                        UploadUrl = sas.UploadUri.ToString(),
                        ExpiresAt = sas.ExpiresAt.UtcDateTime,
                    },
                    Validation = CustomValidation.Created,
                };
            }
            catch (InvalidOperationException ex)
            {
                logger.LogWarning(ex, "File validation failed for certification upload URL request by authenticated worker.");
                return new ResponseDto<DocumentUploadUrlResponseDto>
                {
                    Validation = new ValidationMessage { Code = 400, Messages = [ex.Message] },
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error requesting certification upload URL for authenticated worker.");
                return new ResponseDto<DocumentUploadUrlResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<WorkerCertificationResponseDto>> CompleteCertificationUploadAsync(
            int certificationId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null)
                {
                    return new ResponseDto<WorkerCertificationResponseDto> { Validation = CustomValidation.Unauthorized };
                }

                var profile = await this.GetWorkerProfileAsync(currentUser.Id, cancellationToken);
                if (profile is null)
                {
                    return new ResponseDto<WorkerCertificationResponseDto> { Validation = CustomValidation.NotFound };
                }

                var certification = await unitOfWork.WorkerCertificationRepository
                    .GetByIdAsync(certificationId, cancellationToken);

                if (certification is null || certification.WorkerProfileId != profile.Id)
                {
                    return new ResponseDto<WorkerCertificationResponseDto> { Validation = CustomValidation.NotFound };
                }

                if (certification.Attachment.UploadStatus == UploadStatus.Deleted)
                {
                    return new ResponseDto<WorkerCertificationResponseDto> { Validation = CustomValidation.NotFound };
                }

                if (certification.Attachment.UploadStatus == UploadStatus.Uploaded)
                {
                    return new ResponseDto<WorkerCertificationResponseDto>
                    {
                        Data = MapCertificationToResponse(certification, DateTime.UtcNow, true),
                        Validation = CustomValidation.Successful,
                    };
                }

                var exists = await blobStorageService.ExistsAsync(certification.Attachment.BlobName!, cancellationToken);
                if (!exists)
                {
                    certification.Attachment.UploadStatus = UploadStatus.Failed;
                    await unitOfWork.Commit(cancellationToken);
                    return new ResponseDto<WorkerCertificationResponseDto>
                    {
                        Validation = new ValidationMessage { Code = 400, Messages = ["The file was not found in storage. Please retry the upload."] },
                    };
                }

                var properties = await blobStorageService.GetPropertiesAsync(certification.Attachment.BlobName!, cancellationToken);
                if (properties is null ||
                    properties.ContentLength <= 0 ||
                    properties.ContentLength > DocumentUploadPolicy.MaxDocumentBytes ||
                    !DocumentUploadPolicy.IsAllowedContentType(properties.ContentType))
                {
                    certification.Attachment.UploadStatus = UploadStatus.Failed;
                    await unitOfWork.Commit(cancellationToken);
                    return new ResponseDto<WorkerCertificationResponseDto>
                    {
                        Validation = new ValidationMessage { Code = 400, Messages = ["The uploaded file is invalid."] },
                    };
                }

                certification.Attachment.Size = (int)properties.ContentLength;
                certification.Attachment.Type = properties.ContentType;
                certification.Attachment.UploadStatus = UploadStatus.Uploaded;
                certification.Attachment.UploadedAt = DateTime.UtcNow;

                await unitOfWork.Commit(cancellationToken);

                return new ResponseDto<WorkerCertificationResponseDto>
                {
                    Data = MapCertificationToResponse(certification, DateTime.UtcNow, true),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error completing certification upload {CertId} for authenticated worker.", certificationId);
                return new ResponseDto<WorkerCertificationResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<DocumentDownloadUrlResponseDto>> GetCertificationDownloadUrlAsync(
            int certificationId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null)
                {
                    return new ResponseDto<DocumentDownloadUrlResponseDto> { Validation = CustomValidation.Unauthorized };
                }

                var profile = await this.GetWorkerProfileAsync(currentUser.Id, cancellationToken);
                if (profile is null)
                {
                    return new ResponseDto<DocumentDownloadUrlResponseDto> { Validation = CustomValidation.NotFound };
                }

                var certification = await unitOfWork.WorkerCertificationRepository
                    .GetByIdAsync(certificationId, cancellationToken);

                if (certification is null || certification.WorkerProfileId != profile.Id)
                {
                    return new ResponseDto<DocumentDownloadUrlResponseDto> { Validation = CustomValidation.NotFound };
                }

                if (certification.Attachment.UploadStatus != UploadStatus.Uploaded || string.IsNullOrEmpty(certification.Attachment.BlobName))
                {
                    return new ResponseDto<DocumentDownloadUrlResponseDto> { Validation = CustomValidation.NotFound };
                }

                var exists = await blobStorageService.ExistsAsync(certification.Attachment.BlobName, cancellationToken);
                if (!exists)
                {
                    return new ResponseDto<DocumentDownloadUrlResponseDto> { Validation = CustomValidation.NotFound };
                }

                var sas = await blobStorageService.GenerateDownloadSasAsync(certification.Attachment.BlobName, cancellationToken);

                return new ResponseDto<DocumentDownloadUrlResponseDto>
                {
                    Data = new DocumentDownloadUrlResponseDto
                    {
                        DownloadUrl = sas.DownloadUri.ToString(),
                        ExpiresAt = sas.ExpiresAt.UtcDateTime,
                    },
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error generating a download URL for certification {CertId} for authenticated worker.", certificationId);
                return new ResponseDto<DocumentDownloadUrlResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<object>> DeleteCertificationAsync(
            int certificationId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null)
                {
                    return new ResponseDto<object> { Validation = CustomValidation.Unauthorized };
                }

                var profile = await this.GetWorkerProfileAsync(currentUser.Id, cancellationToken);
                if (profile is null)
                {
                    return new ResponseDto<object> { Validation = CustomValidation.NotFound };
                }

                var certification = await unitOfWork.WorkerCertificationRepository
                    .GetByIdAsync(certificationId, cancellationToken);

                if (certification is null || certification.WorkerProfileId != profile.Id)
                {
                    return new ResponseDto<object> { Validation = CustomValidation.NotFound };
                }

                if (!string.IsNullOrEmpty(certification.Attachment?.BlobName))
                {
                    await blobStorageService.DeleteAsync(certification.Attachment.BlobName, cancellationToken);
                    certification.Attachment.UploadStatus = UploadStatus.Deleted;
                }

                await unitOfWork.WorkerCertificationRepository.DeleteAsync(certification, cancellationToken);
                await unitOfWork.Commit(cancellationToken);

                return new ResponseDto<object> { Validation = CustomValidation.Successful };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error deleting certification {CertId} for authenticated worker.", certificationId);
                return new ResponseDto<object> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<TechCapabilityProfileResponseDto>> GetCapabilityProfileByWorkerProfileIdAsync(
            int workerProfileId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var capabilityProfiles = await unitOfWork.WorkerCapabilityRepository
                    .GetAllByWorkerAsync(workerProfileId, cancellationToken);

                var certifications = await unitOfWork.WorkerCertificationRepository
                    .GetByWorkerAsync(workerProfileId, cancellationToken);

                var now = DateTime.UtcNow;
                var toExpire = certifications
                    .Where(c => c.ExpiryDate.HasValue
                                && c.ExpiryDate.Value < now
                                && c.Status != CertificationVerificationStatus.Expired)
                    .ToList();

                if (toExpire.Count > 0)
                {
                    foreach (var cert in toExpire)
                    {
                        cert.Status = CertificationVerificationStatus.Expired;
                        cert.UpdatedDate = now;
                    }

                    await unitOfWork.Commit(cancellationToken);
                }

                var profileDict = capabilityProfiles.ToDictionary(p => p.OccupationSlug, MapProfileToResponse);
                var latestAttemptIds = GetLatestCertificationAttemptIds(certifications);
                var certDtos = certifications
                    .OrderByDescending(c => c.UploadedAt)
                    .Select(c => MapCertificationToResponse(c, now, latestAttemptIds.Contains(c.Id)))
                    .ToList();

                return new ResponseDto<TechCapabilityProfileResponseDto>
                {
                    Data = new TechCapabilityProfileResponseDto
                    {
                        WorkerProfileId = workerProfileId,
                        Profiles = profileDict,
                        Certifications = certDtos,
                    },
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error loading capability profile for worker profile {ProfileId}.", workerProfileId);
                return new ResponseDto<TechCapabilityProfileResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<CertificationFileResponseDto>> GetCertificationFileAsync(
            int workerProfileId,
            int certificationId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var certification = await unitOfWork.WorkerCertificationRepository
                    .GetByIdAsync(certificationId, cancellationToken);

                if (certification is null || certification.WorkerProfileId != workerProfileId || !certification.IsActive)
                {
                    return new ResponseDto<CertificationFileResponseDto> { Validation = CustomValidation.NotFound };
                }

                if (certification.Attachment is null)
                {
                    return new ResponseDto<CertificationFileResponseDto> { Validation = CustomValidation.NotFound };
                }

                return new ResponseDto<CertificationFileResponseDto>
                {
                    Data = new CertificationFileResponseDto
                    {
                        FileName = certification.Attachment.FileName,
                        ContentType = certification.Attachment.Type,
                        FileBase64 = certification.Attachment.Base64 ?? string.Empty,
                    },
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error fetching certification file {CertId} for worker profile {ProfileId}.", certificationId, workerProfileId);
                return new ResponseDto<CertificationFileResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        // ── Helpers ──────────────────────────────────────────────────────────────
        private static WorkerCapabilityProfileResponseDto MapProfileToResponse(
            WorkerCapabilityProfileEntity entity)
        {
            List<string> workTypes;
            try
            {
                workTypes = JsonSerializer.Deserialize<List<string>>(entity.WorkTypes, JsonOptions) ?? [];
            }
            catch
            {
                workTypes = [];
            }

            Dictionary<string, object?>? specificData = null;
            if (entity.OccupationSpecificData is not null)
            {
                try
                {
                    specificData = JsonSerializer.Deserialize<Dictionary<string, object?>>(
                        entity.OccupationSpecificData, JsonOptions);
                    specificData = NormalizeOccupationSpecificData(specificData);
                }
                catch
                {
                    // return null if JSON is malformed
                }
            }

            return new WorkerCapabilityProfileResponseDto
            {
                WorkerProfileId = entity.WorkerProfileId,
                OccupationSlug = entity.OccupationSlug,
                YearsExperience = entity.YearsExperience,
                ExperienceLevel = entity.ExperienceLevel,
                WorkTypes = workTypes,
                EmergencyCallout = entity.EmergencyCallout,
                OwnTools = entity.OwnTools,
                OccupationSpecificData = specificData,
                UpdatedAt = entity.UpdatedDate ?? entity.CreatedDate,
            };
        }

        private static WorkerCertificationResponseDto MapCertificationToResponse(
            WorkerCertificationEntity entity,
            DateTime now,
            bool isLatestAttempt)
        {
            var isExpired = entity.ExpiryDate.HasValue && entity.ExpiryDate.Value < now;
            var isExpiringSoon = !isExpired
                && entity.ExpiryDate.HasValue
                && entity.ExpiryDate.Value <= now.AddDays(30);
            var status = isExpired && entity.Status != CertificationVerificationStatus.Rejected
                ? CertificationVerificationStatus.Expired
                : entity.Status;

            return new WorkerCertificationResponseDto
            {
                Id = entity.Id,
                WorkerProfileId = entity.WorkerProfileId,
                OccupationSlug = entity.OccupationSlug,
                CertificationTypeKey = entity.CertificationTypeKey,
                CertificateName = entity.CertificateName,
                IssuingAuthority = entity.IssuingAuthority,
                CertificateNumber = entity.CertificateNumber,
                IssueDate = entity.IssueDate?.ToString("yyyy-MM-dd"),
                ExpiryDate = entity.ExpiryDate?.ToString("yyyy-MM-dd"),
                Status = MapStatus(status),
                FileName = entity.Attachment?.FileName ?? string.Empty,
                ContentType = entity.Attachment?.Type ?? string.Empty,
                FileBase64 = entity.Attachment?.Base64,
                Size = entity.Attachment?.Size,
                UploadedAt = entity.UploadedAt,
                VerifiedAt = entity.VerifiedAt,
                VerificationNotes = entity.VerificationNotes,
                RejectionReason = status == CertificationVerificationStatus.Rejected ? entity.VerificationNotes : null,
                ExpiryNote = status == CertificationVerificationStatus.Expired ? entity.VerificationNotes : null,
                ReplacementRequired = isLatestAttempt && status is (CertificationVerificationStatus.Rejected or CertificationVerificationStatus.Expired),
                IsLatestAttempt = isLatestAttempt,
                IsExpired = isExpired,
                IsExpiringSoon = isExpiringSoon,
                UploadStatus = entity.Attachment?.UploadStatus.ToString() ?? string.Empty,
            };
        }

        private static Dictionary<string, object?>? NormalizeOccupationSpecificData(
            Dictionary<string, object?>? occupationSpecificData)
        {
            if (occupationSpecificData is null)
            {
                return null;
            }

            var normalized = new Dictionary<string, object?>(occupationSpecificData, StringComparer.Ordinal);
            var legacyForkliftKey = normalized.Keys.FirstOrDefault(key =>
                string.Equals(key, "forkifliftLicenseValid", StringComparison.OrdinalIgnoreCase));
            var canonicalForkliftKey = normalized.Keys.FirstOrDefault(key =>
                string.Equals(key, "forkliftLicenseValid", StringComparison.OrdinalIgnoreCase));

            if (legacyForkliftKey is not null)
            {
                if (canonicalForkliftKey is null)
                {
                    normalized["forkliftLicenseValid"] = normalized[legacyForkliftKey];
                }

                normalized.Remove(legacyForkliftKey);
            }

            return normalized;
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

        private static string MapStatus(CertificationVerificationStatus status) => status switch
        {
            CertificationVerificationStatus.Uploaded => "Uploaded",
            CertificationVerificationStatus.UnderReview => "UnderReview",
            CertificationVerificationStatus.Verified => "Verified",
            CertificationVerificationStatus.Rejected => "Rejected",
            CertificationVerificationStatus.Expired => "Expired",
            _ => "Uploaded",
        };

        private static string ResolveCertificateName(string certificationTypeKey) =>
            certificationTypeKey switch
            {
                // Technical — Electrician
                "wireman-license" => "Wireman's License",
                "master-installation-electrician" => "Master Installation Electrician",
                "coc-certificate" => "Certificate of Compliance (COC)",
                "ecsa-registration" => "ECSA Registration",
                "electrical-trade-test" => "Electrical Trade Test Certificate",
                "solar-certification" => "Solar / PV Certification",
                "installation-electrician" => "Installation Electrician Registration",

                // Technical — Plumber
                "pirb-registration" => "PIRB Registration",
                "plumbing-trade-cert" => "Plumbing Trade Certificate",
                "plumbing-compliance-cert" => "Compliance Certificate",

                // Technical — Mechanic
                "artisan-recognition-award" => "Artisan Recognition of Prior Learning (ARPL)",
                "merseta-trade-test" => "MERSETA Trade Test Certificate",
                "mechanic-trade-test" => "Mechanical Trade Test Certificate",
                "oem-certification" => "OEM / Manufacturer Certification",
                "diesel-specialist" => "Diesel Specialist Certificate",

                // Technical — Technician
                "technical-n-diploma" => "Technical N Diploma",
                "occupational-health-safety" => "Occupational Health & Safety Certificate",
                "product-training-cert" => "Product / Brand Training Certificate",
                "hvac-certification" => "HVAC Certification",
                "comptia-cert" => "CompTIA / IT Certification",
                "telecoms-certification" => "Telecoms / Fibre Certification",
                "cctv-security-cert" => "CCTV / Security Systems Certificate",

                // Logistics
                "forklift-cert" => "Forklift Operator Certificate",

                // Transport
                "pdp" => "Professional Driving Permit (PDP)",
                "drivers-license-code-8" => "Driver's License Code 8",
                "drivers-license-code-10" => "Driver's License Code 10",
                "drivers-license-code-14" => "Driver's License Code 14",

                // Care & Support — Child Caregiver
                "childcare-ecd-cert" => "Childcare / ECD Certificate",
                "paediatric-first-aid-cert" => "Paediatric First Aid Certificate",

                // Care & Support — Au Pair
                "au-pair-childcare-cert" => "Au Pair / Childcare Certificate",
                "au-pair-first-aid-cert" => "First Aid Certificate (Au Pair)",
                "au-pair-paediatric-first-aid" => "Paediatric First Aid Certificate",
                "au-pair-child-protection" => "Child Protection Training Certificate",

                // Care & Support — Babysitter
                "babysitter-first-aid-cert" => "First Aid Certificate (Babysitter)",
                "babysitter-paediatric-first-aid" => "Paediatric First Aid Certificate",
                "babysitter-childcare-cert" => "Childcare / Babysitting Certificate",
                "babysitter-child-protection" => "Child Protection Training",

                // Care & Support — ECD Practitioner
                "ecd-level-4-cert" => "ECD Level 4 / NQF4 Certificate",
                "ecd-level-5-cert" => "ECD Level 5 / Higher Certificate",
                "ecd-first-aid-cert" => "First Aid Certificate (ECD)",
                "ecd-paediatric-first-aid" => "Paediatric First Aid Certificate",
                "ecd-child-protection-cert" => "Child Protection Training Certificate",
                "sace-registration" => "SACE Registration",

                // Personal Care
                "barbering-cert" => "Barbering Certificate",
                "hairdressing-cosmetology-cert" => "Hairdressing / Cosmetology Certificate",
                "salon-hygiene-cert" => "Salon Hygiene Certificate",
                "hair-coloring-chemical-cert" => "Hair Colouring / Chemical Services Certificate",
                "advanced-fade-techniques" => "Advanced Fade Techniques Certificate",
                "bridal-makeup-certification" => "Bridal Makeup Certification",
                "airbrush-makeup-training" => "Airbrush Makeup Training",

                // Hospitality — Barista
                "barista-training-cert" => "Barista Training Certificate",
                "sca-certificate" => "SCA (Specialty Coffee Association) Certificate",

                // Hospitality — Bartender
                "bartending-certificate" => "Bartending Certificate",
                "responsible-alcohol-service-cert" => "Responsible Alcohol Service Certificate",
                "liquor-law-cert" => "Liquor Law / Compliance Certificate",

                // Hospitality — Kitchen Assistant
                "food-handling-cert" => "Food Handling Certificate",
                "ohs-kitchen-cert" => "Occupational Health & Safety Certificate (Kitchen)",

                // Hospitality — Cook
                "hospitality-cookery-cert" => "Hospitality / Cookery Certificate",
                "haccp-training-cert" => "HACCP Training Certificate",
                "food-allergen-training" => "Food Allergen Awareness Certificate",

                // Hospitality — Catering Assistant
                "catering-hospitality-cert" => "Hospitality / Catering Certificate",
                "event-catering-cert" => "Event Catering Certificate",

                // Hospitality — Restaurant Supervisor
                "restaurant-supervisor-cert" => "Supervisory Management Certificate",
                "hospitality-management-cert" => "Hospitality Management Certificate / Diploma",
                "liquor-law-cert-supervisor" => "Liquor Law Compliance Certificate (Supervisor)",

                // Cross-category
                "food-safety-cert" => "Food Safety Certificate",
                "first-aid-cert" => "First Aid Certificate",
                _ => certificationTypeKey,
            };

        private async Task<WorkerProfileEntity?> GetWorkerProfileAsync(
            string applicationUserId,
            CancellationToken ct = default)
        {
            return await unitOfWork.ProfileRepository.GetAsync(
                p => p.UserId == applicationUserId && p.IsActive);
        }
    }
}
