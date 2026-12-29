// <copyright file="WorkerVerificationService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Microsoft.EntityFrameworkCore;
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
    /// Coordinates worker document submissions, admin review decisions, and moderation history.
    /// </summary>
    internal class WorkerVerificationService(
        ILogger<WorkerVerificationService> logger,
        IUnitOfWork unitOfWork,
        IDocumentStorageService documentStorageService,
        IVerificationWorkflowService verificationWorkflowService,
        IDemandScoreService demandScoreService,
        ITransactionalEmailService transactionalEmailService,
        IBlobStorageService blobStorageService) : IWorkerVerificationService
    {
        /// <inheritdoc/>
        public async Task<ResponseDto<DocumentUploadUrlResponseDto>> RequestDocumentUploadUrl(
            WorkerDocumentUploadRequestDto model,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                var profile = currentUser?.Profile == null ? null : await this.GetProfileWithDocuments(currentUser.Profile.Id);

                if (currentUser == null || currentUser.UserType != UserType.Worker || profile == null)
                {
                    return new ResponseDto<DocumentUploadUrlResponseDto> { Validation = CustomValidation.NotFound };
                }

                var validationError = DocumentUploadPolicy.Validate(model.FileName, model.ContentType, model.FileSize);
                if (validationError != null)
                {
                    return BadRequest<DocumentUploadUrlResponseDto>(validationError);
                }

                var attachment = new AttachmentsEntity
                {
                    FileName = Path.GetFileName(model.FileName),
                    Size = (int)model.FileSize,
                    Type = model.ContentType,
                    StorageProvider = StorageProvider.Azure,
                    UploadStatus = UploadStatus.PendingUpload,
                    IsPublic = false,
                    CreatedUser = currentUser.Id,
                    CreatedDate = DateTime.UtcNow,
                };

                await unitOfWork.AttachmentsRepository.CreateAsync(attachment, 0, cancellationToken);
                await unitOfWork.Commit(cancellationToken);

                var blobName = DocumentUploadPolicy.BuildBlobName("workers", profile.Id.ToString(), model.DocumentType.ToString(), attachment.Id, model.FileName);
                attachment.BlobName = blobName;

                var document = new ProfileDocumentEntity
                {
                    ProfileId = profile.Id,
                    Profile = profile,
                    AttachmentId = attachment.Id,
                    Attachment = attachment,
                    DocumentType = model.DocumentType,
                    Status = VerificationStatus.Submitted,
                    SubmittedAt = DateTime.UtcNow,
                    ExpiresAt = model.ExpiresAt,
                    IsActive = true,
                    CreatedUser = currentUser.Id,
                    CreatedDate = DateTime.UtcNow,
                };

                await unitOfWork.ProfileDocumentRepository.CreateAsync(document, 0, cancellationToken);
                await unitOfWork.Commit(cancellationToken);

                var sas = await blobStorageService.GenerateUploadSasAsync(blobName, model.ContentType, cancellationToken);

                return new ResponseDto<DocumentUploadUrlResponseDto>
                {
                    Data = new DocumentUploadUrlResponseDto
                    {
                        DocumentId = document.Id,
                        BlobName = blobName,
                        UploadUrl = sas.UploadUri.ToString(),
                        ExpiresAt = sas.ExpiresAt.UtcDateTime,
                    },
                    Validation = CustomValidation.Created,
                };
            }
            catch (InvalidOperationException exception)
            {
                logger.LogWarning(exception, "Worker document upload URL request failed validation.");
                return BadRequest<DocumentUploadUrlResponseDto>(exception.Message);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while requesting a worker document upload URL.");
                return new ResponseDto<DocumentUploadUrlResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<WorkerDocumentResponseDto>> CompleteDocumentUpload(
            int documentId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                var profile = currentUser?.Profile == null ? null : await this.GetProfileWithDocuments(currentUser.Profile.Id);

                if (currentUser == null || currentUser.UserType != UserType.Worker || profile == null)
                {
                    return new ResponseDto<WorkerDocumentResponseDto> { Validation = CustomValidation.NotFound };
                }

                var document = await unitOfWork.ProfileDocumentRepository.GetAsync(
                    x => x.Id == documentId,
                    include: x => x.Include(d => d.Attachment),
                    asNoTracking: false);

                if (document == null || document.ProfileId != profile.Id)
                {
                    return new ResponseDto<WorkerDocumentResponseDto> { Validation = CustomValidation.NotFound };
                }

                if (document.Attachment.UploadStatus == UploadStatus.Deleted)
                {
                    return new ResponseDto<WorkerDocumentResponseDto> { Validation = CustomValidation.NotFound };
                }

                if (document.Attachment.UploadStatus == UploadStatus.Uploaded)
                {
                    return new ResponseDto<WorkerDocumentResponseDto>
                    {
                        Data = await this.MapWorkerDocument(document, true, cancellationToken),
                        Validation = CustomValidation.Successful,
                    };
                }

                var exists = await blobStorageService.ExistsAsync(document.Attachment.BlobName!, cancellationToken);
                if (!exists)
                {
                    document.Attachment.UploadStatus = UploadStatus.Failed;
                    await unitOfWork.Commit(cancellationToken);
                    return BadRequest<WorkerDocumentResponseDto>("The file was not found in storage. Please retry the upload.");
                }

                var properties = await blobStorageService.GetPropertiesAsync(document.Attachment.BlobName!, cancellationToken);
                if (properties is null ||
                    properties.ContentLength <= 0 ||
                    properties.ContentLength > DocumentUploadPolicy.MaxDocumentBytes ||
                    !DocumentUploadPolicy.IsAllowedContentType(properties.ContentType))
                {
                    document.Attachment.UploadStatus = UploadStatus.Failed;
                    await unitOfWork.Commit(cancellationToken);
                    return BadRequest<WorkerDocumentResponseDto>("The uploaded file is invalid.");
                }

                document.Attachment.Size = (int)properties.ContentLength;
                document.Attachment.Type = properties.ContentType;
                document.Attachment.UploadStatus = UploadStatus.Uploaded;
                document.Attachment.UploadedAt = DateTime.UtcNow;

                var history = new VerificationHistoryEntity
                {
                    ProfileDocument = document,
                    FromStatus = VerificationStatus.Submitted,
                    ToStatus = VerificationStatus.Submitted,
                    ReviewerId = currentUser.Id,
                    Notes = "Document submitted for admin review.",
                    ReviewedAt = DateTime.UtcNow,
                    CreatedUser = currentUser.Id,
                    CreatedDate = DateTime.UtcNow,
                };

                await unitOfWork.VerificationHistoryRepository.CreateAsync(history, 0, cancellationToken);
                await unitOfWork.Commit(cancellationToken);

                return new ResponseDto<WorkerDocumentResponseDto>
                {
                    Data = await this.MapWorkerDocument(document, true, cancellationToken),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (InvalidOperationException exception)
            {
                logger.LogWarning(exception, "Worker document upload completion failed validation.");
                return BadRequest<WorkerDocumentResponseDto>(exception.Message);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while completing a worker document upload.");
                return new ResponseDto<WorkerDocumentResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<object>> DeleteDocumentAsync(
            int documentId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                var profile = currentUser?.Profile == null ? null : await this.GetProfileWithDocuments(currentUser.Profile.Id);

                if (currentUser == null || currentUser.UserType != UserType.Worker || profile == null)
                {
                    return new ResponseDto<object> { Validation = CustomValidation.NotFound };
                }

                var document = await unitOfWork.ProfileDocumentRepository.GetAsync(
                    x => x.Id == documentId && x.ProfileId == profile.Id,
                    include: x => x.Include(d => d.Attachment),
                    asNoTracking: false);

                if (document == null)
                {
                    return new ResponseDto<object> { Validation = CustomValidation.NotFound };
                }

                if (!string.IsNullOrWhiteSpace(document.Attachment?.BlobName))
                {
                    await blobStorageService.DeleteAsync(document.Attachment.BlobName, cancellationToken);
                    document.Attachment.UploadStatus = UploadStatus.Deleted;
                }

                document.IsActive = false;
                document.UpdatedDate = DateTime.UtcNow;
                document.UpdatedUser = currentUser.Id;
                await unitOfWork.Commit(cancellationToken);

                return new ResponseDto<object> { Validation = CustomValidation.NoContent };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while deleting worker document {DocumentId}.", documentId);
                return new ResponseDto<object> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<DocumentDownloadUrlResponseDto>> GetDocumentDownloadUrl(
            int documentId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                var profile = currentUser?.Profile == null ? null : await this.GetProfileWithDocuments(currentUser.Profile.Id);

                if (currentUser == null || currentUser.UserType != UserType.Worker || profile == null)
                {
                    return new ResponseDto<DocumentDownloadUrlResponseDto> { Validation = CustomValidation.NotFound };
                }

                var document = await unitOfWork.ProfileDocumentRepository.GetAsync(
                    x => x.Id == documentId,
                    include: x => x.Include(d => d.Attachment),
                    asNoTracking: true);

                if (document == null || document.ProfileId != profile.Id)
                {
                    return new ResponseDto<DocumentDownloadUrlResponseDto> { Validation = CustomValidation.NotFound };
                }

                if (document.Attachment.UploadStatus != UploadStatus.Uploaded || string.IsNullOrEmpty(document.Attachment.BlobName))
                {
                    return new ResponseDto<DocumentDownloadUrlResponseDto> { Validation = CustomValidation.NotFound };
                }

                var exists = await blobStorageService.ExistsAsync(document.Attachment.BlobName, cancellationToken);
                if (!exists)
                {
                    return new ResponseDto<DocumentDownloadUrlResponseDto> { Validation = CustomValidation.NotFound };
                }

                var sas = await blobStorageService.GenerateDownloadSasAsync(document.Attachment.BlobName, cancellationToken);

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
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while generating a worker document download URL.");
                return new ResponseDto<DocumentDownloadUrlResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<List<WorkerDocumentResponseDto>>> GetMyDocuments(CancellationToken cancellationToken = default)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            var profileId = currentUser?.Profile?.Id;

            if (currentUser == null || currentUser.UserType != UserType.Worker || profileId == null)
            {
                return new ResponseDto<List<WorkerDocumentResponseDto>> { Validation = CustomValidation.NotFound };
            }

            var documents = await unitOfWork.ProfileDocumentRepository.GetAllAsync(
                x => x.ProfileId == profileId,
                include: x => x
                    .Include(document => document.Attachment)
                    .Include(document => document.Reviews),
                asNoTracking: true);

            var latestAttemptIds = GetLatestDocumentAttemptIds(documents);
            var mappedDocuments = await Task.WhenAll(documents
                .OrderByDescending(document => document.SubmittedAt)
                .Select(document => this.MapWorkerDocument(document, latestAttemptIds.Contains(document.Id), cancellationToken)));

            return new ResponseDto<List<WorkerDocumentResponseDto>>
            {
                Data = mappedDocuments.ToList(),
                Validation = CustomValidation.Successful,
            };
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<AdminVerificationDocumentQueueResponseDto>> GetSubmittedDocuments(AdminVerificationDocumentQueueQueryDto request, CancellationToken cancellationToken = default)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null || currentUser.UserType != UserType.Admin)
            {
                return new ResponseDto<AdminVerificationDocumentQueueResponseDto> { Validation = CustomValidation.Forbidden };
            }

            await this.ExpireDueDocuments(currentUser.Id, cancellationToken);

            var page = Math.Max(request.Page, 1);
            var pageSize = Math.Clamp(request.PageSize, 1, 50);
            var statusFilter = ResolveQueueStatus(request.Status);
            if (!string.IsNullOrWhiteSpace(request.Status) && statusFilter == null)
            {
                return new ResponseDto<AdminVerificationDocumentQueueResponseDto> { Validation = CustomValidation.BadRequest };
            }

            var paidWorkerProfileIds = (await unitOfWork.PaymentRepository.GetAllAsync(
                    payment => payment.PaymentType == PaymentType.WorkerActivation &&
                               payment.Status == PaymentStatus.Completed &&
                               payment.WorkerProfileId.HasValue,
                    asNoTracking: true))
                .Select(payment => payment.WorkerProfileId!.Value)
                .ToHashSet();

            var documents = await unitOfWork.ProfileDocumentRepository.GetAllAsync(
                statusFilter.HasValue
                    ? x => x.Status == statusFilter.Value
                    : x => x.Status == VerificationStatus.Submitted ||
                         x.Status == VerificationStatus.UnderReview ||
                         x.Status == VerificationStatus.Approved ||
                         x.Status == VerificationStatus.Rejected,
                include: x => x
                    .Include(document => document.Attachment)
                    .Include(document => document.Profile)
                        .ThenInclude(profile => profile.Occupations)
                            .ThenInclude(occupation => occupation.Verifications),
                asNoTracking: true);

            var latestAttemptIds = GetLatestDocumentAttemptIds(documents);
            var activeDocuments = documents
                .Where(document => latestAttemptIds.Contains(document.Id))
                .Where(document => statusFilter.HasValue || document.Status is VerificationStatus.Submitted or VerificationStatus.UnderReview)
                .ToList();

            var ordered = activeDocuments
                .Where(document => paidWorkerProfileIds.Contains(document.ProfileId))
                .Where(document => document.Profile.WorkerStatus >= WorkerStatus.PendingVerification)
                .OrderByDescending(x => x.SubmittedAt)
                .ToList();
            var total = ordered.Count;
            var items = ordered
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(document => MapQueueItem(document, latestAttemptIds.Contains(document.Id)))
                .ToList();

            return new ResponseDto<AdminVerificationDocumentQueueResponseDto>
            {
                Data = new AdminVerificationDocumentQueueResponseDto
                {
                    Data = items,
                    Page = page,
                    PageSize = pageSize,
                    Total = total,
                },
                Validation = CustomValidation.Successful,
            };
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<AdminVerificationDocumentReviewDetailDto>> GetDocumentReview(int profileDocumentId, CancellationToken cancellationToken = default)
        {
            var document = await this.GetDocumentForRead(profileDocumentId);

            if (document == null)
            {
                return new ResponseDto<AdminVerificationDocumentReviewDetailDto> { Validation = CustomValidation.NotFound };
            }

            var latestAttemptIds = await this.GetLatestDocumentAttemptIds(document.ProfileId, cancellationToken);
            return new ResponseDto<AdminVerificationDocumentReviewDetailDto>
            {
                Data = await this.MapDocumentDetail(document, latestAttemptIds.Contains(document.Id), cancellationToken),
                Validation = CustomValidation.Successful,
            };
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<AdminVerificationDocumentReviewDetailDto>> ReviewDocument(
            int profileDocumentId,
            AdminDocumentReviewRequestDto model,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null || currentUser.UserType != UserType.Admin)
                {
                    return new ResponseDto<AdminVerificationDocumentReviewDetailDto> { Validation = CustomValidation.Forbidden };
                }

                var document = await this.GetDocumentForUpdate(profileDocumentId);
                if (document == null)
                {
                    return new ResponseDto<AdminVerificationDocumentReviewDetailDto> { Validation = CustomValidation.NotFound };
                }

                var decision = model.Decision;
                if (decision == VerificationStatus.Expired && string.IsNullOrWhiteSpace(model.Notes))
                {
                    return BadRequest<AdminVerificationDocumentReviewDetailDto>("An expiry note is required when marking a document as expired.");
                }

                var becameVerified = false;
                await unitOfWork.ExecuteInTransactionAsync(
                    async () =>
                {
                    var fromStatus = document.Status;
                    var history = verificationWorkflowService.TransitionDocument(
                        document,
                        decision,
                        currentUser.Id,
                        model.Notes,
                        model.RejectionReason);

                    var review = new DocumentReviewEntity
                    {
                        ProfileDocumentId = document.Id,
                        ProfileDocument = document,
                        FromStatus = fromStatus,
                        ToStatus = decision,
                        ReviewerId = currentUser.Id,
                        Notes = model.Notes,
                        RejectionReason = decision == VerificationStatus.Rejected ? model.RejectionReason : string.Empty,
                        ReviewedAt = history.ReviewedAt,
                        CreatedUser = currentUser.Id,
                        CreatedDate = history.ReviewedAt,
                    };

                    await unitOfWork.DocumentReviewRepository.CreateAsync(review, 0, cancellationToken);
                    await unitOfWork.VerificationHistoryRepository.CreateAsync(history, 0, cancellationToken);

                    if (decision == VerificationStatus.Approved &&
                        document.Profile.WorkerStatus == WorkerStatus.PendingVerification &&
                        document.Profile.Documents.Where(d => d.IsActive).All(d => d.Status == VerificationStatus.Approved))
                    {
                        foreach (var occupation in document.Profile.Occupations)
                        {
                            occupation.VerificationStatus = VerificationStatus.Approved;
                        }

                        document.Profile.WorkerStatus = WorkerStatus.Verified;
                        document.Profile.IsVisible = true;
                        becameVerified = true;
                    }
                },
                    cancellationToken);

                if (decision is VerificationStatus.Rejected or VerificationStatus.Expired)
                {
                    await this.SendDocumentActionRequiredEmail(document, decision, model, cancellationToken);
                }

                if (becameVerified)
                {
                    await transactionalEmailService.SendWorkerProfileApprovedAsync(
                        document.Profile.User.Email,
                        $"{document.Profile.FirstName} {document.Profile.LastName}".Trim(),
                        $"worker-profile-approved-{document.Profile.Id}",
                        cancellationToken);
                }

                try
                {
                    await demandScoreService.RecalculateWorkerProfileAsync(document.Profile.Id, cancellationToken);
                }
                catch (Exception ex)
                {
                    logger.LogWarning(ex, "Demand score recalculation failed after document review for profile {ProfileId}.", document.Profile.Id);
                }

                var latestAttemptIds = await this.GetLatestDocumentAttemptIds(document.ProfileId, cancellationToken);
                return new ResponseDto<AdminVerificationDocumentReviewDetailDto>
                {
                    Data = await this.MapDocumentDetail(document, latestAttemptIds.Contains(document.Id), cancellationToken),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (InvalidOperationException exception)
            {
                logger.LogWarning(exception, "Admin document review transition was rejected.");
                return BadRequest<AdminVerificationDocumentReviewDetailDto>(exception.Message);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while reviewing a worker document.");
                return new ResponseDto<AdminVerificationDocumentReviewDetailDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<List<VerificationHistoryResponseDto>>> GetModerationHistory(int profileDocumentId, CancellationToken cancellationToken = default)
        {
            var history = await unitOfWork.VerificationHistoryRepository.GetAllAsync(
                x => x.ProfileDocumentId == profileDocumentId,
                asNoTracking: true);

            return new ResponseDto<List<VerificationHistoryResponseDto>>
            {
                Data = history.OrderBy(x => x.ReviewedAt).Select(MapHistory).ToList(),
                Validation = CustomValidation.Successful,
            };
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<AdminVerificationReviewResponseDto>> ReviewVerification(
            int verificationId,
            AdminVerificationReviewRequestDto model,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null || currentUser.UserType != UserType.Admin)
                {
                    return new ResponseDto<AdminVerificationReviewResponseDto> { Validation = CustomValidation.Forbidden };
                }

                var verification = await unitOfWork.VerificationRepository.GetAsync(
                    x => x.Id == verificationId,
                    include: x => x
                        .Include(item => item.ProfileOccupation)
                            .ThenInclude(profileOccupation => profileOccupation.Profile)
                                .ThenInclude(profile => profile.Documents)
                        .Include(item => item.ProfileOccupation)
                            .ThenInclude(profileOccupation => profileOccupation.Profile)
                                .ThenInclude(profile => profile.Occupations)
                                    .ThenInclude(profileOccupation => profileOccupation.Verifications)
                        .Include(item => item.ProfileOccupation)
                            .ThenInclude(profileOccupation => profileOccupation.Profile)
                                .ThenInclude(profile => profile.User));
                if (verification == null)
                {
                    return new ResponseDto<AdminVerificationReviewResponseDto> { Validation = CustomValidation.NotFound };
                }

                if (model.Decision == VerificationStatus.Approved &&
                    verification.ProfileOccupation.Profile.Documents.Any(document => document.IsActive && document.Status != VerificationStatus.Approved))
                {
                    return BadRequest<AdminVerificationReviewResponseDto>("All required worker documents must be approved before approving verification.");
                }

                var becameVerified = false;
                await unitOfWork.ExecuteInTransactionAsync(
                    async () =>
                {
                    var history = verificationWorkflowService.TransitionVerification(
                        verification,
                        model.Decision,
                        currentUser.Id,
                        model.Notes,
                        model.RejectionReason);

                    verification.ProfileOccupation.VerificationStatus = model.Decision;
                    if (model.Decision == VerificationStatus.Approved &&
                        verification.ProfileOccupation.Profile.WorkerStatus != WorkerStatus.Verified &&
                        verification.ProfileOccupation.Profile.Occupations.SelectMany(occupation => occupation.Verifications).Where(item => item.IsActive).All(item => item.Status == VerificationStatus.Approved))
                    {
                        verification.ProfileOccupation.Profile.WorkerStatus = WorkerStatus.Verified;
                        verification.ProfileOccupation.Profile.IsVisible = true;
                        becameVerified = true;
                    }

                    await unitOfWork.VerificationHistoryRepository.CreateAsync(history, 0, cancellationToken);
                },
                    cancellationToken);

                if (becameVerified)
                {
                    await transactionalEmailService.SendWorkerProfileApprovedAsync(
                        verification.ProfileOccupation.Profile.User.Email,
                        $"{verification.ProfileOccupation.Profile.FirstName} {verification.ProfileOccupation.Profile.LastName}".Trim(),
                        $"worker-profile-approved-{verification.ProfileOccupation.Profile.Id}",
                        cancellationToken);
                }

                return new ResponseDto<AdminVerificationReviewResponseDto>
                {
                    Data = MapVerification(verification),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (InvalidOperationException exception)
            {
                logger.LogWarning(exception, "Admin verification review transition was rejected.");
                return BadRequest<AdminVerificationReviewResponseDto>(exception.Message);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while reviewing a worker verification.");
                return new ResponseDto<AdminVerificationReviewResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        private async Task<WorkerDocumentResponseDto> MapWorkerDocument(ProfileDocumentEntity document, bool isLatestAttempt, CancellationToken cancellationToken)
        {
            var status = ResolveExpiry(document.Status, document.ExpiresAt);
            return new WorkerDocumentResponseDto
            {
                Id = document.Id,
                DocumentType = document.DocumentType,
                Status = status,
                FileName = document.Attachment.FileName,
                ContentType = document.Attachment.Type,
                Size = document.Attachment.Size,
                SubmittedAt = document.SubmittedAt,
                ExpiresAt = document.ExpiresAt,
                ReviewedAt = document.ReviewedAt,
                ReviewedByAdminId = document.ReviewedByAdminId ?? string.Empty,
                RejectionReason = document.RejectionReason,
                ExpiryNote = status == VerificationStatus.Expired ? GetLatestReviewNote(document, VerificationStatus.Expired) : string.Empty,
                ReplacementRequired = isLatestAttempt && IsReplacementStatus(status),
                IsLatestAttempt = isLatestAttempt,
                FileBase64 = await this.CreateFileUrl(document.Attachment, cancellationToken),
                UploadStatus = document.Attachment.UploadStatus.ToString(),
            };
        }

        private static AdminVerificationDocumentQueueItemDto MapQueueItem(ProfileDocumentEntity document, bool isLatestAttempt)
        {
            var status = ResolveExpiry(document.Status, document.ExpiresAt);
            return new AdminVerificationDocumentQueueItemDto
            {
                ProfileDocumentId = document.Id,
                VerificationId = ResolveVerificationId(document),
                WorkerProfileId = document.ProfileId,
                WorkerName = $"{document.Profile.FirstName} {document.Profile.LastName}".Trim(),
                DocumentType = ToDocumentLabel(document.DocumentType),
                FileName = document.Attachment.FileName,
                Status = ToStatusLabel(status),
                SubmittedAt = document.SubmittedAt,
                ExpiresAt = document.ExpiresAt,
                PriorityLabel = document.ExpiresAt.HasValue && document.ExpiresAt.Value <= DateTime.UtcNow.AddDays(7) ? "High" : "Normal",
                IsAccountActive = document.Profile.WorkerStatus == WorkerStatus.Verified && document.Profile.IsVisible,
                IsLatestAttempt = isLatestAttempt,
                ReplacementRequired = isLatestAttempt && IsReplacementStatus(status),
            };
        }

        private async Task<AdminVerificationDocumentReviewDetailDto> MapDocumentDetail(ProfileDocumentEntity document, bool isLatestAttempt, CancellationToken cancellationToken)
        {
            var status = ResolveExpiry(document.Status, document.ExpiresAt);
            return new AdminVerificationDocumentReviewDetailDto
            {
                ProfileDocumentId = document.Id,
                VerificationId = ResolveVerificationId(document),
                WorkerProfileId = document.ProfileId,
                WorkerName = $"{document.Profile.FirstName} {document.Profile.LastName}".Trim(),
                IdentityNumber = document.Profile.IdentityNumber,
                PassportNumber = document.Profile.PassportNumber,
                DocumentType = ToDocumentLabel(document.DocumentType),
                FileName = document.Attachment.FileName,
                ContentType = document.Attachment.Type,
                FileUrl = await this.CreateFileUrl(document.Attachment, cancellationToken),
                Status = ToStatusLabel(status),
                SubmittedAt = document.SubmittedAt,
                ExpiresAt = document.ExpiresAt,
                ReviewedAt = document.ReviewedAt,
                ReviewedByAdminId = document.ReviewedByAdminId ?? string.Empty,
                RejectionReason = string.IsNullOrWhiteSpace(document.RejectionReason) ? null : document.RejectionReason,
                ExpiryNote = status == VerificationStatus.Expired ? GetLatestReviewNote(document, VerificationStatus.Expired) : null,
                IsLatestAttempt = isLatestAttempt,
                ReplacementRequired = isLatestAttempt && IsReplacementStatus(status),
            };
        }

        private static VerificationHistoryResponseDto MapHistory(VerificationHistoryEntity history)
        {
            return new VerificationHistoryResponseDto
            {
                Id = history.Id,
                VerificationId = history.VerificationId,
                ProfileDocumentId = history.ProfileDocumentId,
                FromStatus = history.FromStatus,
                ToStatus = history.ToStatus,
                ReviewerId = history.ReviewerId,
                RejectionReason = history.RejectionReason,
                Notes = history.Notes,
                ReviewedAt = history.ReviewedAt,
            };
        }

        private static AdminVerificationReviewResponseDto MapVerification(VerificationEntity verification)
        {
            return new AdminVerificationReviewResponseDto
            {
                VerificationId = verification.Id,
                ProfileOccupationId = verification.ProfileOccupationId,
                Type = verification.Type,
                Status = verification.Status,
                Notes = verification.Notes ?? string.Empty,
                ReviewedByAdminId = verification.ReviewedByAdminId,
                ReviewedAt = verification.ReviewedAt,
                RejectionReason = verification.RejectionReason,
            };
        }

        private static VerificationStatus ResolveExpiry(VerificationStatus status, DateTime? expiresAt)
        {
            return expiresAt.HasValue && expiresAt.Value <= DateTime.UtcNow && status != VerificationStatus.Rejected
                ? VerificationStatus.Expired
                : status;
        }

        private static VerificationStatus? ResolveQueueStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                return null;
            }

            return status.Trim().ToLowerInvariant() switch
            {
                "pending" => VerificationStatus.Submitted,
                "inreview" => VerificationStatus.UnderReview,
                "in review" => VerificationStatus.UnderReview,
                "approved" => VerificationStatus.Approved,
                "rejected" => VerificationStatus.Rejected,
                "expired" => VerificationStatus.Expired,
                _ => null,
            };
        }

        private static string ToStatusLabel(VerificationStatus status)
        {
            return status switch
            {
                VerificationStatus.Submitted => "Pending",
                VerificationStatus.UnderReview => "InReview",
                _ => status.ToString(),
            };
        }

        private static string ToDocumentLabel(DocumentType documentType)
        {
            var name = documentType.ToString();
            return string.Concat(name.Select((character, index) =>
                index > 0 && char.IsUpper(character) ? $" {character}" : character.ToString()));
        }

        private async Task<string> CreateFileUrl(AttachmentsEntity attachment, CancellationToken cancellationToken)
        {
            if (attachment.StorageProvider == StorageProvider.Azure)
            {
                if (string.IsNullOrEmpty(attachment.BlobName) || attachment.UploadStatus != UploadStatus.Uploaded)
                {
                    return string.Empty;
                }

                var sas = await blobStorageService.GenerateDownloadSasAsync(attachment.BlobName, cancellationToken);
                return sas.DownloadUri.ToString();
            }

            if (!string.IsNullOrWhiteSpace(attachment.Base64))
            {
                return $"data:{attachment.Type};base64,{attachment.Base64}";
            }

            await using var stream = await documentStorageService.OpenAsync(attachment, cancellationToken);
            using var memoryStream = new MemoryStream();
            await stream.CopyToAsync(memoryStream, cancellationToken);
            return $"data:{attachment.Type};base64,{Convert.ToBase64String(memoryStream.ToArray())}";
        }

        private static HashSet<int> GetLatestDocumentAttemptIds(IEnumerable<ProfileDocumentEntity> documents)
        {
            return documents
                .Where(document => document.IsActive)
                .GroupBy(document => new { document.ProfileId, document.DocumentType })
                .Select(group => group
                    .OrderByDescending(document => document.SubmittedAt)
                    .ThenByDescending(document => document.Id)
                    .First().Id)
                .ToHashSet();
        }

        private static bool IsReplacementStatus(VerificationStatus status)
        {
            return status is VerificationStatus.Rejected or VerificationStatus.Expired;
        }

        private static string GetLatestReviewNote(ProfileDocumentEntity document, VerificationStatus status)
        {
            return document.Reviews?
                .Where(review => review.ToStatus == status && !string.IsNullOrWhiteSpace(review.Notes))
                .OrderByDescending(review => review.ReviewedAt)
                .Select(review => review.Notes)
                .FirstOrDefault() ?? string.Empty;
        }

        private static int? ResolveVerificationId(ProfileDocumentEntity document)
        {
            return document.Profile.Occupations
                .SelectMany(occupation => occupation.Verifications)
                .OrderByDescending(verification => verification.CreatedDate)
                .Select(verification => (int?)verification.Id)
                .FirstOrDefault();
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

        /// <summary>
        /// Automatically expires any documents whose expiry date has passed and transitions them via the verification workflow.
        /// </summary>
        /// <param name="reviewerId">The admin user ID recorded as the reviewer for auto-expiry history entries.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        private async Task ExpireDueDocuments(string reviewerId, CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;
            var documents = await unitOfWork.ProfileDocumentRepository.GetAllAsync(
                x => x.ExpiresAt.HasValue &&
                     x.ExpiresAt.Value <= now &&
                     (x.Status == VerificationStatus.Submitted ||
                      x.Status == VerificationStatus.UnderReview ||
                      x.Status == VerificationStatus.Approved));

            if (documents.Count == 0)
            {
                return;
            }

            await unitOfWork.ExecuteInTransactionAsync(
                async () =>
            {
                foreach (var document in documents)
                {
                    var history = verificationWorkflowService.TransitionDocument(
                        document,
                        VerificationStatus.Expired,
                        reviewerId,
                        "Document expired automatically during admin review queue refresh.");

                    var review = new DocumentReviewEntity
                    {
                        ProfileDocumentId = document.Id,
                        ProfileDocument = document,
                        FromStatus = history.FromStatus,
                        ToStatus = history.ToStatus,
                        ReviewerId = reviewerId,
                        Notes = history.Notes,
                        ReviewedAt = history.ReviewedAt,
                        CreatedUser = reviewerId,
                        CreatedDate = history.ReviewedAt,
                    };

                    await unitOfWork.DocumentReviewRepository.CreateAsync(review, 0, cancellationToken);
                    await unitOfWork.VerificationHistoryRepository.CreateAsync(history, 0, cancellationToken);
                }
            },
                cancellationToken);
        }

        private async Task<WorkerProfileEntity?> GetProfileWithDocuments(int profileId)
        {
            return await unitOfWork.ProfileRepository.GetAsync(
                x => x.Id == profileId,
                include: x => x.Include(profile => profile.Documents));
        }

        private async Task<ProfileDocumentEntity?> GetDocumentForUpdate(int profileDocumentId)
        {
            return await unitOfWork.ProfileDocumentRepository.GetAsync(
                x => x.Id == profileDocumentId,
                include: x => x
                    .Include(document => document.Attachment)
                    .Include(document => document.Reviews)
                    .Include(document => document.Profile)
                        .ThenInclude(profile => profile.User)
                    .Include(document => document.Profile)
                        .ThenInclude(profile => profile.Documents)
                    .Include(document => document.Profile)
                        .ThenInclude(profile => profile.Occupations)
                            .ThenInclude(occupation => occupation.Verifications));
        }

        private async Task<ProfileDocumentEntity?> GetDocumentForRead(int profileDocumentId)
        {
            return await unitOfWork.ProfileDocumentRepository.GetAsync(
                x => x.Id == profileDocumentId,
                include: x => x
                    .Include(document => document.Attachment)
                    .Include(document => document.Reviews)
                    .Include(document => document.Profile)
                        .ThenInclude(profile => profile.Occupations)
                            .ThenInclude(occupation => occupation.Verifications),
                asNoTracking: true);
        }

        private async Task<HashSet<int>> GetLatestDocumentAttemptIds(int profileId, CancellationToken cancellationToken)
        {
            var documents = await unitOfWork.ProfileDocumentRepository.GetAllAsync(
                document => document.ProfileId == profileId && document.IsActive,
                asNoTracking: true);

            return GetLatestDocumentAttemptIds(documents);
        }

        private async Task SendDocumentActionRequiredEmail(
            ProfileDocumentEntity document,
            VerificationStatus decision,
            AdminDocumentReviewRequestDto model,
            CancellationToken cancellationToken)
        {
            var workerName = $"{document.Profile.FirstName} {document.Profile.LastName}".Trim();
            var note = decision == VerificationStatus.Rejected ? model.RejectionReason : model.Notes;
            var idempotencyKey = $"document-review-{document.Id}-{decision}-{document.ReviewedAt:O}";

            await transactionalEmailService.SendWorkerDocumentActionRequiredAsync(
                document.Profile.User.Email,
                workerName,
                ToDocumentLabel(document.DocumentType),
                decision,
                note,
                idempotencyKey,
                cancellationToken);
        }
    }
}
