// <copyright file="VerifyNowVerificationService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using System.Security.Cryptography;
    using System.Text;
    using System.Text.Json;
    using System.Text.RegularExpressions;
    using Microsoft.Extensions.Options;
    using Vettly.Dto;
    using Vettly.Dto.Configuration;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Repositories;
    using Vettly.Interface.Services;
    using Vettly.Interface.Services.Verification;
    using Vettly.Utilities;

    internal sealed class VerifyNowVerificationService(
        IUnitOfWork unitOfWork,
        IVerifyNowClient verifyNowClient,
        IVerificationAuditService auditService,
        IVerificationCheckConfigurationRepository verificationCheckConfigurationRepository,
        IOptions<VerifyNowOptions> options) : IVerifyNowVerificationService
    {
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
        private static readonly Regex LongNumberPattern = new(@"\b\d{8,}\b", RegexOptions.Compiled);
        private static readonly Regex DataUrlPattern = new(@"data:[^;\s]+;base64,[A-Za-z0-9+/=]+", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private static readonly Regex LongTokenPattern = new(@"\b[A-Za-z0-9+/]{80,}={0,2}\b", RegexOptions.Compiled);
        private readonly VerifyNowOptions options = options.Value;

        public async Task<ResponseDto<VerificationRequestResponseDto>> VerifyDocumentOcrAsync(
            VerifyDocumentOcrRequestDto request,
            CancellationToken cancellationToken = default)
        {
            var checkType = request.DocumentType switch
            {
                "passport" => VerificationCheckType.PassportOcr,
                "drivers_license" => VerificationCheckType.DriversLicenseOcr,
                _ => VerificationCheckType.IdDocumentOcr,
            };

            return await this.RunAsync(
                request.SubjectType,
                request.SubjectId,
                VerificationType.Identity,
                checkType,
                "id_document_verification",
                new { request.DocumentType, request.IssuingCountry, HasFrontImage = !string.IsNullOrWhiteSpace(request.FrontImageBase64), HasBackImage = !string.IsNullOrWhiteSpace(request.BackImageBase64) },
                (idempotencyKey, token) => verifyNowClient.VerifyIdDocumentAsync(request.DocumentType, request.IssuingCountry, request.FrontImageBase64, request.BackImageBase64, idempotencyKey, token),
                cancellationToken);
        }

        public async Task<ResponseDto<VerificationRequestResponseDto>> VerifyPassportAsync(
            VerifyPassportRequestDto request,
            CancellationToken cancellationToken = default)
        {
            var ocr = await this.RunAsync(
                request.SubjectType,
                request.SubjectId,
                VerificationType.Identity,
                VerificationCheckType.PassportOcr,
                "id_document_verification",
                new { request.PassportNumber, request.IssuingCountry, HasFrontImage = true, HasBackImage = !string.IsNullOrWhiteSpace(request.BackImageBase64) },
                (idempotencyKey, token) => verifyNowClient.VerifyIdDocumentAsync("passport", request.IssuingCountry, request.FrontImageBase64, request.BackImageBase64, idempotencyKey, token),
                cancellationToken);

            if (string.IsNullOrWhiteSpace(request.SelfieImageBase64) || string.IsNullOrWhiteSpace(request.ReferenceImageBase64))
            {
                return ocr;
            }

            await this.RunAsync(
                request.SubjectType,
                request.SubjectId,
                VerificationType.Identity,
                VerificationCheckType.PassiveLiveness,
                "passive_liveness",
                new { HasImage = true },
                (idempotencyKey, token) => verifyNowClient.VerifyPassiveLivenessAsync(request.SelfieImageBase64, idempotencyKey, token),
                cancellationToken);

            return await this.RunAsync(
                request.SubjectType,
                request.SubjectId,
                VerificationType.Identity,
                VerificationCheckType.FaceMatchStandard,
                "facematch_standard",
                new { HasSelfie = true, HasReferenceImage = true },
                (idempotencyKey, token) => verifyNowClient.VerifyFaceMatchStandardAsync(request.SelfieImageBase64, request.ReferenceImageBase64, idempotencyKey, token),
                cancellationToken);
        }

        public async Task<ResponseDto<VerificationRequestResponseDto>> VerifyCompanyAsync(
            VerifyCompanyRequestDto request,
            CancellationToken cancellationToken = default)
        {
            if (!await this.IsCheckEnabledAsync(VerificationSubjectType.EmployerCompany, VerificationCheckType.CipcCompanyMatch, cancellationToken))
            {
                return BadRequest("CIPC company match verification is disabled.");
            }

            return await this.RunAsync(
                VerificationSubjectType.EmployerCompany,
                request.EmployerProfileId,
                VerificationType.Business,
                VerificationCheckType.CipcCompanyMatch,
                "cipc_company_match",
                new { request.RegistrationNumber, request.VatNumber, HasSolePropId = !string.IsNullOrWhiteSpace(request.SolePropIdNumber) },
                (idempotencyKey, token) => verifyNowClient.VerifyCipcCompanyMatchAsync(request.RegistrationNumber, request.VatNumber, request.SolePropIdNumber, idempotencyKey, token),
                cancellationToken);
        }

        public async Task<ResponseDto<VerificationRequestResponseDto>> VerifyVehicleAsync(
            VerifyVehicleRequestDto request,
            CancellationToken cancellationToken = default)
        {
            return await this.RunAsync(
                VerificationSubjectType.Vehicle,
                request.VehicleId,
                VerificationType.Vehicle,
                VerificationCheckType.VehicleLookup,
                "vehicle_lookup",
                new { request.RegistrationNumber, HasVin = !string.IsNullOrWhiteSpace(request.Vin) },
                (idempotencyKey, token) => verifyNowClient.VerifyVehicleLookupAsync(request.RegistrationNumber, request.Vin, idempotencyKey, token),
                cancellationToken);
        }

        public async Task<ResponseDto<VerificationRequestResponseDto>> VerifyBankAccountAsync(
            VerifyBankAccountRequestDto request,
            CancellationToken cancellationToken = default)
        {
            return await this.RunAsync(
                request.SubjectType,
                request.SubjectId,
                VerificationType.BankAccount,
                VerificationCheckType.BankAccountVerification,
                "bank_account_verification",
                new { request.Type, request.IdentityType, AccountLast4 = Last4(request.BankAccountNumber), request.BankBranchCode, request.BankAccountType },
                (idempotencyKey, token) => verifyNowClient.VerifyBankAccountAsync(request.Type, request.FirstName, request.Surname, request.IdentityNumber, request.IdentityType, request.BankAccountNumber, request.BankBranchCode, request.BankAccountType, idempotencyKey, token),
                cancellationToken);
        }

        public async Task<ResponseDto<VerificationRequestResponseDto>> RunAmlScreeningAsync(
            AmlScreeningRequestDto request,
            CancellationToken cancellationToken = default)
        {
            return await this.RunAsync(
                request.SubjectType,
                request.SubjectId,
                VerificationType.AmlPep,
                VerificationCheckType.AmlPepScreening,
                "aml_screening",
                new { request.Name, request.Entity, request.Country, request.Dataset },
                (idempotencyKey, token) => verifyNowClient.RunAmlScreeningAsync(request.Name, request.Entity, request.Country, request.Dataset, idempotencyKey, token),
                cancellationToken,
                uncertainResultsRequireManualReview: true);
        }

        private static VerificationRequestResponseDto Map(VerificationRequestEntity request)
        {
            return new VerificationRequestResponseDto
            {
                Id = request.Id,
                SubjectType = request.SubjectType,
                SubjectId = request.SubjectId,
                VerificationType = request.VerificationType,
                Status = request.Status,
                ProviderType = request.ProviderType,
                CheckType = request.CheckType,
                ProviderReportType = request.ProviderReportType,
                ProviderReferenceId = request.ProviderReferenceId,
                ProviderRequestId = request.ProviderRequestId,
                ProviderTransactionId = request.ProviderTransactionId,
                ProviderStatus = request.ProviderStatus,
                ProviderMode = request.ProviderMode,
                SummaryResult = request.SummaryResult,
                FailureReason = request.FailureReason,
                RetryCount = request.RetryCount,
                RequestedAt = request.RequestedAt,
                CompletedAt = request.CompletedAt,
                VerifiedAt = request.VerifiedAt,
                ExpiresAt = request.ExpiresAt,
                IsManualReview = request.IsManualReview,
            };
        }

        private static ResponseDto<VerificationRequestResponseDto> Success(VerificationRequestResponseDto data)
        {
            return new ResponseDto<VerificationRequestResponseDto>
            {
                Data = data,
                Validation = CustomValidation.Successful,
            };
        }

        private static ResponseDto<VerificationRequestResponseDto> BadRequest(string message)
        {
            return new ResponseDto<VerificationRequestResponseDto>
            {
                Validation = new ValidationMessage
                {
                    Code = CustomValidation.BadRequest.Code,
                    Messages = [message],
                },
            };
        }

        private static string CreateIdempotencyKey(
            VerificationSubjectType subjectType,
            int subjectId,
            VerificationCheckType checkType,
            params string?[] values)
        {
            var source = $"verifynow:v1:{subjectType}:{subjectId}:{checkType}:{string.Join(':', values.Select(value => ComputeHash(value ?? string.Empty)))}";
            return ComputeHash(source)[..32].ToLowerInvariant();
        }

        private static string ComputeHash(string value)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(value));
            return Convert.ToHexString(bytes);
        }

        private static string Last4(string value)
        {
            return string.IsNullOrWhiteSpace(value) || value.Length <= 4
                ? value
                : value[^4..];
        }

        private static string SanitizeLogText(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            var sanitized = DataUrlPattern.Replace(value, "[redacted-base64]");
            sanitized = LongTokenPattern.Replace(sanitized, "[redacted-token]");
            sanitized = LongNumberPattern.Replace(sanitized, "[redacted-number]");
            return sanitized.Length <= 1000 ? sanitized : sanitized[..1000];
        }

        private async Task<ResponseDto<VerificationRequestResponseDto>> RunAsync(
            VerificationSubjectType subjectType,
            int subjectId,
            VerificationType verificationType,
            VerificationCheckType checkType,
            string providerReportType,
            object requestMetadata,
            Func<string, CancellationToken, Task<VerificationProviderResult>> providerCall,
            CancellationToken cancellationToken,
            bool uncertainResultsRequireManualReview = true)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null)
            {
                return new ResponseDto<VerificationRequestResponseDto> { Validation = CustomValidation.Unauthorized };
            }

            if (!await this.IsSubjectAccessibleAsync(currentUser, subjectType, subjectId))
            {
                return new ResponseDto<VerificationRequestResponseDto> { Validation = CustomValidation.Forbidden };
            }

            var idempotencyKey = CreateIdempotencyKey(subjectType, subjectId, checkType, providerReportType, JsonSerializer.Serialize(requestMetadata, JsonOptions));
            var existing = await unitOfWork.VerificationRequestRepository.GetAsync(request => request.IdempotencyKey == idempotencyKey);
            if (existing != null && existing.Status is VerificationStatus.Processing or VerificationStatus.Verified or VerificationStatus.RequiresManualReview)
            {
                return Success(Map(existing));
            }

            var previousStatus = existing?.Status;
            var verificationRequest = existing ?? new VerificationRequestEntity
            {
                SubjectType = subjectType,
                SubjectId = subjectId,
                VerificationType = verificationType,
                ProviderType = VerificationProviderType.VerifyNow,
                CheckType = checkType,
                IdempotencyKey = idempotencyKey,
                CreatedUser = currentUser.Id,
                CreatedDate = DateTime.UtcNow,
            };

            verificationRequest.Status = VerificationStatus.Processing;
            verificationRequest.ProviderReportType = providerReportType;
            verificationRequest.ProviderMode = string.IsNullOrWhiteSpace(this.options.Mode) ? "sandbox" : this.options.Mode;
            verificationRequest.RequestJson = JsonSerializer.Serialize(requestMetadata, JsonOptions);
            verificationRequest.RequestedAt = DateTime.UtcNow;
            verificationRequest.UpdatedUser = currentUser.Id;
            verificationRequest.UpdatedDate = DateTime.UtcNow;

            if (existing == null)
            {
                await unitOfWork.VerificationRequestRepository.CreateAsync(verificationRequest, 0, cancellationToken);
                await unitOfWork.Commit(cancellationToken);
            }

            if (previousStatus != VerificationStatus.Processing)
            {
                await auditService.LogAsync(
                    verificationRequest.Id,
                    verificationRequest.SubjectType,
                    verificationRequest.SubjectId,
                    verificationRequest.VerificationType,
                    "VerifyNowRequestStarted",
                    previousStatus,
                    verificationRequest.Status,
                    currentUser.Id,
                    $"VerifyNow {providerReportType} request started.",
                    cancellationToken);
            }

            VerificationProviderResult result;
            try
            {
                result = await providerCall(verificationRequest.IdempotencyKey, cancellationToken);
            }
            catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or OperationCanceledException)
            {
                result = new VerificationProviderResult
                {
                    Success = false,
                    Status = "TemporaryProviderFailure",
                    Message = "VerifyNow request failed temporarily and can be retried with the same idempotency key.",
                    RawJson = "{}",
                    IsTemporaryFailure = true,
                };
            }

            var providerCallStatus = verificationRequest.Status;
            VerifyNowResponseMapper.ApplyProviderResult(verificationRequest, result, uncertainResultsRequireManualReview);
            await this.LogVerifyNowProviderResultAsync(verificationRequest, providerReportType, result, currentUser.Id, cancellationToken);
            if (providerCallStatus != verificationRequest.Status)
            {
                await auditService.LogAsync(
                    verificationRequest.Id,
                    verificationRequest.SubjectType,
                    verificationRequest.SubjectId,
                    verificationRequest.VerificationType,
                    "VerifyNowStatusUpdated",
                    providerCallStatus,
                    verificationRequest.Status,
                    currentUser.Id,
                    SanitizeLogText(result.Message ?? result.Status),
                    cancellationToken);
            }

            await unitOfWork.Commit(cancellationToken);

            return Success(Map(verificationRequest));
        }

        private async Task LogVerifyNowProviderResultAsync(
            VerificationRequestEntity verificationRequest,
            string providerReportType,
            VerificationProviderResult result,
            string actorUserId,
            CancellationToken cancellationToken)
        {
            var summary = SanitizeLogText(result.Message ?? result.Status);
            await unitOfWork.VerificationProviderLogRepository.CreateAsync(
                new VerificationProviderLogEntity
                {
                    VerificationRequest = verificationRequest,
                    ProviderType = VerificationProviderType.VerifyNow,
                    ProviderReferenceId = result.TransactionId ?? result.RequestId ?? string.Empty,
                    ProviderRequestId = result.RequestId,
                    ProviderTransactionId = result.TransactionId,
                    Operation = providerReportType,
                    HttpStatusCode = result.HttpStatusCode,
                    RemainingCredits = result.RemainingCredits,
                    Summary = summary,
                    FailureReason = result.Success ? null : summary,
                    WasSuccessful = result.Success,
                    ActorUserId = actorUserId,
                    OccurredAt = DateTime.UtcNow,
                    CreatedUser = actorUserId,
                    CreatedDate = DateTime.UtcNow,
                },
                0,
                cancellationToken);
        }

        private async Task<bool> IsSubjectAccessibleAsync(Vettly.Entities.Account.ApplicationUserEntity user, VerificationSubjectType subjectType, int subjectId)
        {
            if (user.UserType == UserType.Admin)
            {
                return true;
            }

            return subjectType switch
            {
                VerificationSubjectType.Worker => user.UserType == UserType.Worker && user.Profile?.Id == subjectId,
                VerificationSubjectType.EmployerIndividual or VerificationSubjectType.EmployerCompany =>
                    user.UserType == UserType.Employer && user.EmployerProfile?.Id == subjectId,
                VerificationSubjectType.Vehicle when user.UserType == UserType.Employer =>
                    await unitOfWork.VehicleRepository.GetAsync(vehicle => vehicle.Id == subjectId && vehicle.EmployerProfileId == user.EmployerProfile!.Id, asNoTracking: true) != null,
                _ => false,
            };
        }

        private async Task<bool> IsCheckEnabledAsync(
            VerificationSubjectType subjectType,
            VerificationCheckType checkType,
            CancellationToken cancellationToken)
        {
            var config = await verificationCheckConfigurationRepository.GetBySubjectAndCheckAsync(subjectType, checkType, cancellationToken);
            return config == null || config.IsEnabled;
        }
    }
}
