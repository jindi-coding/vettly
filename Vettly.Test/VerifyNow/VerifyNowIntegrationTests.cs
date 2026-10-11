// <copyright file="VerifyNowIntegrationTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.VerifyNow
{
    using System.Net;
    using System.Text;
    using FluentValidation.TestHelper;
    using Microsoft.Extensions.Logging.Abstractions;
    using Microsoft.Extensions.Options;
    using Vettly.Dto.Configuration;
    using Vettly.Dto.Requests;
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Services.Verification;
    using Vettly.Service;
    using Vettly.Validations.Requests;

    /// <summary>
    /// Covers VerifyNow request validation, provider client mapping, and the admin-facing verification
    /// workflows (transactions, reconcile, retry, restart) built on top of the VerifyNow integration.
    /// </summary>
    public class VerifyNowIntegrationTests
    {
        /// <summary>Verifies that a well-formed South African ID verification request passes validation.</summary>
        [Fact]
        public void Validator_AcceptsValidSaIdRequest()
        {
            var validator = new VerifyWorkerIdentityRequestValidator();

            var result = validator.TestValidate(new VerifyWorkerIdentityRequest
            {
                ProfileId = 12,
                IdNumber = "8001015009087",
            });

            result.ShouldNotHaveAnyValidationErrors();
        }

        /// <summary>Verifies that an invalid profile identifier or ID number fails validation.</summary>
        /// <param name="profileId">The profile identifier to validate.</param>
        /// <param name="idNumber">The ID number to validate.</param>
        [Theory]
        [InlineData(0, "8001015009087")]
        [InlineData(1, "")]
        [InlineData(1, "8001015009087800101500908780010150090878001015009087")]
        public void Validator_RejectsInvalidSaIdRequest(int profileId, string idNumber)
        {
            var validator = new VerifyWorkerIdentityRequestValidator();

            var result = validator.TestValidate(new VerifyWorkerIdentityRequest
            {
                ProfileId = profileId,
                IdNumber = idNumber,
            });

            Assert.False(result.IsValid);
        }

        /// <summary>Verifies that subject identity validation allows workers and individual employers but rejects company employers.</summary>
        [Fact]
        public void SubjectValidator_AllowsOnlyWorkerAndIndividualEmployer()
        {
            var validator = new VerifySubjectIdentityRequestValidator();

            var worker = validator.TestValidate(new VerifySubjectIdentityRequest
            {
                SubjectType = VerificationSubjectType.Worker,
                SubjectId = 12,
                IdNumber = "8001015009087",
            });
            var individualEmployer = validator.TestValidate(new VerifySubjectIdentityRequest
            {
                SubjectType = VerificationSubjectType.EmployerIndividual,
                SubjectId = 7,
                IdNumber = "8001015009087",
                SelfieReference = "selfie/blob/1",
            });
            var companyEmployer = validator.TestValidate(new VerifySubjectIdentityRequest
            {
                SubjectType = VerificationSubjectType.EmployerCompany,
                SubjectId = 7,
                IdNumber = "8001015009087",
            });

            worker.ShouldNotHaveAnyValidationErrors();
            individualEmployer.ShouldNotHaveAnyValidationErrors();
            companyEmployer.ShouldHaveValidationErrorFor(request => request.SubjectType);
        }

        /// <summary>Verifies that the worker identity verification service validates locally and checks for cached results before making a paid provider call.</summary>
        [Fact]
        public void WorkerIdentityVerificationService_GatesPaidCallsBehindLocalValidationAndCache()
        {
            var source = File.ReadAllText(GetServicePath());

            Assert.Contains("southAfricanIdValidator.Validate(request.IdNumber)", source);
            Assert.Contains("if (!idValidation.IsValid)", source);
            Assert.Contains("return BadRequest<VerifyWorkerIdentityResponse>(idValidation.Errors);", source);
            Assert.Contains("GetActiveRequestAsync", source);
            Assert.Contains("GetFreshSuccessfulRequestAsync", source);
            Assert.Contains("MarkCached(response, checkType)", source);
            Assert.Contains("NormalizedIdentityHash = identityHash", source);
            Assert.Contains("IdentityLast4 = idNumber[^4..]", source);
            Assert.Contains("RequestJson = CreateRequestJson", source);
            Assert.Contains("ProviderRequestId = result.RequestId", source);
            Assert.Contains("ProviderTransactionId = result.TransactionId", source);
            Assert.DoesNotContain("NormalizedIdentityHash = idNumber", source);
        }

        /// <summary>Verifies that the worker identity verification service handles duplicate-key races on idempotency and classifies transient provider failures as retryable.</summary>
        [Fact]
        public void WorkerIdentityVerificationService_HandlesDuplicateIdempotencyRaceAndRetryableFailures()
        {
            var source = File.ReadAllText(GetServicePath());

            Assert.Contains("catch (DbUpdateException exception) when (IsDuplicateKeyException(exception))", source);
            Assert.Contains("number is 2601 or 2627", source);
            Assert.Contains("GetRequestByIdempotencyKeyAsync", source);
            Assert.Contains("CanReuseForRetry(existingSameRequest)", source);
            Assert.Contains("PrepareForRetry(existingSameRequest", source);
            Assert.Contains("VerificationStatus.ProviderUnavailable", source);
            Assert.Contains("ProviderHttpStatusCode is 0 or 429 or >= 500", source);
            Assert.Contains("GetProviderOperationVersion(checkType)", source);
            Assert.Contains("VerificationCheckType.AliveDeathStatus => \"v2\"", source);
            Assert.Contains("VerificationCheckType.FaceMatch => \"v2\"", source);
            Assert.Contains("_ => \"v1\"", source);
        }

        /// <summary>Verifies that identity and alive/deceased status are both obtained from a single combined VerifyNow call, and that face-match checks still require a previously passed SA ID verification.</summary>
        [Fact]
        public void WorkerIdentityVerificationService_RunsIdentityAndAliveInOneCallAndGatesFaceMatchOnPassedSaid()
        {
            var source = File.ReadAllText(GetServicePath());

            Assert.Contains("VerifyIdentityAndAliveAsync", source);
            Assert.Contains("ExecuteCombinedIdentityAliveCallAsync", source);
            Assert.DoesNotContain("VerifySaIdAsync", source);
            Assert.DoesNotContain("VerifyAliveDeathStatusAsync", source);
            Assert.Contains("checkType == VerificationCheckType.FaceMatch &&", source);
            Assert.Contains("requires a passed SA ID verification", source);
        }

        /// <summary>Verifies that the combined identity+alive check persists the alive/deceased fact independently of the technical check status, so a deceased result is never conflated with a failed check.</summary>
        [Fact]
        public void WorkerIdentityVerificationService_RecordsLifeStatusIndependentlyOfCheckStatus()
        {
            var source = File.ReadAllText(GetServicePath());

            Assert.Contains("private static void ApplyAliveStatus(VerificationRequestEntity aliveRequest, VerificationProviderResult result, TimeSpan freshness)", source);
            Assert.Contains("aliveRequest.LifeStatus = result.LifeStatus ?? LifeStatus.Unknown;", source);
            Assert.Contains("aliveRequest.Status = VerificationStatus.Verified;", ExtractApplyAliveStatusMethod(source));
        }

        /// <summary>Verifies that selfie face-match verification is a distinct application operation from identity verification, using its own idempotency key and requiring a completed identity check first.</summary>
        [Fact]
        public void WorkerIdentityVerificationService_TreatsSelfieAsASeparateOperationFromIdentity()
        {
            var source = File.ReadAllText(GetServicePath());
            var controller = File.ReadAllText(GetWorkerControllerPath());
            var serviceInterface = File.ReadAllText(GetServiceInterfacePath());

            Assert.Contains("VerifySelfieAsync", serviceInterface);
            Assert.Contains("VerifySubjectSelfieAsync", serviceInterface);
            Assert.Contains("public async Task<ResponseDto<VerifyWorkerSelfieResponse>> VerifySubjectSelfieAsync(", source);
            Assert.Contains("Identity verification must be completed before selfie verification.", source);
            Assert.Contains("[HttpPost(\"selfie\")]", controller);
            Assert.Contains("[HttpPost(\"identity\")]", controller);
        }

        /// <summary>Verifies that the consolidated worker verification summary derives its overall status from the latest identity, alive, and selfie checks, treating a deceased result as a verification failure even when identity and selfie both passed.</summary>
        [Fact]
        public void WorkerIdentityVerificationService_ComputesOverallStatusFromLatestChecks()
        {
            var source = File.ReadAllText(GetServicePath());

            Assert.Contains("private static string ComputeOverallStatus(", source);
            Assert.Contains("alive.LifeStatus == LifeStatus.Deceased", source);
            Assert.Contains("return \"Verified\";", source);
            Assert.Contains("return \"SelfiePending\";", source);
            Assert.Contains("return \"IdentityPending\";", source);
        }

        /// <summary>Verifies that the VerifyNow client maps provider HTTP status codes to the expected success flag and status text.</summary>
        /// <param name="statusCode">The HTTP status code returned by the provider.</param>
        /// <param name="expectedSuccess">Whether the mapped result should be considered successful.</param>
        /// <param name="expectedStatus">The expected mapped status text.</param>
        /// <returns>A task representing the asynchronous test.</returns>
        [Theory]
        [InlineData(HttpStatusCode.OK, true, "OK")]
        [InlineData(HttpStatusCode.BadRequest, false, "BadRequest")]
        [InlineData(HttpStatusCode.Unauthorized, false, "Unauthorized")]
        [InlineData(HttpStatusCode.PaymentRequired, false, "PaymentRequired")]
        [InlineData(HttpStatusCode.TooManyRequests, false, "TooManyRequests")]
        public async Task VerifyNowClient_MapsProviderResponses(HttpStatusCode statusCode, bool expectedSuccess, string expectedStatus)
        {
            var handler = new CapturingHandler(statusCode, """{"requestId":"req_1","transaction_id":"txn_1","message":"done"}""");
            var client = CreateClient(handler);

            var result = await client.VerifySaIdAsync("8001015009087", "idem-1");

            Assert.Equal(expectedSuccess, result.Success);
            Assert.Equal(expectedStatus, result.Status);
            Assert.Equal((int)statusCode, result.HttpStatusCode);
            Assert.Equal("req_1", result.RequestId);
            Assert.Equal("txn_1", result.TransactionId);
            Assert.Equal("idem-1", handler.IdempotencyKey);
        }

        /// <summary>Verifies that the VerifyNow client sends the configured API key as a request header without leaking it back in the response.</summary>
        /// <returns>A task representing the asynchronous test.</returns>
        [Fact]
        public async Task VerifyNowClient_SendsApiKeyHeaderWithoutReturningSecret()
        {
            var handler = new CapturingHandler(HttpStatusCode.OK, """{"message":"ok"}""");
            var client = CreateClient(handler, apiKey: "secret-key");

            var result = await client.VerifySaIdAsync("8001015009087", "idem-2");

            Assert.Equal("secret-key", handler.ApiKey);
            Assert.DoesNotContain("secret-key", result.RawJson);
            Assert.DoesNotContain("secret-key", result.Message ?? string.Empty);
        }

        /// <summary>Verifies that the VerifyNow client short-circuits with an ApiKeyMissing error instead of calling the provider when no API key is configured.</summary>
        /// <returns>A task representing the asynchronous test.</returns>
        [Fact]
        public async Task VerifyNowClient_DoesNotSendProviderRequestWhenApiKeyIsMissing()
        {
            var previousApiKey = Environment.GetEnvironmentVariable("VERIFYNOW_API_KEY");
            var previousConfigApiKey = Environment.GetEnvironmentVariable("Values__VerifyNow__ApiKey");
            try
            {
                Environment.SetEnvironmentVariable("VERIFYNOW_API_KEY", null);
                Environment.SetEnvironmentVariable("Values__VerifyNow__ApiKey", null);
                var handler = new CapturingHandler(HttpStatusCode.OK, """{"message":"ok"}""");
                var client = CreateClient(handler, apiKey: string.Empty);

                var result = await client.VerifySaIdAsync("8001015009087", "idem-missing-key");

                Assert.False(result.Success);
                Assert.Equal("ApiKeyMissing", result.Status);
                Assert.Equal(401, result.HttpStatusCode);
                Assert.Equal("VerifyNow API key is not configured.", result.Message);
                Assert.Null(handler.RequestPath);
            }
            finally
            {
                Environment.SetEnvironmentVariable("VERIFYNOW_API_KEY", previousApiKey);
                Environment.SetEnvironmentVariable("Values__VerifyNow__ApiKey", previousConfigApiKey);
            }
        }

        /// <summary>Verifies that the worker identity verification service maps temporary provider failures (429/500) to a retryable processing status and schedules a retry.</summary>
        [Fact]
        public void WorkerIdentityVerificationService_MapsTemporaryFailuresToRetry()
        {
            var source = File.ReadAllText(GetServicePath());

            Assert.Contains("429 => VerificationStatus.Processing", source);
            Assert.Contains("500 => VerificationStatus.Processing", source);
            Assert.Contains("ScheduleWorkerIdentityRetryAsync", source);
            Assert.Contains("CreateIdempotencyKey", source);
            Assert.Contains("VerifyNowClient.MaskIdNumber", source);
        }

        /// <summary>Verifies that the VerifyNow verification service sends the persisted idempotency key to the provider rather than recomputing one.</summary>
        [Fact]
        public void VerifyNowVerificationService_SendsPersistedIdempotencyKeyToProvider()
        {
            var source = File.ReadAllText(GetVerifyNowVerificationServicePath());

            Assert.Contains("Func<string, CancellationToken, Task<VerificationProviderResult>> providerCall", source);
            Assert.Contains("result = await providerCall(verificationRequest.IdempotencyKey, cancellationToken);", source);
            Assert.DoesNotContain("CreateIdempotencyKey(request.SubjectType", source);
            Assert.DoesNotContain("CreateIdempotencyKey(VerificationSubjectType", source);
        }

        /// <summary>Verifies that the VerifyNow verification service derives a stable idempotency key from the request payload and persists it alongside the request JSON.</summary>
        [Fact]
        public void VerifyNowVerificationService_KeepsStoredIdempotencyKeyStableForPayload()
        {
            var source = File.ReadAllText(GetVerifyNowVerificationServicePath());

            Assert.Contains("var idempotencyKey = CreateIdempotencyKey(subjectType, subjectId, checkType, providerReportType, JsonSerializer.Serialize(requestMetadata, JsonOptions));", source);
            Assert.Contains("IdempotencyKey = idempotencyKey", source);
            Assert.Contains("RequestJson = JsonSerializer.Serialize(requestMetadata, JsonOptions)", source);
        }

        /// <summary>Verifies that the admin VerifyNow transaction, reconcile, retry, and restart operations are exposed as admin-only endpoints backed by the corresponding service methods.</summary>
        [Fact]
        public void AdminVerifyNowOperations_AreExposedAsAdminOnlyEndpoints()
        {
            var controller = File.ReadAllText(GetAdminVerificationsControllerPath());
            var serviceInterface = File.ReadAllText(GetVerificationServiceInterfacePath());

            Assert.Contains("[Authorize(Policy = AuthPolicyConstants.AdminOnly)]", controller);
            Assert.Contains("[HttpGet(\"{id:int}/transactions\")]", controller);
            Assert.Contains("[HttpPost(\"{id:int}/reconcile\")]", controller);
            Assert.Contains("[HttpPost(\"{id:int}/retry\")]", controller);
            Assert.Contains("[HttpPost(\"{id:int}/restart\")]", controller);
            Assert.Contains("GetAdminTransactionsAsync", serviceInterface);
            Assert.Contains("ReconcileAdminVerificationAsync", serviceInterface);
            Assert.Contains("RetryAdminVerificationAsync", serviceInterface);
            Assert.Contains("RestartAdminVerificationAsync", serviceInterface);
        }

        /// <summary>Verifies that the admin verification check configuration CRUD endpoints exist and that the service supports disabling both individual checks and their active state.</summary>
        [Fact]
        public void AdminVerificationCheckConfigurationEndpoints_AreExposed()
        {
            var controller = File.ReadAllText(GetAdminVerificationCheckConfigurationsControllerPath());
            var service = File.ReadAllText(GetVerificationCheckConfigurationServicePath());

            Assert.Contains("[Route(\"api/v1/admin/verification-check-configurations\")]", controller);
            Assert.Contains("[HttpGet]", controller);
            Assert.Contains("[HttpPost]", controller);
            Assert.Contains("[HttpPut(\"{id:int}\")]", controller);
            Assert.Contains("[HttpDelete(\"{id:int}\")]", controller);
            Assert.Contains("IsActive = false", service);
            Assert.Contains("IsEnabled = false", service);
        }

        /// <summary>Verifies that the employer company verification summary only reflects checks that are enabled by configuration, reporting disabled checks as "Disabled" rather than omitting director identity status.</summary>
        [Fact]
        public void EmployerCompanySummary_UsesEnabledCheckConfiguration()
        {
            var service = File.ReadAllText(GetVerificationServicePath());

            Assert.Contains("GetEnabledBySubjectTypesAsync", service);
            Assert.Contains("BuildSummaryWithConfigurations", service);
            Assert.Contains("CompanyCipcStatus = IsEnabled(enabledConfigs, VerificationSubjectType.EmployerCompany, VerificationCheckType.CipcCompanyMatch) ? StatusName(companyCipc) : \"Disabled\"", service);
            Assert.Contains("CompanyDocumentStatus = IsEnabled(enabledConfigs, VerificationSubjectType.EmployerCompany, VerificationCheckType.ManualDocumentReview) ? companyDocumentStatus : \"Disabled\"", service);
            Assert.DoesNotContain("DirectorIdentityStatus", service);
            Assert.Contains("requirements.Where(requirement => requirement.IsMissing).ToList()", service);
        }

        /// <summary>Verifies that optional configured verification checks are excluded from the mandatory-progress calculation so they cannot block a required-only completion.</summary>
        [Fact]
        public void EmployerCompanySummary_OptionalConfiguredChecksDoNotBlockRequiredProgress()
        {
            var service = File.ReadAllText(GetVerificationServicePath());

            Assert.Contains("requirement.IsMandatory = config.IsRequired", service);
            Assert.Contains("requirement.IsMissing = config.IsRequired && !requirement.IsCompleted", service);
            Assert.Contains("var required = requirements.Where(requirement => requirement.IsMandatory).ToList();", service);
            Assert.Contains("var progressRequirements = required.Count > 0 ? required : requirements.ToList();", service);
        }

        /// <summary>Verifies that the VerifyNow verification service refuses to start a check that has been disabled by configuration.</summary>
        [Fact]
        public void VerifyNowVerificationService_DoesNotStartDisabledConfiguredChecks()
        {
            var service = File.ReadAllText(GetVerifyNowVerificationServicePath());

            Assert.Contains("IsCheckEnabledAsync", service);
            Assert.Contains("CIPC company match verification is disabled.", service);
            Assert.DoesNotContain("Director verification checks are disabled.", service);
            Assert.Contains("GetBySubjectAndCheckAsync(subjectType, checkType", service);
            Assert.Contains("return config == null || config.IsEnabled;", service);
        }

        /// <summary>Verifies that VerifyNow provider calls write sanitized provider and audit log entries without persisting raw payloads, request JSON, idempotency keys, or API keys.</summary>
        [Fact]
        public void VerifyNowProviderCalls_WriteSanitizedProviderAndAuditLogs()
        {
            var verifyNowService = File.ReadAllText(GetVerifyNowVerificationServicePath());
            var workerService = File.ReadAllText(GetServicePath());
            var providerLogEntity = File.ReadAllText(GetProviderLogEntityPath());

            Assert.Contains("LogVerifyNowProviderResultAsync", verifyNowService);
            Assert.Contains("LogVerifyNowProviderResultAsync", workerService);
            Assert.Contains("VerificationProviderLogEntity", verifyNowService);
            Assert.Contains("VerificationProviderLogEntity", workerService);
            Assert.Contains("HttpStatusCode = result.HttpStatusCode", verifyNowService);
            Assert.Contains("ProviderRequestId = result.RequestId", verifyNowService);
            Assert.Contains("ProviderTransactionId = result.TransactionId", verifyNowService);
            Assert.Contains("RemainingCredits = result.RemainingCredits", verifyNowService);
            Assert.Contains("WasSuccessful = result.Success", verifyNowService);
            Assert.Contains("ActorUserId = actorUserId", verifyNowService);
            Assert.Contains("VerifyNowRequestStarted", verifyNowService);
            Assert.Contains("VerifyNowStatusUpdated", verifyNowService);
            Assert.Contains("SanitizeLogText", verifyNowService);
            Assert.Contains("SanitizeLogText", workerService);
            Assert.Contains("public int? HttpStatusCode", providerLogEntity);
            Assert.Contains("public string? ProviderRequestId", providerLogEntity);
            Assert.Contains("public string? ProviderTransactionId", providerLogEntity);
            Assert.Contains("public decimal? RemainingCredits", providerLogEntity);
            Assert.Contains("public string ActorUserId", providerLogEntity);
            Assert.DoesNotContain("RawJson", ExtractVerifyNowProviderLogMethod(verifyNowService));
            Assert.DoesNotContain("RequestJson", ExtractVerifyNowProviderLogMethod(verifyNowService));
            Assert.DoesNotContain("IdempotencyKey", ExtractVerifyNowProviderLogMethod(verifyNowService));
            Assert.DoesNotContain("ApiKey", ExtractVerifyNowProviderLogMethod(verifyNowService));
        }

        /// <summary>Verifies that admin verification transaction history returns provider and audit logs ordered newest-first, without exposing raw payloads or secrets.</summary>
        [Fact]
        public void AdminVerificationTransactions_ReturnLogsNewestFirstWithoutRawPayloads()
        {
            var service = File.ReadAllText(GetVerificationServicePath());
            var responseDto = File.ReadAllText(GetTransactionHistoryResponsePath());

            Assert.Contains("GetAdminTransactionsAsync", service);
            Assert.Contains("OrderByDescending(log => log.OccurredAt)", service);
            Assert.Contains("ThenByDescending(log => log.Id)", service);
            Assert.Contains("ProviderLogs = providerLogs", service);
            Assert.Contains("AuditLogs = auditLogs", service);
            Assert.Contains("VerificationProviderLogResponseDto", responseDto);
            Assert.Contains("VerificationAuditLogResponseDto", responseDto);
            Assert.DoesNotContain("RawJson", responseDto);
            Assert.DoesNotContain("RequestJson", responseDto);
            Assert.DoesNotContain("IdempotencyKey", responseDto);
            Assert.DoesNotContain("ApiKey", responseDto);
            Assert.DoesNotContain("Selfie", responseDto);
            Assert.DoesNotContain("Base64", responseDto);
        }

        /// <summary>Verifies that admin VerifyNow operations return an unauthorized response when there is no current user.</summary>
        [Fact]
        public void AdminVerifyNowOperations_ReturnUnauthorizedWhenNoUser()
        {
            var source = File.ReadAllText(GetVerificationServicePath());

            Assert.Contains("return new ResponseDto<AdminVerificationOperationResponseDto> { Validation = CustomValidation.Unauthorized };", source);
        }

        /// <summary>Verifies that admin VerifyNow operations return a forbidden response when the current user is not an admin.</summary>
        [Fact]
        public void AdminVerifyNowOperations_ReturnForbiddenForNonAdmin()
        {
            var source = File.ReadAllText(GetVerificationServicePath());

            Assert.Contains("if (currentUser.UserType != UserType.Admin)", source);
            Assert.Contains("return new ResponseDto<AdminVerificationOperationResponseDto> { Validation = CustomValidation.Forbidden };", source);
        }

        /// <summary>Verifies that admin VerifyNow retry rejects requests that are not ProviderUnavailable or transient Failed, requires an admin reason, and increments the retry count when allowed.</summary>
        [Fact]
        public void AdminVerifyNowRetry_RejectsIneligibleStatusesAndAllowsExplicitTransientFailures()
        {
            var source = File.ReadAllText(GetVerificationServicePath());

            Assert.Contains("Only ProviderUnavailable or transient Failed VerifyNow requests can be retried.", source);
            Assert.Contains("request.Status == VerificationStatus.ProviderUnavailable || isTransientFailure", source);
            Assert.Contains("request.ProviderHttpStatusCode is 0 or 429 or >= 500", source);
            Assert.Contains("An admin reason is required before retrying a paid verification.", source);
            Assert.Contains("verificationRequest.RetryCount += 1;", source);
            Assert.Contains("Operation = \"VerifyNowAdminRetry\"", source);
            Assert.Contains("VerifyNowRetryRequested", source);
        }

        /// <summary>Verifies that admin VerifyNow reconcile closes stale or unpollable processing requests locally as provider-unavailable, without recreating a provider log entry.</summary>
        [Fact]
        public void AdminVerifyNowReconcile_ClosesStaleOrUnpollableProcessingRowsLocally()
        {
            var source = File.ReadAllText(GetVerificationServicePath());
            var options = File.ReadAllText(GetVerifyNowOptionsPath());

            Assert.Contains("StaleProcessingMinutes", options);
            Assert.Contains("ShouldReconcileProcessingRequest", source);
            Assert.Contains("string.Equals(request.ProviderStatus, \"TooManyRequests\", StringComparison.OrdinalIgnoreCase)", source);
            Assert.Contains("string.IsNullOrWhiteSpace(request.ProviderRequestId)", source);
            Assert.Contains("request.RequestedAt <= DateTime.UtcNow.Subtract(staleThreshold)", source);
            Assert.Contains("verificationRequest.Status = VerificationStatus.ProviderUnavailable;", source);
            Assert.Contains("VerifyNowReconciled", source);
            Assert.DoesNotContain("VerificationProviderLogRepository.CreateAsync(new VerificationProviderLogEntity", ExtractReconcileMethod(source));
        }

        /// <summary>Verifies that admin VerifyNow restart requires an admin reason, supersedes the previous request, and creates a new request without deleting history.</summary>
        [Fact]
        public void AdminVerifyNowRestart_RequiresReasonAndCreatesNewHistoricalRequest()
        {
            var source = File.ReadAllText(GetVerificationServicePath());

            Assert.Contains("An admin reason is required before starting a fresh paid verification attempt.", source);
            Assert.Contains("Restart requires changed input data or explicit fresh paid attempt approval.", source);
            Assert.Contains("new VerificationRequestEntity", source);
            Assert.Contains("VerifyNowRestartSuperseded", source);
            Assert.Contains("VerifyNowRestartCreated", source);
            Assert.Contains("Restarted from VerificationRequestId={previousRequest.Id}", source);
            Assert.DoesNotContain("Remove(", ExtractRestartMethod(source));
        }

        /// <summary>Verifies that the VerifyNow response mapper maps synchronous provider responses to the expected verification status and failure reason.</summary>
        /// <param name="httpStatusCode">The HTTP status code returned by the provider.</param>
        /// <param name="success">Whether the provider reported success.</param>
        /// <param name="providerStatus">The provider's status text.</param>
        /// <param name="isTemporaryFailure">Whether the provider result is flagged as a temporary failure.</param>
        /// <param name="expectedStatus">The expected mapped verification status.</param>
        /// <param name="expectsFailureReason">Whether a failure reason should be recorded.</param>
        [Theory]
        [InlineData(200, true, "OK", false, VerificationStatus.Verified, false)]
        [InlineData(400, false, "BadRequest", false, VerificationStatus.Failed, true)]
        [InlineData(401, false, "Unauthorized", false, VerificationStatus.ProviderUnavailable, true)]
        [InlineData(402, false, "PaymentRequired", false, VerificationStatus.ProviderUnavailable, true)]
        [InlineData(409, false, "Conflict", false, VerificationStatus.RequiresManualReview, true)]
        [InlineData(429, false, "TooManyRequests", true, VerificationStatus.ProviderUnavailable, true)]
        [InlineData(500, false, "InternalServerError", true, VerificationStatus.ProviderUnavailable, true)]
        public void VerifyNowResponseMapper_CompletesSynchronousProviderResponses(
            int httpStatusCode,
            bool success,
            string providerStatus,
            bool isTemporaryFailure,
            VerificationStatus expectedStatus,
            bool expectsFailureReason)
        {
            var request = new VerificationRequestEntity
            {
                Status = VerificationStatus.Processing,
                IdempotencyKey = "idem-1",
                RequestedAt = DateTime.UtcNow,
                CreatedUser = "test",
                CreatedDate = DateTime.UtcNow,
            };
            var result = new VerificationProviderResult
            {
                Success = success,
                HttpStatusCode = httpStatusCode,
                Status = providerStatus,
                Message = "provider message",
                RawJson = "{}",
                IsTemporaryFailure = isTemporaryFailure,
                RequestId = httpStatusCode == 429 ? null : "req_1",
                TransactionId = httpStatusCode == 429 ? null : "txn_1",
            };

            VerifyNowResponseMapper.ApplyProviderResult(request, result);

            Assert.Equal(expectedStatus, request.Status);
            Assert.Equal(httpStatusCode, request.ProviderHttpStatusCode);
            Assert.Equal(providerStatus, request.ProviderStatus);
            Assert.Equal("provider message", request.SummaryResult);
            Assert.NotNull(request.CompletedAt);
            Assert.Equal(expectsFailureReason ? "provider message" : null, request.FailureReason);

            if (expectedStatus == VerificationStatus.Verified)
            {
                Assert.NotNull(request.VerifiedAt);
            }
            else
            {
                Assert.Null(request.VerifiedAt);
            }
        }

        /// <summary>Verifies that a 429 response without provider request/transaction identifiers is mapped to ProviderUnavailable rather than left stuck in Processing.</summary>
        [Fact]
        public void VerifyNowResponseMapper_TooManyRequestsWithoutProviderIds_IsNotLeftProcessing()
        {
            var request = new VerificationRequestEntity
            {
                Status = VerificationStatus.Processing,
                IdempotencyKey = "idem-429",
                RequestedAt = DateTime.UtcNow,
                CreatedUser = "test",
                CreatedDate = DateTime.UtcNow,
            };

            VerifyNowResponseMapper.ApplyProviderResult(
                request,
                new VerificationProviderResult
                {
                    Success = false,
                    HttpStatusCode = 429,
                    Status = "TooManyRequests",
                    Message = "VerifyNow rate limit reached.",
                    RawJson = "{}",
                    IsTemporaryFailure = true,
                });

            Assert.Equal(VerificationStatus.ProviderUnavailable, request.Status);
            Assert.Null(request.ProviderRequestId);
            Assert.Null(request.ProviderTransactionId);
            Assert.NotNull(request.CompletedAt);
        }

        /// <summary>Verifies that the VerifyNow client requests the alive/death report type from the correct endpoint with the given idempotency key.</summary>
        /// <returns>A task representing the asynchronous test.</returns>
        [Fact]
        public async Task VerifyNowClient_SendsAliveDeathReportType()
        {
            var handler = new CapturingHandler(HttpStatusCode.OK, """{"message":"ok"}""");
            var client = CreateClient(handler);

            await client.VerifyAliveDeathStatusAsync("8001015009087", "idem-3");

            Assert.Equal("/verify", handler.RequestPath);
            Assert.Contains("home_affairs_real_time_idv", handler.RequestBody);
            Assert.Equal("idem-3", handler.IdempotencyKey);
        }

        /// <summary>Verifies that the combined identity+alive check sends a single request to the <c>home_affairs_real_time_idv</c> report on <c>/verify</c>, carrying the caller-supplied idempotency key.</summary>
        /// <returns>A task representing the asynchronous test.</returns>
        [Fact]
        public async Task VerifyNowClient_VerifyIdentityAndAlive_SendsSingleHomeAffairsRequest()
        {
            var handler = new CapturingHandler(HttpStatusCode.OK, """{"idnoMatchStatus":"MATCH","firstNames":"Jane","surName":"Doe","dob":"1980-01-01","gender":"F","citizenship":"SA","identityDocumentType":"ID_BOOK","idBlocked":false,"deceasedStatus":false,"transaction_id":"txn-idv"}""");
            var client = CreateClient(handler);

            var result = await client.VerifyIdentityAndAliveAsync("8001015009087", "idem-idv-1");

            Assert.Equal("/verify", handler.RequestPath);
            Assert.Contains("home_affairs_real_time_idv", handler.RequestBody);
            Assert.DoesNotContain("said_verification", handler.RequestBody);
            Assert.Equal("idem-idv-1", handler.IdempotencyKey);
            Assert.True(result.Success);
        }

        /// <summary>Verifies that a live subject is mapped to <see cref="LifeStatus.Alive"/> with a successful result.</summary>
        /// <returns>A task representing the asynchronous test.</returns>
        [Fact]
        public async Task VerifyNowClient_VerifyIdentityAndAlive_MapsAliveResult()
        {
            var handler = new CapturingHandler(HttpStatusCode.OK, """{"idnoMatchStatus":"MATCH","firstNames":"Jane","surName":"Doe","dob":"1980-01-01","gender":"F","citizenship":"SA","identityDocumentType":"ID_BOOK","idBlocked":false,"deceasedStatus":false,"transaction_id":"txn-alive"}""");
            var client = CreateClient(handler);

            var result = await client.VerifyIdentityAndAliveAsync("8001015009087", "idem-idv-2");

            Assert.True(result.Success);
            Assert.Equal(LifeStatus.Alive, result.LifeStatus);
            Assert.Null(result.DeceasedDate);
            Assert.Equal("Jane", result.FirstNames);
            Assert.Equal("Doe", result.SurName);
            Assert.Equal("txn-alive", result.TransactionId);
        }

        /// <summary>Verifies that a deceased subject is mapped to <see cref="LifeStatus.Deceased"/> with the recorded date of death, while the check itself is still reported as a successful, completed VerifyNow call.</summary>
        /// <returns>A task representing the asynchronous test.</returns>
        [Fact]
        public async Task VerifyNowClient_VerifyIdentityAndAlive_MapsDeceasedResultAsSuccessfulCall()
        {
            var handler = new CapturingHandler(HttpStatusCode.OK, """{"idnoMatchStatus":"MATCH","firstNames":"John","surName":"Smith","idBlocked":false,"deceasedStatus":true,"deceasedDate":"2024-05-01","transaction_id":"txn-deceased"}""");
            var client = CreateClient(handler);

            var result = await client.VerifyIdentityAndAliveAsync("8001015009087", "idem-idv-3");

            Assert.True(result.Success);
            Assert.Equal(LifeStatus.Deceased, result.LifeStatus);
            Assert.Equal(new DateTime(2024, 5, 1), result.DeceasedDate);
        }

        /// <summary>Verifies that an explicit "no match" identity result is treated as a failure, distinct from a deceased result.</summary>
        /// <returns>A task representing the asynchronous test.</returns>
        [Fact]
        public async Task VerifyNowClient_VerifyIdentityAndAlive_MapsIdentityMismatchAsFailure()
        {
            var handler = new CapturingHandler(HttpStatusCode.OK, """{"idnoMatchStatus":"NO_MATCH","transaction_id":"txn-mismatch"}""");
            var client = CreateClient(handler);

            var result = await client.VerifyIdentityAndAliveAsync("8001015009087", "idem-idv-4");

            Assert.False(result.Success);
            Assert.Equal("IdentityMismatch", result.Status);
        }

        /// <summary>Verifies that a blocked ID number is treated as a failure, regardless of the reported match status.</summary>
        /// <returns>A task representing the asynchronous test.</returns>
        [Fact]
        public async Task VerifyNowClient_VerifyIdentityAndAlive_MapsBlockedIdAsFailure()
        {
            var handler = new CapturingHandler(HttpStatusCode.OK, """{"idnoMatchStatus":"MATCH","idBlocked":true,"transaction_id":"txn-blocked"}""");
            var client = CreateClient(handler);

            var result = await client.VerifyIdentityAndAliveAsync("8001015009087", "idem-idv-5");

            Assert.False(result.Success);
            Assert.Equal("IdBlocked", result.Status);
            Assert.True(result.IdBlocked);
        }

        /// <summary>Verifies that VerifyNow provider failures (insufficient credits) and timeouts continue to be surfaced as unsuccessful, non-throwing results for the combined identity+alive check.</summary>
        /// <returns>A task representing the asynchronous test.</returns>
        [Fact]
        public async Task VerifyNowClient_VerifyIdentityAndAlive_MapsInsufficientCreditsFailure()
        {
            var handler = new CapturingHandler(HttpStatusCode.PaymentRequired, """{"message":"insufficient credits"}""");
            var client = CreateClient(handler);

            var result = await client.VerifyIdentityAndAliveAsync("8001015009087", "idem-idv-6");

            Assert.False(result.Success);
            Assert.Equal(402, result.HttpStatusCode);
        }

        /// <summary>Verifies that the VerifyNow client posts to the face-match endpoint with the selfie image and ID number, without leaking the data URI prefix.</summary>
        /// <returns>A task representing the asynchronous test.</returns>
        [Fact]
        public async Task VerifyNowClient_SendsFaceMatchEndpointOnlyWhenCalledWithSelfie()
        {
            var handler = new CapturingHandler(HttpStatusCode.OK, """{"message":"ok"}""");
            var client = CreateClient(handler);

            await client.VerifyFaceMatchAsync("8001015009087", "data:image/jpeg;base64,abc123", "idem-4");

            Assert.Equal("/facematch", handler.RequestPath);
            Assert.Contains("facematch", handler.RequestBody);
            Assert.Contains("selfie_image_base64", handler.RequestBody);
            Assert.Contains("id_number", handler.RequestBody);
            Assert.Contains("abc123", handler.RequestBody);
            Assert.DoesNotContain("data:image/jpeg;base64", handler.RequestBody);
            Assert.Equal("idem-4", handler.IdempotencyKey);
        }

        /// <summary>Verifies that the VerifyNow client maps a nested face-match "not matched" result to a NoMatch status with the provider's confidence score.</summary>
        /// <returns>A task representing the asynchronous test.</returns>
        [Fact]
        public async Task VerifyNowClient_MapsNestedFaceMatchNoMatch()
        {
            var handler = new CapturingHandler(HttpStatusCode.OK, """{"success":true,"results":{"facematch":{"matched":false,"confidence":42.5,"transaction_id":"txn-face"}}}""");
            var client = CreateClient(handler);

            var result = await client.VerifyFaceMatchAsync("8001015009087", "abc123", "idem-5");

            Assert.False(result.Success);
            Assert.Equal("NoMatch", result.Status);
            Assert.Equal("txn-face", result.TransactionId);
            Assert.Equal(42.5m, result.ConfidenceScore);
        }

        /// <summary>Verifies that the VerifyNow client treats an HTTP 200 response carrying a provider-level error as a failure rather than a success.</summary>
        /// <returns>A task representing the asynchronous test.</returns>
        [Fact]
        public async Task VerifyNowClient_DoesNotTreatHttpOkProviderErrorAsSuccess()
        {
            var handler = new CapturingHandler(HttpStatusCode.OK, """{"success":false,"error":"Invalid reportType"}""");
            var client = CreateClient(handler);

            var result = await client.VerifySaIdAsync("8001015009087", "idem-6");

            Assert.False(result.Success);
            Assert.Equal("ProviderRejected", result.Status);
            Assert.Equal("Invalid reportType", result.Message);
        }

        /// <summary>Verifies that the worker and verifications controllers and their response DTOs never expose raw provider JSON, API keys, or idempotency keys.</summary>
        [Fact]
        public void PublicEndpoint_DoesNotExposeVerifyNowRawResponseOrApiKey()
        {
            var workerController = File.ReadAllText(GetWorkerControllerPath());
            var verificationsController = File.ReadAllText(GetVerificationsControllerPath());
            var responseDto = File.ReadAllText(GetResponsePath());
            var verificationRequestDto = File.ReadAllText(GetVerificationRequestResponsePath());

            Assert.DoesNotContain("ResponseJson", workerController);
            Assert.DoesNotContain("RawJson", workerController);
            Assert.DoesNotContain("ApiKey", workerController);
            Assert.DoesNotContain("ResponseJson", verificationsController);
            Assert.DoesNotContain("RawJson", verificationsController);
            Assert.DoesNotContain("ApiKey", verificationsController);
            Assert.DoesNotContain("IdempotencyKey", verificationsController);
            Assert.DoesNotContain("ResponseJson", responseDto);
            Assert.DoesNotContain("RawJson", responseDto);
            Assert.DoesNotContain("ApiKey", responseDto);
            Assert.DoesNotContain("ResponseJson", verificationRequestDto);
            Assert.DoesNotContain("RawJson", verificationRequestDto);
            Assert.DoesNotContain("ApiKey", verificationRequestDto);
            Assert.DoesNotContain("IdempotencyKey", verificationRequestDto);
        }

        private static VerifyNowClient CreateClient(
            CapturingHandler handler,
            string apiKey = "api-key")
        {
            var httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri("https://verify.test"),
            };

            return new VerifyNowClient(
                httpClient,
                Options.Create(new VerifyNowOptions
                {
                    BaseUrl = "https://verify.test",
                    ApiKey = apiKey,
                    Mode = "sandbox",
                }),
                NullLogger<VerifyNowClient>.Instance);
        }

        private static string GetServicePath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Service", "WorkerIdentityVerificationService.cs"));
        }

        private static string GetVerifyNowVerificationServicePath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Service", "VerifyNowVerificationService.cs"));
        }

        private static string GetVerificationServicePath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Service", "VerificationService.cs"));
        }

        private static string GetProviderLogEntityPath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Entities", "VerificationProviderLogEntity.cs"));
        }

        private static string GetTransactionHistoryResponsePath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Dto", "Response", "VerificationTransactionHistoryResponseDto.cs"));
        }

        private static string GetVerificationServiceInterfacePath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Interface", "Services", "IVerificationService.cs"));
        }

        private static string GetAdminVerificationsControllerPath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Web", "Controllers", "AdminVerificationsController.cs"));
        }

        private static string GetAdminVerificationCheckConfigurationsControllerPath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Web", "Controllers", "AdminVerificationCheckConfigurationsController.cs"));
        }

        private static string GetVerificationCheckConfigurationServicePath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Service", "VerificationCheckConfigurationService.cs"));
        }

        private static string GetVerifyNowOptionsPath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Dto", "Configuration", "VerifyNowOptions.cs"));
        }

        private static string GetWorkerControllerPath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Web", "Controllers", "WorkerVerificationsController.cs"));
        }

        private static string GetVerificationsControllerPath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Web", "Controllers", "VerificationsController.cs"));
        }

        private static string GetResponsePath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Dto", "Response", "VerifyWorkerIdentityResponse.cs"));
        }

        private static string GetVerificationRequestResponsePath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Dto", "Response", "VerificationRequestResponseDto.cs"));
        }

        private static string ExtractReconcileMethod(string source)
        {
            return ExtractMethod(source, "public async Task<ResponseDto<AdminVerificationOperationResponseDto>> ReconcileAdminVerificationAsync");
        }

        private static string ExtractRestartMethod(string source)
        {
            return ExtractMethod(source, "public async Task<ResponseDto<AdminVerificationOperationResponseDto>> RestartAdminVerificationAsync");
        }

        private static string ExtractApplyAliveStatusMethod(string source)
        {
            const string signature = "private static void ApplyAliveStatus(VerificationRequestEntity aliveRequest, VerificationProviderResult result, TimeSpan freshness)";
            var start = source.IndexOf(signature, StringComparison.Ordinal);
            Assert.True(start >= 0, "Could not find ApplyAliveStatus method.");
            var end = source.IndexOf("ApplyStatus(aliveRequest, result, freshness);", start, StringComparison.Ordinal);
            Assert.True(end >= 0, "Could not find end of ApplyAliveStatus method.");
            return source[start..end];
        }

        private static string GetServiceInterfacePath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Interface", "Services", "IWorkerIdentityVerificationService.cs"));
        }

        private static string ExtractVerifyNowProviderLogMethod(string source)
        {
            var start = source.IndexOf("private async Task LogVerifyNowProviderResultAsync", StringComparison.Ordinal);
            Assert.True(start >= 0, "Could not find VerifyNow provider log method.");
            var length = Math.Min(2500, source.Length - start);
            return source.Substring(start, length);
        }

        private static string ExtractMethod(string source, string signature)
        {
            var start = source.IndexOf(signature, StringComparison.Ordinal);
            Assert.True(start >= 0, $"Could not find method signature: {signature}");
            var nextMethod = source.IndexOf("public async Task<ResponseDto<", start + signature.Length, StringComparison.Ordinal);
            return nextMethod < 0 ? source[start..] : source[start..nextMethod];
        }

        private sealed class CapturingHandler(HttpStatusCode statusCode, string body) : HttpMessageHandler
        {
            public string? IdempotencyKey { get; private set; }

            public string? ApiKey { get; private set; }

            public string? RequestPath { get; private set; }

            public string RequestBody { get; private set; } = string.Empty;

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                this.RequestPath = request.RequestUri?.AbsolutePath;
                this.IdempotencyKey = request.Headers.TryGetValues("Idempotency-Key", out var idempotencyValues)
                    ? idempotencyValues.Single()
                    : null;
                this.ApiKey = request.Headers.TryGetValues("x-api-key", out var apiKeyValues)
                    ? apiKeyValues.Single()
                    : request.Headers.Authorization?.Parameter;
                this.RequestBody = request.Content?.ReadAsStringAsync(cancellationToken).GetAwaiter().GetResult() ?? string.Empty;

                return Task.FromResult(new HttpResponseMessage(statusCode)
                {
                    Content = new StringContent(body, Encoding.UTF8, "application/json"),
                });
            }
        }
    }
}
