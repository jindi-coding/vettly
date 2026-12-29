// <copyright file="WorkerWorkflowServiceTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.WorkerOnboarding
{
    using Vettly.Entities;
    using Vettly.Entities.Account;
    using Vettly.Enums;
    using Vettly.Service;

    /// <summary>Covers the worker onboarding workflow service's progress calculation across draft, ready-for-submission, submitted, and document-expiry/rejection scenarios.</summary>
    public class WorkerWorkflowServiceTests
    {
        private readonly WorkerWorkflowService service = new();

        /// <summary>Verifies that an empty profile reports zero completion, the Draft state, and all missing steps.</summary>
        [Fact]
        public void CalculateProgress_WhenProfileIsEmpty_ReturnsDraftAndMissingSteps()
        {
            var profile = CreateProfile();

            var progress = this.service.CalculateProgress(profile);

            Assert.Equal(0, progress.CompletionPercentage);
            Assert.Equal(WorkerOnboardingState.Draft, progress.State);
            Assert.True(progress.IsDraft);
            Assert.False(progress.CanSubmitForVerification);
            Assert.Equal(7, progress.MissingSteps.Count);
        }

        /// <summary>Verifies that once all required onboarding steps are complete, the profile reports the ReadyForSubmission state with only submission-related steps remaining.</summary>
        [Fact]
        public void CalculateProgress_WhenRequiredStepsAreComplete_ReturnsReadyForSubmission()
        {
            var profile = CreateCompleteProfile();

            var progress = this.service.CalculateProgress(profile);

            Assert.Equal(57, progress.CompletionPercentage);
            Assert.Equal(WorkerOnboardingState.ReadyForSubmission, progress.State);
            Assert.True(progress.IsDraft);
            Assert.True(progress.CanSubmitForVerification);
            Assert.Equal(
            [
                WorkerOnboardingStep.VerificationSubmission,
                WorkerOnboardingStep.VerificationPayment,
                WorkerOnboardingStep.ReviewStatus,
            ],
            progress.MissingSteps);
        }

        /// <summary>Verifies that once a profile has been submitted for verification, progress reports the SubmittedForVerification state and can no longer be resubmitted.</summary>
        [Fact]
        public void CalculateProgress_WhenSubmitted_ReturnsSubmittedForVerification()
        {
            var profile = CreateCompleteProfile();
            profile.WorkerStatus = WorkerStatus.PendingVerification;
            profile.OnboardingSubmittedAt = DateTime.UtcNow;

            var progress = this.service.CalculateProgress(profile);

            Assert.Equal(71, progress.CompletionPercentage);
            Assert.Equal(WorkerOnboardingState.SubmittedForVerification, progress.State);
            Assert.False(progress.IsDraft);
            Assert.False(progress.CanSubmitForVerification);
            Assert.Equal(
            [
                WorkerOnboardingStep.VerificationPayment,
                WorkerOnboardingStep.ReviewStatus,
            ],
            progress.MissingSteps);
        }

        /// <summary>Verifies that an expired identity document reintroduces the Documents step as missing and blocks submission for verification.</summary>
        [Fact]
        public void CalculateProgress_WhenOnlyDocumentIsExpired_RequiresDocuments()
        {
            var profile = CreateCompleteProfile();
            profile.Documents.Single().ExpiresAt = DateTime.UtcNow.AddDays(-1);

            var progress = this.service.CalculateProgress(profile);

            Assert.Equal(42, progress.CompletionPercentage);
            Assert.Contains(WorkerOnboardingStep.Documents, progress.MissingSteps);
            Assert.Contains(WorkerOnboardingStep.VerificationSubmission, progress.MissingSteps);
            Assert.False(progress.CanSubmitForVerification);
        }

        /// <summary>Verifies that when the most recent document attempt was rejected, the Documents step remains missing even though an earlier attempt was approved.</summary>
        [Fact]
        public void CalculateProgress_WhenLatestDocumentAttemptIsRejected_RequiresReplacement()
        {
            var profile = CreateCompleteProfile();
            var approved = profile.Documents.Single();
            approved.Id = 1;
            approved.Status = VerificationStatus.Approved;
            approved.SubmittedAt = DateTime.UtcNow.AddDays(-2);
            approved.ExpiresAt = DateTime.UtcNow.AddDays(30);

            profile.Documents.Add(new ProfileDocumentEntity
            {
                Id = 2,
                ProfileId = profile.Id,
                Profile = profile,
                AttachmentId = 2,
                Attachment = new AttachmentsEntity
                {
                    Id = 2,
                    Base64 = "ZmFrZQ==",
                    FileName = "id-replacement.pdf",
                    Type = "application/pdf",
                    Size = 100,
                    CreatedUser = profile.UserId,
                    CreatedDate = DateTime.UtcNow,
                },
                DocumentType = DocumentType.Identity,
                Status = VerificationStatus.Rejected,
                SubmittedAt = DateTime.UtcNow.AddDays(-1),
                IsActive = true,
                CreatedUser = profile.UserId,
                CreatedDate = DateTime.UtcNow,
            });

            var progress = this.service.CalculateProgress(profile);

            Assert.Contains(WorkerOnboardingStep.Documents, progress.MissingSteps);
            Assert.False(progress.CanSubmitForVerification);
        }

        private static WorkerProfileEntity CreateCompleteProfile()
        {
            var profile = CreateProfile();
            profile.FirstName = "Worker";
            profile.LastName = "One";
            profile.IdentityNumber = "9001015009087";
            profile.HasSouthAfricanId = true;
            profile.CurrentCountryId = 1;
            profile.WorkCountryId = 1;
            profile.Addresses.Add(new AddressEntity
            {
                ProfileId = profile.Id,
                Profile = profile,
                Latitude = 0,
                Longitude = 0,
                Location = "1 Main Road",
                City = "Cape Town",
                Province = "Western Cape",
                AddressType = AddressType.Home,
                CreatedUser = profile.UserId,
                CreatedDate = DateTime.UtcNow,
            });
            profile.Occupations.Add(new ProfileOccupationEntity
            {
                ProfileId = profile.Id,
                Profile = profile,
                OccupationId = 1,
                Occupation = new OccupationEntity
                {
                    Id = 1,
                    Code = "DRIVER",
                    Name = "Driver",
                    OccupationCategoryId = 1,
                    OccupationCategory = new OccupationCategoryEntity
                    {
                        Id = 1,
                        Code = "TRANSPORT",
                        Name = "Transport",
                        CreatedUser = profile.UserId,
                        CreatedDate = DateTime.UtcNow,
                    },
                    CreatedUser = profile.UserId,
                    CreatedDate = DateTime.UtcNow,
                },
                VerificationStatus = VerificationStatus.Submitted,
                CreatedUser = profile.UserId,
                CreatedDate = DateTime.UtcNow,
            });
            profile.Documents.Add(new ProfileDocumentEntity
            {
                ProfileId = profile.Id,
                Profile = profile,
                AttachmentId = 1,
                Attachment = new AttachmentsEntity
                {
                    Id = 1,
                    Base64 = "ZmFrZQ==",
                    FileName = "id.pdf",
                    Type = "application/pdf",
                    Size = 100,
                    CreatedUser = profile.UserId,
                    CreatedDate = DateTime.UtcNow,
                },
                DocumentType = DocumentType.Identity,
                Status = VerificationStatus.Submitted,
                ExpiresAt = DateTime.UtcNow.AddDays(30),
                IsActive = true,
                CreatedUser = profile.UserId,
                CreatedDate = DateTime.UtcNow,
            });

            return profile;
        }

        private static WorkerProfileEntity CreateProfile()
        {
            return new WorkerProfileEntity
            {
                Id = 10,
                FirstName = string.Empty,
                LastName = string.Empty,
                NationalityId = 1,
                Nationality = new CountryEntity
                {
                    Id = 1,
                    Code = "ZA",
                    Name = "South Africa",
                    Prefix = "+27",
                    Currency = "ZAR",
                    TimeZone = "Africa/Johannesburg",
                    CreatedUser = "system",
                    CreatedDate = DateTime.UtcNow,
                },
                UserId = "worker-user",
                User = new ApplicationUserEntity
                {
                    Id = "worker-user",
                    UserType = UserType.Worker,
                },
                WorkerStatus = WorkerStatus.Draft,
                CreatedUser = "worker-user",
                CreatedDate = DateTime.UtcNow,
            };
        }
    }
}
