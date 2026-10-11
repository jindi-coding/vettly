// <copyright file="EmployerDocumentService.cs" company="Vettly Powered by Jindi Holdings">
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
    using Vettly.Entities.Account;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Services;
    using Vettly.Service.Storage;
    using Vettly.Utilities;

    /// <summary>
    /// Handles business verification document uploads, retrieval, and deletion for employer profiles.
    /// </summary>
    internal class EmployerDocumentService(
        IUnitOfWork unitOfWork,
        IDocumentStorageService documentStorageService,
        IBlobStorageService blobStorageService,
        ILogger<EmployerDocumentService> logger) : IEmployerDocumentService
    {
        /// <inheritdoc/>
        public async Task<ResponseDto<DocumentUploadUrlResponseDto>> RequestUploadUrlAsync(
            UploadEmployerDocumentDto dto,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null)
                {
                    return new ResponseDto<DocumentUploadUrlResponseDto> { Validation = CustomValidation.Unauthorized };
                }

                var employerProfile = await this.GetEmployerProfileAsync(currentUser.Id);
                if (employerProfile == null)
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

                var blobName = DocumentUploadPolicy.BuildBlobName("employers", employerProfile.Id.ToString(), dto.DocumentType.ToString(), attachment.Id, dto.FileName);
                attachment.BlobName = blobName;

                var document = new EmployerDocumentEntity
                {
                    EmployerProfileId = employerProfile.Id,
                    EmployerProfile = employerProfile,
                    AttachmentId = attachment.Id,
                    Attachment = attachment,
                    DocumentType = dto.DocumentType,
                    Status = VerificationStatus.Submitted,
                    UploadedAt = DateTime.UtcNow,
                    ExpiresAt = dto.ExpiresAt,
                    CreatedUser = currentUser.Id,
                    CreatedDate = DateTime.UtcNow,
                };

                await unitOfWork.EmployerDocumentRepository.AddAsync(document, cancellationToken);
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
                logger.LogWarning(ex, "File validation failed for employer document upload URL request.");
                return new ResponseDto<DocumentUploadUrlResponseDto>
                {
                    Validation = new ValidationMessage { Code = 400, Messages = [ex.Message] },
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while requesting an employer document upload URL.");
                return new ResponseDto<DocumentUploadUrlResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<EmployerDocumentResponseDto>> CompleteUploadAsync(
            int documentId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null)
                {
                    return new ResponseDto<EmployerDocumentResponseDto> { Validation = CustomValidation.Unauthorized };
                }

                var employerProfile = await this.GetEmployerProfileAsync(currentUser.Id);
                if (employerProfile == null)
                {
                    return new ResponseDto<EmployerDocumentResponseDto> { Validation = CustomValidation.NotFound };
                }

                var document = await unitOfWork.EmployerDocumentRepository.GetByIdAsync(documentId, cancellationToken);
                if (document == null || document.EmployerProfileId != employerProfile.Id)
                {
                    return new ResponseDto<EmployerDocumentResponseDto> { Validation = CustomValidation.NotFound };
                }

                if (document.Attachment.UploadStatus == UploadStatus.Deleted)
                {
                    return new ResponseDto<EmployerDocumentResponseDto> { Validation = CustomValidation.NotFound };
                }

                if (document.Attachment.UploadStatus == UploadStatus.Uploaded)
                {
                    return new ResponseDto<EmployerDocumentResponseDto>
                    {
                        Data = document.Adapt<EmployerDocumentResponseDto>(),
                        Validation = CustomValidation.Successful,
                    };
                }

                var exists = await blobStorageService.ExistsAsync(document.Attachment.BlobName!, cancellationToken);
                if (!exists)
                {
                    document.Attachment.UploadStatus = UploadStatus.Failed;
                    await unitOfWork.Commit(cancellationToken);
                    return new ResponseDto<EmployerDocumentResponseDto>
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
                    return new ResponseDto<EmployerDocumentResponseDto>
                    {
                        Validation = new ValidationMessage { Code = 400, Messages = ["The uploaded file is invalid."] },
                    };
                }

                document.Attachment.Size = (int)properties.ContentLength;
                document.Attachment.Type = properties.ContentType;
                document.Attachment.UploadStatus = UploadStatus.Uploaded;
                document.Attachment.UploadedAt = DateTime.UtcNow;

                await unitOfWork.Commit(cancellationToken);

                return new ResponseDto<EmployerDocumentResponseDto>
                {
                    Data = document.Adapt<EmployerDocumentResponseDto>(),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while completing employer document upload {DocumentId}.", documentId);
                return new ResponseDto<EmployerDocumentResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<DocumentDownloadUrlResponseDto>> GetDownloadUrlAsync(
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

                var employerProfile = await this.GetEmployerProfileAsync(currentUser.Id);
                if (employerProfile == null)
                {
                    return new ResponseDto<DocumentDownloadUrlResponseDto> { Validation = CustomValidation.NotFound };
                }

                var document = await unitOfWork.EmployerDocumentRepository.GetByIdAsync(documentId, cancellationToken);
                if (document == null || document.EmployerProfileId != employerProfile.Id)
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
                logger.LogError(exception, "An error occurred while generating a download URL for employer document {DocumentId}.", documentId);
                return new ResponseDto<DocumentDownloadUrlResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<List<EmployerDocumentResponseDto>>> GetDocumentsAsync(
            CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null)
                {
                    return new ResponseDto<List<EmployerDocumentResponseDto>> { Validation = CustomValidation.Unauthorized };
                }

                var employerProfile = await this.GetEmployerProfileAsync(currentUser.Id);
                if (employerProfile == null)
                {
                    return new ResponseDto<List<EmployerDocumentResponseDto>> { Data = [], Validation = CustomValidation.Successful };
                }

                var documents = await unitOfWork.EmployerDocumentRepository.GetByEmployerAsync(employerProfile.Id, cancellationToken);

                return new ResponseDto<List<EmployerDocumentResponseDto>>
                {
                    Data = documents.Adapt<List<EmployerDocumentResponseDto>>(),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while loading employer documents.");
                return new ResponseDto<List<EmployerDocumentResponseDto>> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<DocumentDownloadDto?> GetDocumentContentAsync(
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

                var employerProfile = await this.GetEmployerProfileAsync(currentUser.Id);
                if (employerProfile == null)
                {
                    return null;
                }

                var document = await unitOfWork.EmployerDocumentRepository.GetByIdAsync(documentId, cancellationToken);
                if (document == null || document.EmployerProfileId != employerProfile.Id || document.Attachment == null)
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
                logger.LogError(exception, "An error occurred while downloading employer document {DocumentId}.", documentId);
                return null;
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
                if (currentUser == null)
                {
                    return new ResponseDto<object> { Validation = CustomValidation.Unauthorized };
                }

                var employerProfile = await this.GetEmployerProfileAsync(currentUser.Id);
                if (employerProfile == null)
                {
                    return new ResponseDto<object> { Validation = CustomValidation.NotFound };
                }

                var document = await unitOfWork.EmployerDocumentRepository.GetByIdAsync(documentId, cancellationToken);
                if (document == null || document.EmployerProfileId != employerProfile.Id)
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

                await unitOfWork.EmployerDocumentRepository.DeleteAsync(document, cancellationToken);
                await unitOfWork.Commit(cancellationToken);

                return new ResponseDto<object> { Validation = CustomValidation.NoContent };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while deleting employer document {DocumentId}.", documentId);
                return new ResponseDto<object> { Validation = CustomValidation.InternalServerError };
            }
        }

        private async Task<EmployerProfileEntity?> GetEmployerProfileAsync(string employerUserId)
        {
            return await unitOfWork.EmployerProfileRepository.GetAsync(
                p => p.UserId == employerUserId && p.IsActive,
                asNoTracking: false);
        }
    }
}
