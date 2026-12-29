// <copyright file="AdminEmployerDocumentService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Microsoft.Extensions.Logging;
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;
    using Vettly.Entities;
    using Vettly.Entities.Account;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    internal class AdminEmployerDocumentService(
        IUnitOfWork unitOfWork,
        IDocumentStorageService documentStorageService,
        IVerificationService verificationService,
        ITransactionalEmailService transactionalEmailService,
        ILogger<AdminEmployerDocumentService> logger) : IAdminEmployerDocumentService
    {
        public async Task<ResponseDto<AdminEmployerDocumentQueueResponseDto>> GetDocumentsAsync(
            AdminEmployerDocumentQueryDto query,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var statusFilter = ResolveStatusFilter(query.Status);
                if (!string.IsNullOrWhiteSpace(query.Status) && statusFilter == null)
                {
                    return BadRequest<AdminEmployerDocumentQueueResponseDto>(
                        "Invalid status. Valid values are: Submitted, Approved, Rejected.");
                }

                var page = Math.Max(query.Page, 1);
                var pageSize = Math.Clamp(query.PageSize, 1, 50);

                var documents = await unitOfWork.EmployerDocumentRepository.GetAllForAdminAsync(
                    statusFilter, query.EmployerProfileId, cancellationToken);

                var ordered = documents
                    .OrderByDescending(d => d.UploadedAt)
                    .ToList();

                var total = ordered.Count;
                var items = ordered
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(MapListItem)
                    .ToList();

                return new ResponseDto<AdminEmployerDocumentQueueResponseDto>
                {
                    Data = new AdminEmployerDocumentQueueResponseDto
                    {
                        Data = items,
                        Page = page,
                        PageSize = pageSize,
                        Total = total,
                    },
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while listing admin employer documents.");
                return new ResponseDto<AdminEmployerDocumentQueueResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        public async Task<ResponseDto<AdminEmployerDocumentDetailDto>> GetDocumentAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var document = await unitOfWork.EmployerDocumentRepository.GetByIdForAdminAsync(id, cancellationToken);
                if (document == null)
                {
                    return new ResponseDto<AdminEmployerDocumentDetailDto> { Validation = CustomValidation.NotFound };
                }

                var downloadUrl = await this.CreateDownloadUrlAsync(document.Attachment, cancellationToken);
                return new ResponseDto<AdminEmployerDocumentDetailDto>
                {
                    Data = MapDetail(document, downloadUrl),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while loading employer document {Id}.", id);
                return new ResponseDto<AdminEmployerDocumentDetailDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        public async Task<ResponseDto<AdminEmployerDocumentDetailDto>> ReviewDocumentAsync(
            int id,
            ReviewEmployerDocumentRequestDto request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (request.Status is not (VerificationStatus.Approved or VerificationStatus.Rejected))
                {
                    return BadRequest<AdminEmployerDocumentDetailDto>("Status must be Approved or Rejected.");
                }

                if (request.Status == VerificationStatus.Rejected && string.IsNullOrWhiteSpace(request.RejectionReason))
                {
                    return BadRequest<AdminEmployerDocumentDetailDto>("A rejection reason is required when rejecting a document.");
                }

                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null || currentUser.UserType != UserType.Admin)
                {
                    return new ResponseDto<AdminEmployerDocumentDetailDto> { Validation = CustomValidation.Forbidden };
                }

                var document = await unitOfWork.EmployerDocumentRepository.GetByIdForAdminAsync(id, cancellationToken);
                if (document == null)
                {
                    return new ResponseDto<AdminEmployerDocumentDetailDto> { Validation = CustomValidation.NotFound };
                }

                var isCompanyEmployer = document.EmployerProfile.EmployerType == EmployerType.Company;
                var wasFullyVerified = isCompanyEmployer &&
                    await verificationService.IsSubjectFullyVerifiedAsync(VerificationSubjectType.EmployerCompany, document.EmployerProfileId, cancellationToken);

                document.Status = request.Status;
                document.ReviewedAt = DateTime.UtcNow;
                document.ReviewedByAdminId = currentUser.Id;
                document.RejectionReason = request.Status == VerificationStatus.Rejected ? request.RejectionReason : null;
                document.UpdatedDate = DateTime.UtcNow;
                document.UpdatedUser = currentUser.Id;

                await unitOfWork.EmployerDocumentRepository.CreateAsync(document, document.Id, cancellationToken);
                await unitOfWork.Commit(cancellationToken);

                // companyDocumentStatus is derived dynamically by VerificationService.LatestEmployerDocumentStatus
                // on every call to GetMineAsync, so no cache invalidation is needed here.
                if (isCompanyEmployer && !wasFullyVerified &&
                    await verificationService.IsSubjectFullyVerifiedAsync(VerificationSubjectType.EmployerCompany, document.EmployerProfileId, cancellationToken))
                {
                    await transactionalEmailService.SendEmployerProfileApprovedAsync(
                        document.EmployerProfile.User.Email,
                        GetEmployerName(document.EmployerProfile),
                        $"employer-profile-approved-{document.EmployerProfileId}",
                        cancellationToken);
                }

                var downloadUrl = await this.CreateDownloadUrlAsync(document.Attachment, cancellationToken);
                return new ResponseDto<AdminEmployerDocumentDetailDto>
                {
                    Data = MapDetail(document, downloadUrl),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while reviewing employer document {Id}.", id);
                return new ResponseDto<AdminEmployerDocumentDetailDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        private static AdminEmployerDocumentListItemDto MapListItem(EmployerDocumentEntity document)
        {
            return new AdminEmployerDocumentListItemDto
            {
                Id = document.Id,
                EmployerProfileId = document.EmployerProfileId,
                EmployerName = GetEmployerName(document.EmployerProfile),
                DocumentType = ToDocumentTypeLabel(document.DocumentType),
                Status = document.Status.ToString(),
                UploadedAt = document.UploadedAt,
                ReviewedAt = document.ReviewedAt,
            };
        }

        private static AdminEmployerDocumentDetailDto MapDetail(EmployerDocumentEntity document, string downloadUrl)
        {
            return new AdminEmployerDocumentDetailDto
            {
                Id = document.Id,
                EmployerProfileId = document.EmployerProfileId,
                EmployerName = GetEmployerName(document.EmployerProfile),
                DocumentType = ToDocumentTypeLabel(document.DocumentType),
                Status = document.Status.ToString(),
                UploadedAt = document.UploadedAt,
                ReviewedAt = document.ReviewedAt,
                DownloadUrl = downloadUrl,
                RejectionReason = string.IsNullOrWhiteSpace(document.RejectionReason) ? null : document.RejectionReason,
                ReviewedByAdminId = document.ReviewedByAdminId,
            };
        }

        private static string GetEmployerName(EmployerProfileEntity employer)
        {
            return employer.EmployerType == EmployerType.Company
                ? employer.CompanyName
                : $"{employer.FirstName} {employer.LastName}".Trim();
        }

        private static string ToDocumentTypeLabel(EmployerDocumentType documentType)
        {
            var name = documentType.ToString();
            return string.Concat(name.Select((c, i) => i > 0 && char.IsUpper(c) ? $" {c}" : c.ToString()));
        }

        private static VerificationStatus? ResolveStatusFilter(string? status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                return null;
            }

            return status.Trim().ToLowerInvariant() switch
            {
                "submitted" => VerificationStatus.Submitted,
                "approved" => VerificationStatus.Approved,
                "rejected" => VerificationStatus.Rejected,
                _ => null,
            };
        }

        private static ResponseDto<T> BadRequest<T>(string message)
        {
            return new ResponseDto<T>
            {
                Validation = new ValidationMessage { Code = CustomValidation.BadRequest.Code, Messages = [message] },
            };
        }

        private async Task<string> CreateDownloadUrlAsync(AttachmentsEntity attachment, CancellationToken cancellationToken)
        {
            if (!string.IsNullOrWhiteSpace(attachment.Base64))
            {
                return $"data:{attachment.Type};base64,{attachment.Base64}";
            }

            await using var stream = await documentStorageService.OpenAsync(attachment, cancellationToken);
            using var memoryStream = new MemoryStream();
            await stream.CopyToAsync(memoryStream, cancellationToken);
            return $"data:{attachment.Type};base64,{Convert.ToBase64String(memoryStream.ToArray())}";
        }
    }
}
