// <copyright file="WorkerIdentityVerificationService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using System.Security.Cryptography;
    using System.Text;
    using System.Text.Json;
    using System.Text.RegularExpressions;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;
    using Vettly.Entities;
    using Vettly.Entities.Account;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Services;
    using Vettly.Interface.Services.Verification;
    using Vettly.Utilities;

    internal sealed class WorkerIdentityVerificationService(
        ILogger<WorkerIdentityVerificationService> logger,
        IUnitOfWork unitOfWork,
        IDocumentStorageService documentStorageService,
        IEnumerable<IVerificationProvider> providers,
        IVerifyNowClient verifyNowClient,
        IVerificationRetryScheduler retryScheduler,
        ISouthAfricanIdValidator southAfricanIdValidator,
        IVerificationAuditService auditService) : IWorkerIdentityVerificationService
    {
        private const int MaxRetryCount = 3;
        private const int MaxSelfieImageBytes = 5 * 1024 * 1024;
        private const string HomeAffairsReportType = "home_affairs_real_time_idv";
        private static readonly TimeSpan SaIdFreshness = TimeSpan.FromDays(365);
        private static readonly TimeSpan AliveDeathFreshness = TimeSpan.FromDays(30);
        private static readonly TimeSpan FaceMatchFreshness = TimeSpan.FromDays(365);
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
        private static readonly Regex LongNumberPattern = new(@"\b\d{8,}\b", RegexOptions.Compiled);
        private static readonly Regex DataUrlPattern = new(@"data:[^;\s]+;base64,[A-Za-z0-9+/=]+", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private static readonly Regex LongTokenPattern = new(@"\b[A-Za-z0-9+/]{80,}={0,2}\b", RegexOptions.Compiled);

        public async Task<ResponseDto<VerifyWorkerIdentityResponse>> VerifyAsync(
            VerifyWorkerIdentityRequest request,
            CancellationToken cancellationToken = default)
        {
            return await this.VerifySubjectAsync(
                new VerifySubjectIdentityRequest
                {
                    SubjectType = VerificationSubjectType.Worker,
                    SubjectId = request.ProfileId,
                    IdNumber = request.IdNumber,
                },
                cancellationToken);
        }

        public async Task<ResponseDto<VerifyWorkerIdentityResponse>> VerifySubjectAsync(
            VerifySubjectIdentityRequest request,
            CancellationToken cancellationToken = default)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null)
            {
                return new ResponseDto<VerifyWorkerIdentityResponse> { Validation = CustomValidation.Unauthorized };
            }

            var subject = await this.GetSubjectAsync(currentUser, request.SubjectType, request.SubjectId);
            if (subject == null)
            {
                return new ResponseDto<VerifyWorkerIdentityResponse> { Validation = CustomValidation.NotFound };
            }

            if (!subject.IsAccessible)
            {
                return new ResponseDto<VerifyWorkerIdentityResponse> { Validation = CustomValidation.Forbidden };
            }

            if (subject.WorkerProfile != null && !subject.HasSouthAfricanId)
            {
                return BadRequest<VerifyWorkerIdentityResponse>("SA ID verification is only available when HasSouthAfricanId is true.");
            }

            var idValidation = southAfricanIdValidator.Validate(request.IdNumber);
            if (!idValidation.IsValid)
            {
                return BadRequest<VerifyWorkerIdentityResponse>(idValidation.Errors);
            }

            var storedIdValidation = southAfricanIdValidator.Validate(subject.StoredIdNumber);
            if (!string.IsNullOrWhiteSpace(subject.StoredIdNumber) &&
                storedIdValidation.NormalizedIdNumber != idValidation.NormalizedIdNumber)
            {
                return BadRequest<VerifyWorkerIdentityResponse>("Submitted SA ID does not match the saved subject SA ID.");
            }

            SaveSubjectId(subject, idValidation.NormalizedIdNumber);

            var identityHash = ComputeHash(idValidation.NormalizedIdNumber);
            var response = new VerifyWorkerIdentityResponse();

            var (identityRequest, aliveRequest) = await this.GetOrRunIdentityAndAliveAsync(
                subject,
                currentUser.Id,
                idValidation.NormalizedIdNumber,
                identityHash,
                response,
                cancellationToken);

            response.VerificationRequestId = identityRequest.Id;
            response.Status = identityRequest.Status.ToString();
            response.SaIdStatus = identityRequest.Status.ToString();
            response.AliveDeathStatus = aliveRequest.Status.ToString();
            response.LifeStatus = aliveRequest.LifeStatus?.ToString();
            response.DeceasedDate = aliveRequest.DeceasedDate;

            response.Message = identityRequest.Status == VerificationStatus.Verified
                ? $"SA ID verification passed. Alive/death status: {aliveRequest.Status}" +
                    (aliveRequest.LifeStatus.HasValue ? $" ({aliveRequest.LifeStatus})." : ".")
                : identityRequest.SummaryResult;

            return new ResponseDto<VerifyWorkerIdentityResponse>
            {
                Data = response,
                Validation = CustomValidation.Successful,
            };
        }

        public async Task<ResponseDto<VerifyWorkerSelfieResponse>> VerifySelfieAsync(
            VerifyWorkerSelfieRequest request,
            CancellationToken cancellationToken = default)
        {
            return await this.VerifySubjectSelfieAsync(
                new VerifySubjectSelfieRequest
                {
                    SubjectType = VerificationSubjectType.Worker,
                    SubjectId = request.ProfileId,
                    SelfieBase64 = request.SelfieBase64,
                },
                cancellationToken);
        }

        public async Task<ResponseDto<VerifyWorkerSelfieResponse>> VerifySubjectSelfieAsync(
            VerifySubjectSelfieRequest request,
            CancellationToken cancellationToken = default)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null)
            {
                return new ResponseDto<VerifyWorkerSelfieResponse> { Validation = CustomValidation.Unauthorized };
            }

            var subject = await this.GetSubjectAsync(currentUser, request.SubjectType, request.SubjectId);
            if (subject == null)
            {
                return new ResponseDto<VerifyWorkerSelfieResponse> { Validation = CustomValidation.NotFound };
            }

            if (!subject.IsAccessible)
            {
                return new ResponseDto<VerifyWorkerSelfieResponse> { Validation = CustomValidation.Forbidden };
            }

            var idValidation = southAfricanIdValidator.Validate(subject.StoredIdNumber);
            if (!idValidation.IsValid)
            {
                return BadRequest<VerifyWorkerSelfieResponse>("Identity verification must be completed before selfie verification.");
            }

            var identityHash = ComputeHash(idValidation.NormalizedIdNumber);
            var freshIdentity = await this.GetFreshSuccessfulRequestAsync(
                subject.SubjectType, subject.SubjectId, identityHash, VerificationCheckType.SAID, null);
            if (freshIdentity == null)
            {
                return BadRequest<VerifyWorkerSelfieResponse>("Identity verification must be completed before selfie verification.");
            }

            byte[] selfieBytes;
            string contentType;
            try
            {
                (selfieBytes, contentType) = DecodeSelfieImage(request.SelfieBase64);
            }
            catch (FormatException)
            {
                return BadRequest<VerifyWorkerSelfieResponse>("SelfieBase64 is not a valid base64-encoded image.");
            }

            if (selfieBytes.Length == 0 || selfieBytes.Length > MaxSelfieImageBytes)
            {
                return BadRequest<VerifyWorkerSelfieResponse>(
                    $"SelfieBase64 must be no larger than {MaxSelfieImageBytes / (1024 * 1024)}MB when decoded.");
            }

            AttachmentsEntity attachment;
            try
            {
                var extension = contentType.Contains("png", StringComparison.OrdinalIgnoreCase) ? "png" : "jpg";
                var scope = new AttachmentScope("verifications", currentUser.Id, "selfie");
                attachment = await documentStorageService.StoreAsync(
                    $"selfie.{extension}",
                    contentType,
                    selfieBytes.Length,
                    new MemoryStream(selfieBytes),
                    currentUser.Id,
                    scope,
                    cancellationToken);
                await unitOfWork.Commit(cancellationToken);
            }
            catch (InvalidOperationException exception)
            {
                return BadRequest<VerifyWorkerSelfieResponse>(exception.Message);
            }

            var selfieReference = $"attachment:{attachment.Id}";
            var selfieHash = ComputeHash(selfieReference);
            var identityResponse = new VerifyWorkerIdentityResponse();
            var provider = this.GetVerifyNowProvider();

            var faceMatchRequest = await this.GetOrRunCheckAsync(
                subject,
                currentUser.Id,
                VerificationCheckType.FaceMatch,
                idValidation.NormalizedIdNumber,
                identityHash,
                selfieHash,
                selfieReference,
                FaceMatchFreshness,
                (verifyNowProvider, idNumber, idempotencyKey, token) =>
                    verifyNowProvider.VerifyFaceMatchAsync(idNumber, request.SelfieBase64, idempotencyKey, token),
                provider,
                identityResponse,
                cancellationToken);

            return new ResponseDto<VerifyWorkerSelfieResponse>
            {
                Data = new VerifyWorkerSelfieResponse
                {
                    VerificationRequestId = faceMatchRequest.Id,
                    Status = faceMatchRequest.Status.ToString(),
                    Message = faceMatchRequest.SummaryResult,
                    UsedCachedResult = identityResponse.UsedCachedFaceMatchResult,
                },
                Validation = CustomValidation.Successful,
            };
        }

        public async Task<ResponseDto<WorkerVerificationSummaryResponseDto>> GetSummaryAsync(
            int profileId,
            CancellationToken cancellationToken = default)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null)
            {
                return new ResponseDto<WorkerVerificationSummaryResponseDto> { Validation = CustomValidation.Unauthorized };
            }

            var subject = await this.GetSubjectAsync(currentUser, VerificationSubjectType.Worker, profileId);
            if (subject == null)
            {
                return new ResponseDto<WorkerVerificationSummaryResponseDto> { Validation = CustomValidation.NotFound };
            }

            if (!subject.IsAccessible)
            {
                return new ResponseDto<WorkerVerificationSummaryResponseDto> { Validation = CustomValidation.Forbidden };
            }

            var requests = await unitOfWork.VerificationRequestRepository.GetAllAsync(
                request => request.SubjectType == VerificationSubjectType.Worker &&
                    request.SubjectId == profileId &&
                    request.VerificationType == VerificationType.Identity &&
                    request.ProviderType == VerificationProviderType.VerifyNow &&
                    (request.CheckType == VerificationCheckType.SAID ||
                        request.CheckType == VerificationCheckType.AliveDeathStatus ||
                        request.CheckType == VerificationCheckType.FaceMatch),
                asNoTracking: true);

            var identity = requests
                .Where(existing => existing.CheckType == VerificationCheckType.SAID)
                .OrderByDescending(existing => existing.CompletedAt ?? existing.RequestedAt)
                .FirstOrDefault();
            var alive = requests
                .Where(existing => existing.CheckType == VerificationCheckType.AliveDeathStatus)
                .OrderByDescending(existing => existing.CompletedAt ?? existing.RequestedAt)
                .FirstOrDefault();
            var selfie = requests
                .Where(existing => existing.CheckType == VerificationCheckType.FaceMatch)
                .OrderByDescending(existing => existing.CompletedAt ?? existing.RequestedAt)
                .FirstOrDefault();

            var summary = new WorkerVerificationSummaryResponseDto
            {
                ProfileId = profileId,
                Identity = new WorkerVerificationCheckStatusDto
                {
                    Status = identity?.Status.ToString() ?? "NotStarted",
                    VerifiedAt = identity?.VerifiedAt,
                },
                AliveStatus = new WorkerVerificationAliveStatusDto
                {
                    Status = alive?.Status.ToString() ?? "NotStarted",
                    Result = alive?.LifeStatus?.ToString(),
                    CheckedAt = alive?.VerifiedAt ?? alive?.CompletedAt,
                },
                Selfie = new WorkerVerificationCheckStatusDto
                {
                    Status = selfie?.Status.ToString() ?? "NotStarted",
                    VerifiedAt = selfie?.VerifiedAt,
                },
            };
            summary.OverallStatus = ComputeOverallStatus(identity, alive, selfie);

            return new ResponseDto<WorkerVerificationSummaryResponseDto>
            {
                Data = summary,
                Validation = CustomValidation.Successful,
            };
        }

        public async Task RetryAsync(int verificationRequestId, CancellationToken cancellationToken = default)
        {
            var verificationRequest = await unitOfWork.VerificationRequestRepository.GetAsync(
                request => request.Id == verificationRequestId);

            if (verificationRequest == null ||
                verificationRequest.ProviderType != VerificationProviderType.VerifyNow ||
                verificationRequest.Status != VerificationStatus.Processing ||
                verificationRequest.RetryCount >= MaxRetryCount)
            {
                return;
            }

            var subject = await this.GetRetrySubjectAsync(verificationRequest.SubjectType, verificationRequest.SubjectId);
            if (subject == null || !subject.HasSouthAfricanId)
            {
                verificationRequest.Status = VerificationStatus.RequiresManualReview;
                verificationRequest.FailureReason = "Stored VerifyNow request could not be matched to a subject with a South African ID.";
                verificationRequest.CompletedAt = DateTime.UtcNow;
                await unitOfWork.Commit(cancellationToken);
                return;
            }

            var idValidation = southAfricanIdValidator.Validate(subject.StoredIdNumber);
            if (!idValidation.IsValid)
            {
                verificationRequest.Status = VerificationStatus.RequiresResubmission;
                verificationRequest.FailureReason = string.Join(" ", idValidation.Errors);
                verificationRequest.CompletedAt = DateTime.UtcNow;
                await unitOfWork.Commit(cancellationToken);
                return;
            }

            if (verificationRequest.CheckType is VerificationCheckType.SAID or VerificationCheckType.AliveDeathStatus)
            {
                await this.RetryIdentityAndAliveAsync(verificationRequest, idValidation.NormalizedIdNumber, cancellationToken);
                return;
            }

            if (verificationRequest.CheckType == VerificationCheckType.FaceMatch &&
                await this.GetFreshSuccessfulRequestAsync(
                    verificationRequest.SubjectType,
                    verificationRequest.SubjectId,
                    verificationRequest.NormalizedIdentityHash ?? string.Empty,
                    VerificationCheckType.SAID,
                    null) == null)
            {
                verificationRequest.Status = VerificationStatus.RequiresManualReview;
                verificationRequest.FailureReason = $"{verificationRequest.CheckType} retry requires a passed SA ID verification.";
                verificationRequest.CompletedAt = DateTime.UtcNow;
                await unitOfWork.Commit(cancellationToken);
                return;
            }

            var selfieReference = ReadSelfieReference(verificationRequest.RequestJson);
            if (string.IsNullOrWhiteSpace(selfieReference))
            {
                verificationRequest.Status = VerificationStatus.RequiresManualReview;
                verificationRequest.FailureReason = "Stored face match request could not be reconstructed.";
                verificationRequest.CompletedAt = DateTime.UtcNow;
                await unitOfWork.Commit(cancellationToken);
                return;
            }

            var selfieProviderInput = await this.ResolveSelfieProviderInputAsync(selfieReference, verificationRequest.CreatedUser, cancellationToken);
            if (string.IsNullOrWhiteSpace(selfieProviderInput))
            {
                verificationRequest.Status = VerificationStatus.RequiresManualReview;
                verificationRequest.FailureReason = "Stored face match selfie could not be retrieved.";
                verificationRequest.CompletedAt = DateTime.UtcNow;
                await unitOfWork.Commit(cancellationToken);
                return;
            }

            await this.ExecuteProviderCheckAsync(
                verificationRequest,
                idValidation.NormalizedIdNumber,
                this.GetVerifyNowProvider(),
                (provider, idNumber, idempotencyKey, token) => provider.VerifyFaceMatchAsync(idNumber, selfieProviderInput, idempotencyKey, token),
                FaceMatchFreshness,
                "system",
                cancellationToken);
        }

        private static void SaveSubjectId(VerificationSubject subject, string normalizedIdNumber)
        {
            if (subject.WorkerProfile != null)
            {
                subject.WorkerProfile.HasSouthAfricanId = true;
                subject.WorkerProfile.IdentityNumber = normalizedIdNumber;
                subject.WorkerProfile.PassportNumber = string.Empty;
            }

            if (subject.EmployerProfile != null)
            {
                subject.EmployerProfile.HasSouthAfricanId = true;
                subject.EmployerProfile.IdentityNumber = normalizedIdNumber;
            }
        }

        private static void ApplyCommonProviderFields(VerificationRequestEntity verificationRequest, VerificationProviderResult result)
        {
            verificationRequest.ProviderHttpStatusCode = result.HttpStatusCode;
            verificationRequest.ProviderRequestId = result.RequestId;
            verificationRequest.ProviderTransactionId = result.TransactionId;
            verificationRequest.ProviderReferenceId = result.TransactionId ?? result.RequestId;
            verificationRequest.ProviderStatus = result.Status;
            verificationRequest.ResponseJson = result.RawJson;
            verificationRequest.ConfidenceScore = result.ConfidenceScore;
            verificationRequest.ProviderRemainingCredits = result.RemainingCredits;
            verificationRequest.SummaryResult = result.Message;
            verificationRequest.FailureReason = result.Success ? null : result.Message;
        }

        private static void ApplyStatus(VerificationRequestEntity verificationRequest, VerificationProviderResult result, TimeSpan freshness)
        {
            if (result.Success)
            {
                verificationRequest.Status = VerificationStatus.Verified;
                verificationRequest.VerifiedAt = DateTime.UtcNow;
                verificationRequest.CompletedAt = verificationRequest.VerifiedAt;
                verificationRequest.ExpiresAt = verificationRequest.VerifiedAt.Value.Add(freshness);
                return;
            }

            verificationRequest.Status = result.HttpStatusCode switch
            {
                400 => VerificationStatus.Failed,
                401 => VerificationStatus.ProviderUnavailable,
                402 => VerificationStatus.ProviderUnavailable,
                409 => VerificationStatus.RequiresManualReview,
                429 => VerificationStatus.Processing,
                500 => VerificationStatus.Processing,
                _ when result.IsTemporaryFailure => VerificationStatus.Processing,
                _ => VerificationStatus.Failed,
            };

            if (verificationRequest.Status == VerificationStatus.Processing)
            {
                verificationRequest.RetryCount += 1;
                if (verificationRequest.RetryCount >= MaxRetryCount)
                {
                    verificationRequest.Status = VerificationStatus.ProviderUnavailable;
                    verificationRequest.CompletedAt = DateTime.UtcNow;
                    verificationRequest.FailureReason = "VerifyNow did not complete after the retry limit.";
                }

                return;
            }

            verificationRequest.CompletedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Applies a combined <c>home_affairs_real_time_idv</c> result to an AliveDeathStatus row. Unlike
        /// <see cref="ApplyStatus"/>, a successful call marks the check <see cref="VerificationStatus.Verified"/>
        /// regardless of whether the person is alive or deceased: the life-status fact is recorded separately in
        /// <see cref="VerificationRequestEntity.LifeStatus"/> so a deceased result is never conflated with a failed check.
        /// </summary>
        private static void ApplyAliveStatus(VerificationRequestEntity aliveRequest, VerificationProviderResult result, TimeSpan freshness)
        {
            if (result.Success)
            {
                aliveRequest.LifeStatus = result.LifeStatus ?? LifeStatus.Unknown;
                aliveRequest.DeceasedDate = result.DeceasedDate;

                if (aliveRequest.LifeStatus == LifeStatus.Unknown)
                {
                    aliveRequest.Status = VerificationStatus.RequiresManualReview;
                    aliveRequest.CompletedAt = DateTime.UtcNow;
                    aliveRequest.FailureReason = "Home Affairs did not return a conclusive alive/deceased result.";
                    return;
                }

                aliveRequest.Status = VerificationStatus.Verified;
                aliveRequest.VerifiedAt = DateTime.UtcNow;
                aliveRequest.CompletedAt = aliveRequest.VerifiedAt;
                aliveRequest.ExpiresAt = aliveRequest.VerifiedAt.Value.Add(freshness);
                return;
            }

            ApplyStatus(aliveRequest, result, freshness);
        }

        private static string ComputeOverallStatus(
            VerificationRequestEntity? identity,
            VerificationRequestEntity? alive,
            VerificationRequestEntity? selfie)
        {
            if (identity == null)
            {
                return "NotStarted";
            }

            if (identity.Status == VerificationStatus.Failed)
            {
                return "VerificationFailed";
            }

            if (identity.Status != VerificationStatus.Verified)
            {
                return "IdentityPending";
            }

            if (alive == null)
            {
                return "IdentityPending";
            }

            if (alive.Status == VerificationStatus.Failed || alive.LifeStatus == LifeStatus.Deceased)
            {
                return "VerificationFailed";
            }

            if (alive.Status != VerificationStatus.Verified)
            {
                return "IdentityPending";
            }

            if (selfie == null)
            {
                return "SelfiePending";
            }

            if (selfie.Status == VerificationStatus.Failed)
            {
                return "VerificationFailed";
            }

            if (selfie.Status != VerificationStatus.Verified)
            {
                return "SelfiePending";
            }

            return "Verified";
        }

        private static bool CanReuseForRetry(VerificationRequestEntity verificationRequest)
        {
            if (verificationRequest.RetryCount >= MaxRetryCount)
            {
                return false;
            }

            if (verificationRequest.Status == VerificationStatus.ProviderUnavailable)
            {
                return true;
            }

            return verificationRequest.Status == VerificationStatus.Failed &&
                (!verificationRequest.ProviderHttpStatusCode.HasValue ||
                    verificationRequest.ProviderHttpStatusCode is 0 or 429 or >= 500);
        }

        private static void PrepareForRetry(VerificationRequestEntity verificationRequest, string userId)
        {
            verificationRequest.Status = VerificationStatus.Processing;
            verificationRequest.CompletedAt = null;
            verificationRequest.VerifiedAt = null;
            verificationRequest.ExpiresAt = null;
            verificationRequest.FailureReason = null;
            verificationRequest.UpdatedUser = userId;
            verificationRequest.UpdatedDate = DateTime.UtcNow;
        }

        private static string CreateRequestJson(VerificationCheckType checkType, string identityHash, string idNumber, string? selfieReference)
        {
            return CreateRequestJson(ToReportType(checkType), identityHash, idNumber, selfieReference);
        }

        private static string CreateRequestJson(string reportType, string identityHash, string idNumber, string? selfieReference)
        {
            return JsonSerializer.Serialize(
                new
                {
                    reportType,
                    normalizedIdentityHash = identityHash,
                    identityLast4 = idNumber[^4..],
                    maskedIdentity = VerifyNowClient.MaskIdNumber(idNumber),
                    selfieReference,
                },
                JsonOptions);
        }

        private static string? ReadSelfieReference(string? requestJson)
        {
            if (string.IsNullOrWhiteSpace(requestJson))
            {
                return null;
            }

            try
            {
                using var document = JsonDocument.Parse(requestJson);
                return document.RootElement.TryGetProperty("selfieReference", out var value)
                    ? value.GetString()
                    : null;
            }
            catch (JsonException)
            {
                return null;
            }
        }

        private static int? ParseAttachmentId(string selfieReference)
        {
            if (selfieReference.StartsWith("attachment:", StringComparison.OrdinalIgnoreCase))
            {
                return int.TryParse(selfieReference["attachment:".Length..], out var attachmentId)
                    ? attachmentId
                    : null;
            }

            if (selfieReference.StartsWith("selfie-", StringComparison.OrdinalIgnoreCase))
            {
                return int.TryParse(selfieReference["selfie-".Length..], out var attachmentId)
                    ? attachmentId
                    : null;
            }

            return int.TryParse(selfieReference, out var numericAttachmentId)
                ? numericAttachmentId
                : null;
        }

        private static string ToReportType(VerificationCheckType checkType)
        {
            return checkType switch
            {
                VerificationCheckType.AliveDeathStatus => HomeAffairsReportType,
                VerificationCheckType.FaceMatch => "facematch",
                VerificationCheckType.SAID => HomeAffairsReportType,
                _ => "said_verification",
            };
        }

        private static (byte[] Bytes, string ContentType) DecodeSelfieImage(string selfieBase64)
        {
            const string marker = ";base64,";
            var markerIndex = selfieBase64.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
            var contentType = "image/jpeg";
            var payload = selfieBase64;

            if (markerIndex >= 0)
            {
                var prefix = selfieBase64[..markerIndex];
                if (prefix.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
                {
                    contentType = prefix["data:".Length..];
                }

                payload = selfieBase64[(markerIndex + marker.Length)..];
            }

            return (Convert.FromBase64String(payload.Trim()), contentType);
        }

        private static string ComputeHash(string value)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(value));
            return Convert.ToHexString(bytes);
        }

        private static string CreateIdempotencyKey(
            VerificationSubjectType subjectType,
            int subjectId,
            string identityHash,
            VerificationCheckType checkType,
            string? biometricReferenceHash)
        {
            var source = $"verifynow:{GetProviderOperationVersion(checkType)}:{subjectType}:{subjectId}:{checkType}:{identityHash}:{biometricReferenceHash}";
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(source));
            return Convert.ToHexString(bytes)[..32].ToLowerInvariant();
        }

        private static string GetProviderOperationVersion(VerificationCheckType checkType)
        {
            return checkType switch
            {
                VerificationCheckType.AliveDeathStatus => "v2",
                VerificationCheckType.FaceMatch => "v2",
                _ => "v1",
            };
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

        private static bool IsDuplicateKeyException(Exception exception)
        {
            for (var current = exception; current != null; current = current.InnerException)
            {
                var numberProperty = current.GetType().GetProperty("Number");
                if (numberProperty?.GetValue(current) is int number && number is 2601 or 2627)
                {
                    return true;
                }
            }

            return false;
        }

        private static void DetachAddedEntity(VerificationRequestEntity verificationRequest)
        {
            verificationRequest.Id = 0;
        }

        private static void MarkCached(VerifyWorkerIdentityResponse response, VerificationCheckType checkType)
        {
            if (checkType == VerificationCheckType.SAID)
            {
                response.UsedCachedSaIdResult = true;
            }
            else if (checkType == VerificationCheckType.AliveDeathStatus)
            {
                response.UsedCachedAliveDeathResult = true;
            }
            else if (checkType == VerificationCheckType.FaceMatch)
            {
                response.UsedCachedFaceMatchResult = true;
            }
        }

        private static ResponseDto<T> BadRequest<T>(IEnumerable<string> messages)
        {
            return new ResponseDto<T>
            {
                Validation = new ValidationMessage
                {
                    Code = CustomValidation.BadRequest.Code,
                    Messages = messages.ToList(),
                },
            };
        }

        private static ResponseDto<T> BadRequest<T>(string message)
        {
            return BadRequest<T>([message]);
        }

        private IVerificationProvider GetVerifyNowProvider()
        {
            return providers.FirstOrDefault(provider =>
                    string.Equals(provider.ProviderName, "VerifyNow", StringComparison.OrdinalIgnoreCase) &&
                    provider.SupportedCheckTypes.Contains(VerificationCheckType.SAID))
                ?? throw new InvalidOperationException("VerifyNow SA ID verification provider is not registered.");
        }

        private async Task<string?> ResolveSelfieProviderInputAsync(
            string? selfieReference,
            string ownerUserId,
            CancellationToken cancellationToken)
        {
            var attachment = await this.GetSelfieAttachmentAsync(selfieReference, ownerUserId);
            if (attachment == null)
            {
                return null;
            }

            await using var content = await documentStorageService.OpenAsync(attachment, cancellationToken);
            using var memoryStream = new MemoryStream();
            await content.CopyToAsync(memoryStream, cancellationToken);
            var base64 = Convert.ToBase64String(memoryStream.ToArray());

            return $"data:{attachment.Type};base64,{base64}";
        }

        private async Task<AttachmentsEntity?> GetSelfieAttachmentAsync(string? selfieReference, string ownerUserId)
        {
            if (string.IsNullOrWhiteSpace(selfieReference))
            {
                return null;
            }

            var normalized = selfieReference.Trim();
            var attachmentId = ParseAttachmentId(normalized);
            if (attachmentId.HasValue)
            {
                return await unitOfWork.AttachmentsRepository.GetAsync(
                    attachment => attachment.Id == attachmentId.Value && attachment.CreatedUser == ownerUserId,
                    asNoTracking: true);
            }

            return await unitOfWork.AttachmentsRepository.GetAsync(
                attachment => attachment.ObjectKey == normalized && attachment.CreatedUser == ownerUserId,
                asNoTracking: true);
        }

        private async Task<(VerificationRequestEntity Identity, VerificationRequestEntity Alive)> GetOrRunIdentityAndAliveAsync(
            VerificationSubject subject,
            string userId,
            string idNumber,
            string identityHash,
            VerifyWorkerIdentityResponse response,
            CancellationToken cancellationToken)
        {
            var activeIdentity = await this.GetActiveRequestAsync(subject.SubjectType, subject.SubjectId, identityHash, VerificationCheckType.SAID, null);
            var activeAlive = await this.GetActiveRequestAsync(subject.SubjectType, subject.SubjectId, identityHash, VerificationCheckType.AliveDeathStatus, null);
            if (activeIdentity != null && activeAlive != null)
            {
                return (activeIdentity, activeAlive);
            }

            var freshIdentity = await this.GetFreshSuccessfulRequestAsync(subject.SubjectType, subject.SubjectId, identityHash, VerificationCheckType.SAID, null);
            var freshAlive = await this.GetFreshSuccessfulRequestAsync(subject.SubjectType, subject.SubjectId, identityHash, VerificationCheckType.AliveDeathStatus, null);
            if (freshIdentity != null && freshAlive != null)
            {
                MarkCached(response, VerificationCheckType.SAID);
                MarkCached(response, VerificationCheckType.AliveDeathStatus);
                return (freshIdentity, freshAlive);
            }

            return await this.RunIdentityAndAliveCheckAsync(subject, userId, idNumber, identityHash, cancellationToken);
        }

        /// <summary>
        /// Runs (or resumes) the combined VerifyNow <c>home_affairs_real_time_idv</c> check, making at most one
        /// provider call and applying its single result to both the SAID (identity) and AliveDeathStatus (alive/deceased)
        /// verification rows. This is the only place the worker identity flow calls VerifyNow for identity or alive data.
        /// </summary>
        private async Task<(VerificationRequestEntity Identity, VerificationRequestEntity Alive)> RunIdentityAndAliveCheckAsync(
            VerificationSubject subject,
            string userId,
            string idNumber,
            string identityHash,
            CancellationToken cancellationToken)
        {
            var identityKey = CreateIdempotencyKey(subject.SubjectType, subject.SubjectId, identityHash, VerificationCheckType.SAID, null);
            var aliveKey = CreateIdempotencyKey(subject.SubjectType, subject.SubjectId, identityHash, VerificationCheckType.AliveDeathStatus, null);

            var identityRequest = await this.GetOrCreateProcessingRowAsync(
                subject, userId, VerificationCheckType.SAID, HomeAffairsReportType, idNumber, identityHash, identityKey, cancellationToken);
            var aliveRequest = await this.GetOrCreateProcessingRowAsync(
                subject, userId, VerificationCheckType.AliveDeathStatus, HomeAffairsReportType, idNumber, identityHash, aliveKey, cancellationToken);

            if (identityRequest.Status != VerificationStatus.Processing || aliveRequest.Status != VerificationStatus.Processing)
            {
                return (identityRequest, aliveRequest);
            }

            await this.ExecuteCombinedIdentityAliveCallAsync(identityRequest, aliveRequest, idNumber, userId, cancellationToken);
            return (identityRequest, aliveRequest);
        }

        private async Task RetryIdentityAndAliveAsync(
            VerificationRequestEntity verificationRequest,
            string idNumber,
            CancellationToken cancellationToken)
        {
            var siblingCheckType = verificationRequest.CheckType == VerificationCheckType.SAID
                ? VerificationCheckType.AliveDeathStatus
                : VerificationCheckType.SAID;

            var sibling = await unitOfWork.VerificationRequestRepository.GetAsync(existing =>
                existing.SubjectType == verificationRequest.SubjectType &&
                existing.SubjectId == verificationRequest.SubjectId &&
                existing.CheckType == siblingCheckType &&
                existing.NormalizedIdentityHash == verificationRequest.NormalizedIdentityHash &&
                existing.Status == VerificationStatus.Processing);

            if (sibling == null)
            {
                verificationRequest.Status = VerificationStatus.RequiresManualReview;
                verificationRequest.FailureReason = "The paired identity/alive verification request could not be found for retry.";
                verificationRequest.CompletedAt = DateTime.UtcNow;
                await unitOfWork.Commit(cancellationToken);
                return;
            }

            var identityRequest = verificationRequest.CheckType == VerificationCheckType.SAID ? verificationRequest : sibling;
            var aliveRequest = verificationRequest.CheckType == VerificationCheckType.AliveDeathStatus ? verificationRequest : sibling;

            await this.ExecuteCombinedIdentityAliveCallAsync(identityRequest, aliveRequest, idNumber, "system", cancellationToken);
        }

        private async Task<VerificationRequestEntity> GetOrCreateProcessingRowAsync(
            VerificationSubject subject,
            string userId,
            VerificationCheckType checkType,
            string reportType,
            string idNumber,
            string identityHash,
            string idempotencyKey,
            CancellationToken cancellationToken)
        {
            var existingSameRequest = await this.GetRequestByIdempotencyKeyAsync(idempotencyKey);
            if (existingSameRequest != null)
            {
                if (!CanReuseForRetry(existingSameRequest))
                {
                    return existingSameRequest;
                }

                PrepareForRetry(existingSameRequest, userId);
                return existingSameRequest;
            }

            var verificationRequest = new VerificationRequestEntity
            {
                SubjectType = subject.SubjectType,
                SubjectId = subject.SubjectId,
                VerificationType = VerificationType.Identity,
                Status = VerificationStatus.Processing,
                ProviderType = VerificationProviderType.VerifyNow,
                CheckType = checkType,
                ProviderReportType = reportType,
                IdempotencyKey = idempotencyKey,
                NormalizedIdentityHash = identityHash,
                BiometricReferenceHash = null,
                IdentityLast4 = idNumber[^4..],
                RequestJson = CreateRequestJson(reportType, identityHash, idNumber, null),
                RequestedAt = DateTime.UtcNow,
                CreatedUser = userId,
                CreatedDate = DateTime.UtcNow,
            };

            await unitOfWork.VerificationRequestRepository.CreateAsync(verificationRequest, 0, cancellationToken);
            if (!await this.TryCommitNewRequestAsync(verificationRequest, cancellationToken))
            {
                var existingRequest = await this.GetRequestByIdempotencyKeyAsync(idempotencyKey);
                if (existingRequest != null)
                {
                    return existingRequest;
                }

                throw new InvalidOperationException("A duplicate verification request was detected, but the existing request could not be reloaded.");
            }

            await auditService.LogAsync(
                verificationRequest.Id,
                verificationRequest.SubjectType,
                verificationRequest.SubjectId,
                verificationRequest.VerificationType,
                "VerifyNowRequestStarted",
                null,
                verificationRequest.Status,
                userId,
                $"VerifyNow {checkType} request started.",
                cancellationToken);

            return verificationRequest;
        }

        private async Task ExecuteCombinedIdentityAliveCallAsync(
            VerificationRequestEntity identityRequest,
            VerificationRequestEntity aliveRequest,
            string idNumber,
            string userId,
            CancellationToken cancellationToken)
        {
            VerificationProviderResult result;

            try
            {
                result = await verifyNowClient.VerifyIdentityAndAliveAsync(idNumber, identityRequest.IdempotencyKey, cancellationToken);
            }
            catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or OperationCanceledException)
            {
                result = new VerificationProviderResult
                {
                    Success = false,
                    Status = "TemporaryProviderFailure",
                    Message = "VerifyNow request failed temporarily and will be retried.",
                    RawJson = "{}",
                    IsTemporaryFailure = true,
                };
            }

            var identityPreviousStatus = identityRequest.Status;
            var alivePreviousStatus = aliveRequest.Status;

            ApplyCommonProviderFields(identityRequest, result);
            ApplyStatus(identityRequest, result, SaIdFreshness);

            ApplyCommonProviderFields(aliveRequest, result);
            ApplyAliveStatus(aliveRequest, result, AliveDeathFreshness);

            await this.LogVerifyNowProviderResultAsync(identityRequest, result, userId, cancellationToken);
            await this.LogVerifyNowProviderResultAsync(aliveRequest, result, userId, cancellationToken);

            if (identityPreviousStatus != identityRequest.Status)
            {
                await auditService.LogAsync(
                    identityRequest.Id,
                    identityRequest.SubjectType,
                    identityRequest.SubjectId,
                    identityRequest.VerificationType,
                    "VerifyNowStatusUpdated",
                    identityPreviousStatus,
                    identityRequest.Status,
                    userId,
                    SanitizeLogText(result.Message ?? result.Status),
                    cancellationToken);
            }

            if (alivePreviousStatus != aliveRequest.Status)
            {
                await auditService.LogAsync(
                    aliveRequest.Id,
                    aliveRequest.SubjectType,
                    aliveRequest.SubjectId,
                    aliveRequest.VerificationType,
                    "VerifyNowStatusUpdated",
                    alivePreviousStatus,
                    aliveRequest.Status,
                    userId,
                    SanitizeLogText(result.Message ?? result.Status),
                    cancellationToken);
            }

            logger.LogInformation(
                "Combined identity+alive verification completed for requests {IdentityRequestId}/{AliveRequestId} with statuses {IdentityStatus}/{AliveStatus}.",
                identityRequest.Id,
                aliveRequest.Id,
                identityRequest.Status,
                aliveRequest.Status);

            await unitOfWork.Commit(cancellationToken);

            if (identityRequest.Status == VerificationStatus.Processing || aliveRequest.Status == VerificationStatus.Processing)
            {
                await retryScheduler.ScheduleWorkerIdentityRetryAsync(identityRequest.Id, cancellationToken);
            }
        }

        private async Task<bool> TryCommitNewRequestAsync(
            VerificationRequestEntity verificationRequest,
            CancellationToken cancellationToken)
        {
            try
            {
                await unitOfWork.Commit(cancellationToken);
                return true;
            }
            catch (DbUpdateException exception) when (IsDuplicateKeyException(exception))
            {
                logger.LogInformation(
                    exception,
                    "Duplicate VerifyNow verification request detected for idempotency key {IdempotencyKey}; reloading existing request.",
                    verificationRequest.IdempotencyKey);

                DetachAddedEntity(verificationRequest);
                return false;
            }
        }

        private async Task<VerificationRequestEntity> GetOrRunCheckAsync(
            VerificationSubject subject,
            string userId,
            VerificationCheckType checkType,
            string idNumber,
            string identityHash,
            string? biometricReferenceHash,
            string? selfieReference,
            TimeSpan freshness,
            Func<IVerificationProvider, string, string, CancellationToken, Task<VerificationProviderResult>> providerCall,
            IVerificationProvider provider,
            VerifyWorkerIdentityResponse response,
            CancellationToken cancellationToken)
        {
            var activeRequest = await this.GetActiveRequestAsync(subject.SubjectType, subject.SubjectId, identityHash, checkType, biometricReferenceHash);
            if (activeRequest != null)
            {
                return activeRequest;
            }

            var freshRequest = await this.GetFreshSuccessfulRequestAsync(subject.SubjectType, subject.SubjectId, identityHash, checkType, biometricReferenceHash);
            if (freshRequest != null)
            {
                MarkCached(response, checkType);
                return freshRequest;
            }

            if (checkType == VerificationCheckType.FaceMatch &&
                await this.GetFreshSuccessfulRequestAsync(subject.SubjectType, subject.SubjectId, identityHash, VerificationCheckType.SAID, null) == null)
            {
                return new VerificationRequestEntity
                {
                    Id = 0,
                    SubjectType = subject.SubjectType,
                    SubjectId = subject.SubjectId,
                    VerificationType = VerificationType.Identity,
                    ProviderType = VerificationProviderType.VerifyNow,
                    CheckType = checkType,
                    Status = VerificationStatus.RequiresManualReview,
                    SummaryResult = $"{checkType} requires a passed SA ID verification.",
                    CreatedUser = userId,
                    CreatedDate = DateTime.UtcNow,
                };
            }

            var verificationRequest = new VerificationRequestEntity
            {
                SubjectType = subject.SubjectType,
                SubjectId = subject.SubjectId,
                VerificationType = VerificationType.Identity,
                Status = VerificationStatus.Processing,
                ProviderType = VerificationProviderType.VerifyNow,
                CheckType = checkType,
                ProviderReportType = ToReportType(checkType),
                IdempotencyKey = CreateIdempotencyKey(subject.SubjectType, subject.SubjectId, identityHash, checkType, biometricReferenceHash),
                NormalizedIdentityHash = identityHash,
                BiometricReferenceHash = biometricReferenceHash,
                IdentityLast4 = idNumber[^4..],
                RequestJson = CreateRequestJson(checkType, identityHash, idNumber, selfieReference),
                RequestedAt = DateTime.UtcNow,
                CreatedUser = userId,
                CreatedDate = DateTime.UtcNow,
            };

            var existingSameRequest = await this.GetRequestByIdempotencyKeyAsync(verificationRequest.IdempotencyKey);
            if (existingSameRequest != null)
            {
                if (!CanReuseForRetry(existingSameRequest))
                {
                    return existingSameRequest;
                }

                PrepareForRetry(existingSameRequest, userId);
                await this.ExecuteProviderCheckAsync(existingSameRequest, idNumber, provider, providerCall, freshness, userId, cancellationToken);
                return existingSameRequest;
            }

            await unitOfWork.VerificationRequestRepository.CreateAsync(verificationRequest, 0, cancellationToken);
            if (!await this.TryCommitNewRequestAsync(verificationRequest, cancellationToken))
            {
                var existingRequest = await this.GetRequestByIdempotencyKeyAsync(verificationRequest.IdempotencyKey);
                if (existingRequest != null)
                {
                    return existingRequest;
                }

                throw new InvalidOperationException("A duplicate verification request was detected, but the existing request could not be reloaded.");
            }

            await auditService.LogAsync(
                verificationRequest.Id,
                verificationRequest.SubjectType,
                verificationRequest.SubjectId,
                verificationRequest.VerificationType,
                "VerifyNowRequestStarted",
                null,
                verificationRequest.Status,
                userId,
                $"VerifyNow {checkType} request started.",
                cancellationToken);
            await this.ExecuteProviderCheckAsync(verificationRequest, idNumber, provider, providerCall, freshness, userId, cancellationToken);
            return verificationRequest;
        }

        private async Task ExecuteProviderCheckAsync(
            VerificationRequestEntity verificationRequest,
            string idNumber,
            IVerificationProvider provider,
            Func<IVerificationProvider, string, string, CancellationToken, Task<VerificationProviderResult>> providerCall,
            TimeSpan freshness,
            string userId,
            CancellationToken cancellationToken)
        {
            VerificationProviderResult result;

            try
            {
                result = await providerCall(provider, idNumber, verificationRequest.IdempotencyKey, cancellationToken);
            }
            catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or OperationCanceledException)
            {
                result = new VerificationProviderResult
                {
                    Success = false,
                    Status = "TemporaryProviderFailure",
                    Message = "VerifyNow request failed temporarily and will be retried.",
                    RawJson = "{}",
                    IsTemporaryFailure = true,
                };
            }

            ApplyCommonProviderFields(verificationRequest, result);

            var providerCallStatus = verificationRequest.Status;
            ApplyStatus(verificationRequest, result, freshness);
            await this.LogVerifyNowProviderResultAsync(verificationRequest, result, userId, cancellationToken);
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
                    userId,
                    SanitizeLogText(result.Message ?? result.Status),
                    cancellationToken);
            }

            logger.LogInformation(
                "Verification completed for request {VerificationRequestId} with status {Status}.",
                verificationRequest.Id,
                verificationRequest.Status);

            await unitOfWork.Commit(cancellationToken);

            if (verificationRequest.Status == VerificationStatus.Processing && verificationRequest.RetryCount < MaxRetryCount)
            {
                await retryScheduler.ScheduleWorkerIdentityRetryAsync(verificationRequest.Id, cancellationToken);
            }
        }

        private async Task LogVerifyNowProviderResultAsync(
            VerificationRequestEntity verificationRequest,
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
                    Operation = verificationRequest.ProviderReportType ?? verificationRequest.CheckType?.ToString() ?? verificationRequest.VerificationType.ToString(),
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

        private async Task<VerificationRequestEntity?> GetActiveRequestAsync(
            VerificationSubjectType subjectType,
            int subjectId,
            string identityHash,
            VerificationCheckType checkType,
            string? biometricReferenceHash)
        {
            return await unitOfWork.VerificationRequestRepository.GetAsync(existing =>
                existing.SubjectType == subjectType &&
                existing.SubjectId == subjectId &&
                existing.VerificationType == VerificationType.Identity &&
                existing.ProviderType == VerificationProviderType.VerifyNow &&
                existing.CheckType == checkType &&
                existing.NormalizedIdentityHash == identityHash &&
                existing.BiometricReferenceHash == biometricReferenceHash &&
                (existing.Status == VerificationStatus.Processing ||
                    existing.Status == VerificationStatus.InProgress ||
                    existing.Status == VerificationStatus.Submitted));
        }

        private async Task<VerificationRequestEntity?> GetRequestByIdempotencyKeyAsync(string idempotencyKey)
        {
            return await unitOfWork.VerificationRequestRepository.GetAsync(existing =>
                existing.IdempotencyKey == idempotencyKey);
        }

        private async Task<VerificationRequestEntity?> GetFreshSuccessfulRequestAsync(
            VerificationSubjectType subjectType,
            int subjectId,
            string identityHash,
            VerificationCheckType checkType,
            string? biometricReferenceHash)
        {
            var now = DateTime.UtcNow;
            var requests = await unitOfWork.VerificationRequestRepository.GetAllAsync(
                existing => existing.SubjectType == subjectType &&
                    existing.SubjectId == subjectId &&
                    existing.VerificationType == VerificationType.Identity &&
                    existing.ProviderType == VerificationProviderType.VerifyNow &&
                    existing.CheckType == checkType &&
                    existing.NormalizedIdentityHash == identityHash &&
                    existing.BiometricReferenceHash == biometricReferenceHash &&
                    existing.Status == VerificationStatus.Verified &&
                    existing.ExpiresAt.HasValue &&
                    existing.ExpiresAt.Value > now,
                asNoTracking: false);

            return requests
                .OrderByDescending(existing => existing.VerifiedAt ?? existing.CompletedAt ?? existing.CreatedDate)
                .FirstOrDefault();
        }

        private async Task<VerificationSubject?> GetSubjectAsync(
            ApplicationUserEntity currentUser,
            VerificationSubjectType subjectType,
            int subjectId)
        {
            if (subjectType == VerificationSubjectType.Worker)
            {
                var profile = await unitOfWork.ProfileRepository.GetAsync(profile => profile.Id == subjectId);
                return profile == null
                    ? null
                    : new VerificationSubject(subjectType, profile.Id, profile.UserId, profile.HasSouthAfricanId, profile.IdentityNumber, currentUser.UserType == UserType.Admin || profile.UserId == currentUser.Id, profile, null);
            }

            if (subjectType == VerificationSubjectType.EmployerIndividual)
            {
                var employer = await unitOfWork.EmployerProfileRepository.GetAsync(profile => profile.Id == subjectId);
                return employer == null
                    ? null
                    : new VerificationSubject(subjectType, employer.Id, employer.UserId, employer.HasSouthAfricanId, employer.IdentityNumber, (currentUser.UserType == UserType.Admin || employer.UserId == currentUser.Id) && employer.EmployerType == EmployerType.Individual, null, employer);
            }

            return null;
        }

        private async Task<VerificationSubject?> GetRetrySubjectAsync(VerificationSubjectType subjectType, int subjectId)
        {
            if (subjectType == VerificationSubjectType.Worker)
            {
                var profile = await unitOfWork.ProfileRepository.GetAsync(profile => profile.Id == subjectId);
                return profile == null
                    ? null
                    : new VerificationSubject(subjectType, profile.Id, profile.UserId, profile.HasSouthAfricanId, profile.IdentityNumber, true, profile, null);
            }

            if (subjectType == VerificationSubjectType.EmployerIndividual)
            {
                var employer = await unitOfWork.EmployerProfileRepository.GetAsync(profile => profile.Id == subjectId);
                return employer == null
                    ? null
                    : new VerificationSubject(subjectType, employer.Id, employer.UserId, employer.HasSouthAfricanId, employer.IdentityNumber, true, null, employer);
            }

            return null;
        }

        private sealed record VerificationSubject(
            VerificationSubjectType SubjectType,
            int SubjectId,
            string OwnerUserId,
            bool HasSouthAfricanId,
            string StoredIdNumber,
            bool IsAccessible,
            WorkerProfileEntity? WorkerProfile,
            EmployerProfileEntity? EmployerProfile);
    }
}
