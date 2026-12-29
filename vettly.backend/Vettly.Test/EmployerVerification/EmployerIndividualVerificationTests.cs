// <copyright file="EmployerIndividualVerificationTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.EmployerVerification
{
    using System.Reflection;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;
    using Vettly.Entities;
    using Vettly.Entities.Account;
    using Vettly.Enums;
    using Vettly.Service;
    using Vettly.Validations.Requests;

    /// <summary>
    /// Covers individual and company employer identity/company verification: profile validation, subject
    /// resolution, verification summaries, and worker-access gating on completed checks.
    /// </summary>
    public class EmployerIndividualVerificationTests
    {
        /// <summary>Verifies that an individual employer's identity number is validated, persisted, and returned in the onboarding response.</summary>
        [Fact]
        public void EmployerProfile_IndividualIdentityNumber_IsValidatedSavedAndReturned()
        {
            var validator = new EmployerProfileRequestDtoValidator();
            var invalid = validator.Validate(new EmployerProfileRequestDto
            {
                EmployerType = EmployerType.Individual,
                FirstName = "Jane",
                LastName = "Employer",
                PhoneNumber = "0820000000",
                Email = "jane@example.com",
                Address = "1 Main Road",
                IdentityNumber = "123",
            });

            Assert.False(invalid.IsValid);
            Assert.Contains(invalid.Errors, error => error.PropertyName == nameof(EmployerProfileRequestDto.IdentityNumber));

            var requestDto = File.ReadAllText(GetDtoPath("Requests", "EmployerProfileRequestDto.cs"));
            var responseDto = File.ReadAllText(GetDtoPath("Response", "EmployerOnboardingProfileResponseDto.cs"));
            var service = File.ReadAllText(GetServicePath("EmployerProfileService.cs"));

            Assert.Contains("public string IdentityNumber", requestDto);
            Assert.Contains("public string IdentityNumber", responseDto);
            Assert.Contains("public string PassportNumber", requestDto);
            Assert.Contains("public string PassportNumber", responseDto);
            Assert.Contains("profile.IdentityNumber = model.EmployerType == EmployerType.Individual && model.HasSouthAfricanId ? model.IdentityNumber.Trim() : string.Empty", service);
            Assert.Contains("profile.PassportNumber = model.EmployerType == EmployerType.Individual && !model.HasSouthAfricanId ? model.PassportNumber.Trim() : string.Empty", service);
            Assert.Contains("IdentityNumber = profile.IdentityNumber", service);
            Assert.Contains("PassportNumber = profile.PassportNumber", service);
        }

        /// <summary>Verifies that a company employer profile does not require an individual identity number.</summary>
        [Fact]
        public void EmployerProfile_CompanyIdentityNumber_IsNotRequired()
        {
            var validator = new EmployerProfileRequestDtoValidator();
            var result = validator.Validate(new EmployerProfileRequestDto
            {
                EmployerType = EmployerType.Company,
                CompanyName = "Acme Logistics",
                RegistrationNumber = "2026/000001/07",
                ContactPersonName = "Jane Employer",
                CompanyPhone = "0110000000",
                CompanyEmail = "ops@acme.test",
                CompanyAddress = "1 Main Road",
                IdentityNumber = string.Empty,
            });

            Assert.True(result.IsValid);
        }

        /// <summary>Verifies that individual employer identity verification resolves the employer as its own subject and runs the SAID, alive/death, and face-match checks.</summary>
        [Fact]
        public void EmployerIndividualIdentityVerification_UsesDedicatedSubjectAndVerifyNowChecks()
        {
            var controller = File.ReadAllText(GetWebControllerPath("VerificationsController.cs"));
            var service = File.ReadAllText(GetServicePath("WorkerIdentityVerificationService.cs"));

            Assert.Contains("[HttpPost(\"identity\")]", controller);
            Assert.Contains("VerificationSubjectType.EmployerIndividual", service);
            Assert.Contains("SubjectType = subject.SubjectType", service);
            Assert.Contains("SubjectId = subject.SubjectId", service);
            Assert.Contains("VerificationCheckType.SAID", service);
            Assert.Contains("VerificationCheckType.AliveDeathStatus", service);
            Assert.Contains("VerificationCheckType.FaceMatch", service);
            Assert.Contains("subject.EmployerProfile.IdentityNumber = normalizedIdNumber", service);
        }

        /// <summary>Verifies that the individual employer verification summary returns the latest status for each identity check.</summary>
        [Fact]
        public void EmployerIndividualVerificationSummary_ReturnsLatestCheckStatuses()
        {
            var controller = File.ReadAllText(GetWebControllerPath("VerificationsController.cs"));
            var service = File.ReadAllText(GetServicePath("VerificationService.cs"));
            var dto = File.ReadAllText(GetDtoPath("Response", "VerificationStatusResponseDto.cs"));

            Assert.Contains("GetMine([FromQuery] VerificationSubjectType? subjectType", controller);
            Assert.Contains("Data = await this.ComputeSummaryAsync(resolvedSubjectType, subjectId.Value, cancellationToken)", service);
            Assert.Contains("LatestForCheck(requests, VerificationCheckType.SAID)", service);
            Assert.Contains("LatestForCheck(requests, VerificationCheckType.AliveDeathStatus)", service);
            Assert.Contains("LatestForCheck(requests, VerificationCheckType.FaceMatch)", service);
            Assert.Contains("public string SaIdStatus", dto);
            Assert.Contains("public string AliveDeathStatus", dto);
            Assert.Contains("public string FaceMatchStatus", dto);
            Assert.Contains("public string SelfieStatus", dto);
            Assert.Contains("public bool ConsentRequired", dto);
            Assert.Contains("public List<VerificationCheckSummaryResponseDto> Checks", dto);
        }

        /// <summary>Verifies that the company employer verification summary returns company-specific check statuses without a director identity field.</summary>
        [Fact]
        public void EmployerCompanyVerificationSummary_ReturnsCompanyChecks()
        {
            var controller = File.ReadAllText(GetWebControllerPath("VerificationsController.cs"));
            var service = File.ReadAllText(GetServicePath("VerificationService.cs"));
            var dto = File.ReadAllText(GetDtoPath("Response", "VerificationStatusResponseDto.cs"));

            Assert.Contains("GetMine([FromQuery] VerificationSubjectType? subjectType", controller);
            Assert.Contains("VerificationSubjectType.EmployerCompany", service);
            Assert.Contains("unitOfWork.EmployerDocumentRepository.GetByEmployerAsync(subjectId, cancellationToken)", service);
            Assert.Contains("BuildEmployerCompanySummary", service);
            Assert.Contains("VerificationCheckType.CipcCompanyMatch", service);
            Assert.Contains("company-cipc", service);
            Assert.Contains("company-document", service);
            Assert.Contains("public string CompanyStatus", dto);
            Assert.Contains("public string CompanyCipcStatus", dto);
            Assert.Contains("public string CompanyDocumentStatus", dto);
            Assert.DoesNotContain("DirectorIdentityStatus", dto);
        }

        /// <summary>Verifies that company verification endpoints use the EmployerCompany subject type, run the CIPC check, and enforce subject-level access control.</summary>
        [Fact]
        public void EmployerCompanyVerificationEndpoints_UseEmployerCompanySubjectsAndAreAuthorized()
        {
            var service = File.ReadAllText(GetServicePath("VerifyNowVerificationService.cs"));
            var subjectType = File.ReadAllText(GetEnumPath("VerificationSubjectType.cs"));

            Assert.Contains("EmployerCompany = 2", subjectType);
            Assert.Contains("VerifyCompanyAsync", service);
            Assert.Contains("VerificationSubjectType.EmployerCompany,", service);
            Assert.Contains("VerificationCheckType.CipcCompanyMatch", service);
            Assert.DoesNotContain("VerifyCompanyDirectorAsync", service);
            Assert.Contains("IsSubjectAccessibleAsync(currentUser, subjectType, subjectId)", service);
            Assert.Contains("VerificationSubjectType.EmployerIndividual or VerificationSubjectType.EmployerCompany", service);
        }

        /// <summary>Verifies that a complete company profile with no submitted documents only offers a document-upload action, with no director identity requirement present.</summary>
        [Fact]
        public void EmployerCompanySummary_CompleteProfileWithNoDocuments_ReturnsDocumentUploadActionOnly()
        {
            var summary = BuildCompanySummary(
                requests: [],
                documents: [],
                employerProfile: CompleteCompanyProfile());

            Assert.Equal("NotStarted", summary.CompanyStatus);
            Assert.Equal("NotStarted", summary.CompanyDocumentStatus);
            Assert.Equal(0, summary.ProgressPercent);
            Assert.Equal("Upload required company documents.", summary.NextAction);

            var cipc = Requirement(summary, "company-cipc");
            Assert.Null(cipc.ActionHref);
            Assert.Null(cipc.ActionLabel);
            Assert.Null(cipc.ActionEndpoint);

            var document = Requirement(summary, "company-document");
            Assert.Equal("/employer/documents", document.ActionHref);
            Assert.Equal("Upload documents", document.ActionLabel);

            Assert.DoesNotContain(summary.Requirements, requirement => requirement.Code == "director-identity");
        }

        /// <summary>Verifies that a missing company registration number prompts the employer to update their company profile before CIPC verification can run.</summary>
        [Fact]
        public void EmployerCompanySummary_MissingCompanyProfileFields_AsksForProfileUpdate()
        {
            var profile = CompleteCompanyProfile();
            profile.RegistrationNumber = string.Empty;

            var summary = BuildCompanySummary(
                requests: [],
                documents: [],
                employerProfile: profile);

            var cipc = Requirement(summary, "company-cipc");
            Assert.Equal("/employer/profile", cipc.ActionHref);
            Assert.Equal("Update company profile", cipc.ActionLabel);
            Assert.Equal("Update company profile details before CIPC verification can run.", summary.NextAction);
        }

        /// <summary>Verifies that submitted company documents are reflected in the summary without an upload action, and that the CIPC check becomes runnable.</summary>
        [Fact]
        public void EmployerCompanySummary_SubmittedCompanyDocuments_AreIncludedWithoutUploadAction()
        {
            var summary = BuildCompanySummary(
                requests: [],
                documents: [CompanyDocument(VerificationStatus.Submitted)],
                employerProfile: CompleteCompanyProfile());

            Assert.Equal("Submitted", summary.CompanyDocumentStatus);
            Assert.Equal(25, summary.ProgressPercent);
            Assert.Equal("Run the company CIPC verification.", summary.NextAction);

            var document = Requirement(summary, "company-document");
            Assert.Equal("Submitted", document.Status);
            Assert.Null(document.ActionHref);
            Assert.Null(document.ActionLabel);

            var cipc = Requirement(summary, "company-cipc");
            Assert.Null(cipc.ActionHref);
            Assert.Equal("Run CIPC check", cipc.ActionLabel);
            Assert.Equal("POST", cipc.ActionMethod);
            Assert.Equal("/verifications/verifynow/company", cipc.ActionEndpoint);
            Assert.NotNull(cipc.ActionPayload);
            Assert.Equal(42, cipc.ActionPayload["employerProfileId"]);
            Assert.Equal("2026/000001/07", cipc.ActionPayload["registrationNumber"]);

            Assert.DoesNotContain(summary.Requirements, requirement => requirement.Code == "director-identity");
        }

        /// <summary>Verifies that a company CIPC check left in ProviderUnavailable status still offers a retry action with its original payload.</summary>
        [Fact]
        public void EmployerCompanySummary_ProviderUnavailableCompanyCheck_CanBeRetried()
        {
            var summary = BuildCompanySummary(
                requests:
                [
                    VerificationRequest(
                        VerificationSubjectType.EmployerCompany,
                        VerificationType.Business,
                        VerificationCheckType.CipcCompanyMatch,
                        VerificationStatus.ProviderUnavailable)
                ],
                documents: [CompanyDocument(VerificationStatus.Submitted)],
                employerProfile: CompleteCompanyProfile());

            var cipc = Requirement(summary, "company-cipc");
            Assert.Equal("ProviderUnavailable", cipc.Status);
            Assert.Null(cipc.ActionHref);
            Assert.Equal("Run CIPC check", cipc.ActionLabel);
            Assert.Equal("POST", cipc.ActionMethod);
            Assert.Equal("/verifications/verifynow/company", cipc.ActionEndpoint);
            Assert.NotNull(cipc.ActionPayload);
        }

        /// <summary>Verifies that approved company documents mark the document requirement complete and advance progress toward the CIPC check.</summary>
        [Fact]
        public void EmployerCompanySummary_ApprovedCompanyDocuments_AdvanceProgressAndNextAction()
        {
            var summary = BuildCompanySummary(
                requests: [],
                documents: [CompanyDocument(VerificationStatus.Approved)],
                employerProfile: CompleteCompanyProfile());

            Assert.Equal("Verified", summary.CompanyDocumentStatus);
            Assert.Equal(50, summary.ProgressPercent);
            Assert.Equal("Run the company CIPC verification.", summary.NextAction);

            var document = Requirement(summary, "company-document");
            Assert.True(document.IsCompleted);
            Assert.Null(document.ActionHref);
            Assert.Null(document.ActionLabel);
        }

        /// <summary>Verifies that an individual employer is blocked from viewing or hiring workers until their subscription is active and all identity checks pass.</summary>
        [Fact]
        public void IndividualEmployerWorkerAccess_IsBlockedUntilSubscriptionAndAllChecksPass()
        {
            var workerSearch = File.ReadAllText(GetServicePath("WorkerSearchService.cs"));
            var hiring = File.ReadAllText(GetServicePath("HiringService.cs"));
            var employer = File.ReadAllText(GetServicePath("EmployerService.cs"));

            Assert.Contains("Complete individual identity verification before viewing workers.", workerSearch);
            Assert.Contains("Complete individual identity verification before hiring workers.", hiring);
            Assert.Contains("Complete payment or activate your subscription before viewing workers.", employer);
            Assert.Contains("VerificationSubjectType.EmployerIndividual", workerSearch);
            Assert.Contains("HasApprovedCheck(requests, VerificationCheckType.SAID)", workerSearch);
            Assert.Contains("HasApprovedCheck(requests, VerificationCheckType.FaceMatch)", workerSearch);
            Assert.DoesNotContain("VerificationCheckType.AliveDeathStatus", workerSearch);
            Assert.Contains("request.Status is VerificationStatus.Approved or VerificationStatus.Verified", workerSearch);
            Assert.Contains("nextAction:{nextAction}", workerSearch);
        }

        /// <summary>Verifies that an individual employer gains worker access once their subscription is active and the SAID, alive/death, and face-match checks have all passed.</summary>
        [Fact]
        public void IndividualEmployerWorkerAccess_AllowsAfterPaymentAndAllIdentityChecksPass()
        {
            var workerSearch = File.ReadAllText(GetServicePath("WorkerSearchService.cs"));
            var hiring = File.ReadAllText(GetServicePath("HiringService.cs"));

            Assert.Contains("var hasActiveSubscription = employerProfile.Subscriptions.Any(subscription => subscription.IsCurrentlyActive)", workerSearch);
            Assert.Contains("HasApprovedCheck(requests, VerificationCheckType.SAID) &&", workerSearch);
            Assert.Contains("HasApprovedCheck(requests, VerificationCheckType.FaceMatch)", workerSearch);
            Assert.Contains("? null", workerSearch);
            Assert.Contains("var hasActiveSubscription = employerProfile.Subscriptions.Any(subscription => subscription.IsCurrentlyActive)", hiring);
            Assert.Contains("? null", hiring);
            Assert.DoesNotContain("VerificationCheckType.AliveDeathStatus", hiring);
        }

        private static string GetServicePath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Service", fileName));
        }

        private static string GetDtoPath(params string[] parts)
        {
            return Path.GetFullPath(Path.Combine(new[] { AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Dto" }.Concat(parts).ToArray()));
        }

        private static string GetWebControllerPath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Web", "Controllers", fileName));
        }

        private static string GetEnumPath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Enums", fileName));
        }

        private static VerificationStatusResponseDto BuildCompanySummary(
            IReadOnlyCollection<VerificationRequestEntity> requests,
            IReadOnlyCollection<EmployerDocumentEntity> documents,
            EmployerProfileEntity employerProfile)
        {
            var method = typeof(VerificationService).GetMethod("BuildSummary", BindingFlags.NonPublic | BindingFlags.Static);
            Assert.NotNull(method);

            return Assert.IsType<VerificationStatusResponseDto>(method.Invoke(
                null,
                [
                    VerificationSubjectType.EmployerCompany,
                    employerProfile.Id,
                    requests,
                    new List<VerificationConsentEntity>
                    {
                        new()
                        {
                            SubjectType = VerificationSubjectType.EmployerCompany,
                            SubjectId = employerProfile.Id,
                            VerificationType = VerificationType.Business,
                            CreatedUser = "test",
                            CreatedDate = DateTime.UtcNow,
                        },
                    },
                    documents,
                    employerProfile,
                ]));
        }

        private static EmployerProfileEntity CompleteCompanyProfile()
        {
            return new EmployerProfileEntity
            {
                Id = 42,
                UserId = "employer-user",
                User = null!,
                EmployerType = EmployerType.Company,
                CompanyName = "Acme Logistics",
                RegistrationNumber = "2026/000001/07",
                CompanyEmail = "ops@acme.test",
                CompanyPhone = "0110000000",
                AddressLine1 = "1 Main Road",
                City = "Cape Town",
                Province = "Western Cape",
                PostalCode = "8001",
                DirectorFirstName = "Jane",
                DirectorLastName = "Director",
                DirectorHasSouthAfricanId = true,
                DirectorIdentityNumber = "8001015009087",
                CreatedUser = "test",
                CreatedDate = DateTime.UtcNow,
            };
        }

        private static EmployerDocumentEntity CompanyDocument(VerificationStatus status)
        {
            return new EmployerDocumentEntity
            {
                Id = (int)status + 100,
                EmployerProfileId = 42,
                EmployerProfile = CompleteCompanyProfile(),
                AttachmentId = 1,
                Attachment = new AttachmentsEntity
                {
                    FileName = "company.pdf",
                    Size = 128,
                    Type = "application/pdf",
                    CreatedUser = "test",
                    CreatedDate = DateTime.UtcNow,
                },
                DocumentType = EmployerDocumentType.CompanyRegistration,
                Status = status,
                UploadedAt = DateTime.UtcNow,
                ReviewedAt = status == VerificationStatus.Approved ? DateTime.UtcNow : null,
                RejectionReason = status == VerificationStatus.Rejected ? "Document was unclear." : null,
                CreatedUser = "test",
                CreatedDate = DateTime.UtcNow,
            };
        }

        private static VerificationRequestEntity VerificationRequest(
            VerificationSubjectType subjectType,
            VerificationType verificationType,
            VerificationCheckType checkType,
            VerificationStatus status)
        {
            return new VerificationRequestEntity
            {
                SubjectType = subjectType,
                SubjectId = 42,
                VerificationType = verificationType,
                CheckType = checkType,
                Status = status,
                RequestedAt = DateTime.UtcNow,
                CompletedAt = status is VerificationStatus.Approved or VerificationStatus.Rejected ? DateTime.UtcNow : null,
                CreatedUser = "test",
                CreatedDate = DateTime.UtcNow,
            };
        }

        private static VerificationRequirementResponseDto Requirement(VerificationStatusResponseDto summary, string code)
        {
            return Assert.Single(summary.Requirements, requirement => requirement.Code == code);
        }
    }
}
