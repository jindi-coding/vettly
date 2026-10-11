// <copyright file="VehicleDocumentService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Mapster;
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
    /// Handles vehicle document uploads, retrieval, deletion, and readiness scoring.
    /// </summary>
    internal class VehicleDocumentService(
        IUnitOfWork unitOfWork,
        IDocumentStorageService documentStorageService,
        IBlobStorageService blobStorageService,
        ILogger<VehicleDocumentService> logger) : IVehicleDocumentService
    {
        /// <inheritdoc/>
        public async Task<ResponseDto<DocumentUploadUrlResponseDto>> RequestUploadUrlAsync(
            int vehicleId,
            UploadVehicleDocumentDto dto,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null)
                {
                    return new ResponseDto<DocumentUploadUrlResponseDto> { Validation = CustomValidation.Unauthorized };
                }

                var vehicle = await this.GetScopedVehicleAsync(vehicleId, currentUser.Id);
                if (vehicle == null)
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

                var blobName = DocumentUploadPolicy.BuildBlobName("vehicles", vehicle.Id.ToString(), dto.DocumentType.ToString(), attachment.Id, dto.FileName);
                attachment.BlobName = blobName;

                var document = new VehicleDocumentEntity
                {
                    VehicleId = vehicle.Id,
                    AttachmentId = attachment.Id,
                    Attachment = attachment,
                    DocumentType = dto.DocumentType,
                    Status = VerificationStatus.Submitted,
                    UploadedAt = DateTime.UtcNow,
                    ExpiresAt = dto.ExpiresAt,
                    CreatedUser = currentUser.Id,
                    CreatedDate = DateTime.UtcNow,
                };

                await unitOfWork.VehicleDocumentRepository.AddAsync(document, cancellationToken);
                await unitOfWork.Commit(cancellationToken);

                var sas = await blobStorageService.GenerateUploadSasAsync(blobName, dto.ContentType, cancellationToken);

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
            catch (InvalidOperationException ex)
            {
                logger.LogWarning(ex, "File validation failed for vehicle document upload URL request on vehicle {VehicleId}.", vehicleId);
                return new ResponseDto<DocumentUploadUrlResponseDto>
                {
                    Validation = new ValidationMessage { Code = 400, Messages = [ex.Message] },
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while requesting a document upload URL for vehicle {VehicleId}.", vehicleId);
                return new ResponseDto<DocumentUploadUrlResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<VehicleDocumentResponseDto>> CompleteUploadAsync(
            int vehicleId,
            int documentId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null)
                {
                    return new ResponseDto<VehicleDocumentResponseDto> { Validation = CustomValidation.Unauthorized };
                }

                var vehicle = await this.GetScopedVehicleAsync(vehicleId, currentUser.Id);
                if (vehicle == null)
                {
                    return new ResponseDto<VehicleDocumentResponseDto> { Validation = CustomValidation.NotFound };
                }

                var document = await unitOfWork.VehicleDocumentRepository.GetByIdAsync(documentId, cancellationToken);
                if (document == null || document.VehicleId != vehicleId)
                {
                    return new ResponseDto<VehicleDocumentResponseDto> { Validation = CustomValidation.NotFound };
                }

                if (document.Attachment.UploadStatus == UploadStatus.Deleted)
                {
                    return new ResponseDto<VehicleDocumentResponseDto> { Validation = CustomValidation.NotFound };
                }

                if (document.Attachment.UploadStatus == UploadStatus.Uploaded)
                {
                    return new ResponseDto<VehicleDocumentResponseDto>
                    {
                        Data = document.Adapt<VehicleDocumentResponseDto>(),
                        Validation = CustomValidation.Successful,
                    };
                }

                var exists = await blobStorageService.ExistsAsync(document.Attachment.BlobName!, cancellationToken);
                if (!exists)
                {
                    document.Attachment.UploadStatus = UploadStatus.Failed;
                    await unitOfWork.Commit(cancellationToken);
                    return new ResponseDto<VehicleDocumentResponseDto>
                    {
                        Validation = new ValidationMessage { Code = 400, Messages = ["The file was not found in storage. Please retry the upload."] },
                    };
                }

                var properties = await blobStorageService.GetPropertiesAsync(document.Attachment.BlobName!, cancellationToken);
                if (properties is null ||
                    properties.ContentLength <= 0 ||
                    properties.ContentLength > DocumentUploadPolicy.MaxDocumentBytes ||
                    !DocumentUploadPolicy.IsAllowedContentType(properties.ContentType))
                {
                    document.Attachment.UploadStatus = UploadStatus.Failed;
                    await unitOfWork.Commit(cancellationToken);
                    return new ResponseDto<VehicleDocumentResponseDto>
                    {
                        Validation = new ValidationMessage { Code = 400, Messages = ["The uploaded file is invalid."] },
                    };
                }

                document.Attachment.Size = (int)properties.ContentLength;
                document.Attachment.Type = properties.ContentType;
                document.Attachment.UploadStatus = UploadStatus.Uploaded;
                document.Attachment.UploadedAt = DateTime.UtcNow;

                await unitOfWork.Commit(cancellationToken);

                return new ResponseDto<VehicleDocumentResponseDto>
                {
                    Data = document.Adapt<VehicleDocumentResponseDto>(),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (InvalidOperationException ex)
            {
                logger.LogWarning(ex, "File validation failed while completing a vehicle document upload on vehicle {VehicleId}.", vehicleId);
                return new ResponseDto<VehicleDocumentResponseDto>
                {
                    Validation = new ValidationMessage { Code = 400, Messages = [ex.Message] },
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while completing a document upload for vehicle {VehicleId}.", vehicleId);
                return new ResponseDto<VehicleDocumentResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<DocumentDownloadUrlResponseDto>> GetDownloadUrlAsync(
            int vehicleId,
            int documentId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null)
                {
                    return new ResponseDto<DocumentDownloadUrlResponseDto> { Validation = CustomValidation.Unauthorized };
                }

                var vehicle = await this.GetScopedVehicleAsync(vehicleId, currentUser.Id);
                if (vehicle == null)
                {
                    return new ResponseDto<DocumentDownloadUrlResponseDto> { Validation = CustomValidation.NotFound };
                }

                var document = await unitOfWork.VehicleDocumentRepository.GetByIdAsync(documentId, cancellationToken);
                if (document == null || document.VehicleId != vehicleId)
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
                logger.LogError(exception, "An error occurred while generating a document download URL for vehicle {VehicleId}.", vehicleId);
                return new ResponseDto<DocumentDownloadUrlResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<List<VehicleDocumentResponseDto>>> GetDocumentsAsync(
            int vehicleId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null)
                {
                    return new ResponseDto<List<VehicleDocumentResponseDto>> { Validation = CustomValidation.Unauthorized };
                }

                var vehicle = await this.GetScopedVehicleAsync(vehicleId, currentUser.Id);
                if (vehicle == null)
                {
                    return new ResponseDto<List<VehicleDocumentResponseDto>> { Validation = CustomValidation.NotFound };
                }

                var documents = await unitOfWork.VehicleDocumentRepository.GetByVehicleAsync(vehicleId, cancellationToken);

                return new ResponseDto<List<VehicleDocumentResponseDto>>
                {
                    Data = documents.Adapt<List<VehicleDocumentResponseDto>>(),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while loading documents for vehicle {VehicleId}.", vehicleId);
                return new ResponseDto<List<VehicleDocumentResponseDto>> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<DocumentDownloadDto?> GetDocumentContentAsync(
            int vehicleId,
            int documentId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null)
                {
                    return null;
                }

                var vehicle = await this.GetScopedVehicleAsync(vehicleId, currentUser.Id);
                if (vehicle == null)
                {
                    return null;
                }

                var document = await unitOfWork.VehicleDocumentRepository.GetByIdAsync(documentId, cancellationToken);
                if (document == null || document.VehicleId != vehicleId || document.Attachment == null)
                {
                    return null;
                }

                if (document.Attachment.StorageProvider == StorageProvider.Azure)
                {
                    return null;
                }

                var content = await documentStorageService.OpenAsync(document.Attachment, cancellationToken);
                return new DocumentDownloadDto
                {
                    Content = content,
                    ContentType = document.Attachment.Type,
                    FileName = document.Attachment.FileName,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while downloading document {DocumentId} for vehicle {VehicleId}.", documentId, vehicleId);
                return null;
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<object>> DeleteDocumentAsync(
            int vehicleId,
            int documentId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null)
                {
                    return new ResponseDto<object> { Validation = CustomValidation.Unauthorized };
                }

                var vehicle = await this.GetScopedVehicleAsync(vehicleId, currentUser.Id);
                if (vehicle == null)
                {
                    return new ResponseDto<object> { Validation = CustomValidation.NotFound };
                }

                var document = await unitOfWork.VehicleDocumentRepository.GetByIdAsync(documentId, cancellationToken);
                if (document == null || document.VehicleId != vehicleId)
                {
                    return new ResponseDto<object> { Validation = CustomValidation.NotFound };
                }

                if (!string.IsNullOrEmpty(document.Attachment?.BlobName))
                {
                    await blobStorageService.DeleteAsync(document.Attachment.BlobName, cancellationToken);
                    document.Attachment.UploadStatus = UploadStatus.Deleted;
                }

                document.IsActive = false;
                document.UpdatedDate = DateTime.UtcNow;
                document.UpdatedUser = currentUser.Id;

                await unitOfWork.VehicleDocumentRepository.DeleteAsync(document, cancellationToken);
                await unitOfWork.Commit(cancellationToken);

                return new ResponseDto<object> { Validation = CustomValidation.NoContent };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while deleting document {DocumentId} for vehicle {VehicleId}.", documentId, vehicleId);
                return new ResponseDto<object> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<VehicleReadinessResponseDto>> GetReadinessAsync(
            int vehicleId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null)
                {
                    return new ResponseDto<VehicleReadinessResponseDto> { Validation = CustomValidation.Unauthorized };
                }

                var vehicle = await this.GetScopedVehicleAsync(vehicleId, currentUser.Id);
                if (vehicle == null)
                {
                    return new ResponseDto<VehicleReadinessResponseDto> { Validation = CustomValidation.NotFound };
                }

                var documents = await unitOfWork.VehicleDocumentRepository.GetByVehicleAsync(vehicleId, cancellationToken);
                var score = VehicleReadinessScoreCalculator.Calculate(documents);
                var badge = VehicleReadinessScoreCalculator.GetBadgeLabel(score);

                var now = DateTime.UtcNow;
                var uploadedTypes = documents
                    .Where(d => d.IsActive
                        && (d.Status == VerificationStatus.Submitted
                            || d.Status == VerificationStatus.UnderReview
                            || d.Status == VerificationStatus.Approved)
                        && (!d.ExpiresAt.HasValue || d.ExpiresAt.Value > now))
                    .Select(d => d.DocumentType)
                    .ToHashSet();

                var missingRecommended = VehicleReadinessScoreCalculator.Weights
                    .Where(kv => kv.Value >= 15 && !uploadedTypes.Contains(kv.Key))
                    .Select(kv => kv.Key.ToString())
                    .ToList();

                return new ResponseDto<VehicleReadinessResponseDto>
                {
                    Data = new VehicleReadinessResponseDto
                    {
                        VehicleId = vehicleId,
                        ReadinessScore = score,
                        ReadinessBadge = badge,
                        Documents = documents.Adapt<List<VehicleDocumentResponseDto>>(),
                        MissingRecommendedTypes = missingRecommended,
                    },
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while calculating readiness for vehicle {VehicleId}.", vehicleId);
                return new ResponseDto<VehicleReadinessResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        private async Task<VehicleEntity?> GetScopedVehicleAsync(int vehicleId, string employerUserId)
        {
            var employerProfile = await this.GetEmployerProfileAsync(employerUserId);
            if (employerProfile == null)
            {
                return null;
            }

            return await unitOfWork.VehicleRepository.GetAsync(
                v => v.Id == vehicleId && v.EmployerProfileId == employerProfile.Id && v.IsActive,
                asNoTracking: true);
        }

        private async Task<Entities.Account.EmployerProfileEntity?> GetEmployerProfileAsync(string employerUserId)
        {
            return await unitOfWork.EmployerProfileRepository.GetAsync(
                p => p.UserId == employerUserId && p.IsActive,
                asNoTracking: false);
        }
    }
}
