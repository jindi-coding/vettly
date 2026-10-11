// <copyright file="CertificationUploadTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.Documents
{
    using System;
    using System.Linq.Expressions;
    using System.Threading;
    using System.Threading.Tasks;
    using FluentValidation.TestHelper;
    using Microsoft.EntityFrameworkCore.Query;
    using Microsoft.Extensions.Logging.Abstractions;
    using Moq;
    using Vettly.Dto.Requests;
    using Vettly.Entities;
    using Vettly.Entities.Account;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Repositories;
    using Vettly.Interface.Services;
    using Vettly.Service;
    using Vettly.Validations.Requests;

    /// <summary>
    /// Covers the worker certification SAS upload flow: request-URL validation, the
    /// <see cref="TechnicalCapabilityService.RequestCertificationUploadUrlAsync"/>/
    /// <see cref="TechnicalCapabilityService.CompleteCertificationUploadAsync"/>/
    /// <see cref="TechnicalCapabilityService.GetCertificationDownloadUrlAsync"/> service methods, and their
    /// interaction with a mocked <see cref="IBlobStorageService"/> and <see cref="IUnitOfWork"/>. Also covers
    /// blob cleanup on <see cref="TechnicalCapabilityService.DeleteCertificationAsync"/>.
    /// </summary>
    public class CertificationUploadTests
    {
        /// <summary>Verifies that a well-formed upload-url request passes validation.</summary>
        [Fact]
        public void Validator_AcceptsValidRequest()
        {
            var validator = new UploadCertificationRequestDtoValidator();

            var result = validator.TestValidate(ValidRequestModel());

            result.ShouldNotHaveAnyValidationErrors();
        }

        /// <summary>Verifies that the pre-existing metadata rules (type key, occupation slug, dates) still hold.</summary>
        [Fact]
        public void Validator_RejectsInvalidMetadata()
        {
            var validator = new UploadCertificationRequestDtoValidator();

            var missingTypeKey = ValidRequestModel();
            missingTypeKey.CertificationTypeKey = string.Empty;
            validator.TestValidate(missingTypeKey).ShouldHaveValidationErrorFor(x => x.CertificationTypeKey);

            var badSlug = ValidRequestModel();
            badSlug.OccupationSlug = "Not A Slug";
            validator.TestValidate(badSlug).ShouldHaveValidationErrorFor(x => x.OccupationSlug);

            var futureIssueDate = ValidRequestModel();
            futureIssueDate.IssueDate = DateTime.UtcNow.AddDays(5);
            validator.TestValidate(futureIssueDate).ShouldHaveValidationErrorFor(x => x.IssueDate);

            var pastExpiryDate = ValidRequestModel();
            pastExpiryDate.ExpiryDate = DateTime.UtcNow.AddDays(-5);
            validator.TestValidate(pastExpiryDate).ShouldHaveValidationErrorFor(x => x.ExpiryDate);
        }

        /// <summary>Verifies that a missing file name fails validation.</summary>
        [Fact]
        public void Validator_RejectsMissingFileName()
        {
            var validator = new UploadCertificationRequestDtoValidator();
            var model = ValidRequestModel();
            model.FileName = string.Empty;

            validator.TestValidate(model).ShouldHaveValidationErrorFor(x => x.FileName);
        }

        /// <summary>Verifies that a missing content type fails validation.</summary>
        [Fact]
        public void Validator_RejectsMissingContentType()
        {
            var validator = new UploadCertificationRequestDtoValidator();
            var model = ValidRequestModel();
            model.ContentType = string.Empty;

            validator.TestValidate(model).ShouldHaveValidationErrorFor(x => x.ContentType);
        }

        /// <summary>Verifies that a zero or negative declared file size fails validation.</summary>
        /// <param name="fileSize">The invalid file size to validate.</param>
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Validator_RejectsNonPositiveFileSize(long fileSize)
        {
            var validator = new UploadCertificationRequestDtoValidator();
            var model = ValidRequestModel();
            model.FileSize = fileSize;

            validator.TestValidate(model).ShouldHaveValidationErrorFor(x => x.FileSize);
        }

        /// <summary>Verifies that requesting an upload URL returns Unauthorized when there is no logged-in user.</summary>
        [Fact]
        public async Task RequestCertificationUploadUrlAsync_ReturnsUnauthorized_WhenNoLoggedInUser()
        {
            var harness = new ServiceHarness();
            harness.Users.Setup(r => r.GetLoggedInUser()).ReturnsAsync((ApplicationUserEntity?)null);

            var result = await harness.Service.RequestCertificationUploadUrlAsync(ValidRequestModel(), CancellationToken.None);

            Assert.Equal(401, result.Validation.Code);
            harness.BlobStorage.Verify(b => b.GenerateUploadSasAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        /// <summary>Verifies that requesting an upload URL returns NotFound when the caller has no resolvable worker profile.</summary>
        [Fact]
        public async Task RequestCertificationUploadUrlAsync_ReturnsNotFound_WhenProfileIsUnresolvable()
        {
            var harness = new ServiceHarness();
            harness.Users.Setup(r => r.GetLoggedInUser()).ReturnsAsync(new ApplicationUserEntity { Id = "user-1", UserType = UserType.Worker });
            harness.Profiles
                .Setup(r => r.GetAsync(
                    It.IsAny<Expression<Func<WorkerProfileEntity, bool>>>(),
                    It.IsAny<Func<System.Linq.IQueryable<WorkerProfileEntity>, IIncludableQueryable<WorkerProfileEntity, object?>>>(),
                    It.IsAny<bool>(),
                    It.IsAny<bool>()))
                .ReturnsAsync((WorkerProfileEntity?)null);

            var result = await harness.Service.RequestCertificationUploadUrlAsync(ValidRequestModel(), CancellationToken.None);

            Assert.Equal(404, result.Validation.Code);
            harness.BlobStorage.Verify(b => b.GenerateUploadSasAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        /// <summary>Verifies that requesting an upload URL returns 400 for declared file metadata the upload policy rejects.</summary>
        [Fact]
        public async Task RequestCertificationUploadUrlAsync_ReturnsBadRequest_ForInvalidFileMetadata()
        {
            var harness = new ServiceHarness();
            harness.SetupResolvableWorker();
            var model = ValidRequestModel();
            model.ContentType = "text/plain";

            var result = await harness.Service.RequestCertificationUploadUrlAsync(model, CancellationToken.None);

            Assert.Equal(400, result.Validation.Code);
            harness.BlobStorage.Verify(b => b.GenerateUploadSasAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        /// <summary>Verifies that a valid upload-url request creates the pending attachment/certification records and
        /// returns 201 with a populated DTO whose blob name matches what was passed to
        /// <see cref="IBlobStorageService.GenerateUploadSasAsync"/>.</summary>
        [Fact]
        public async Task RequestCertificationUploadUrlAsync_ReturnsCreated_WithSasUrlForGeneratedBlobName()
        {
            var harness = new ServiceHarness();
            harness.SetupResolvableWorker();

            string? capturedBlobName = null;
            harness.BlobStorage
                .Setup(b => b.GenerateUploadSasAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .Callback<string, string, CancellationToken>((blobName, _, _) => capturedBlobName = blobName)
                .ReturnsAsync(new SasUploadResult(new Uri("https://blob.test/certs-container/upload?sig=abc"), DateTimeOffset.UtcNow.AddMinutes(15)));

            var result = await harness.Service.RequestCertificationUploadUrlAsync(ValidRequestModel(), CancellationToken.None);

            Assert.Equal(201, result.Validation.Code);
            Assert.NotNull(result.Data);
            Assert.Equal(ServiceHarness.CreatedCertificationId, result.Data!.DocumentId);
            Assert.Equal("https://blob.test/certs-container/upload?sig=abc", result.Data.UploadUrl);
            Assert.NotNull(capturedBlobName);
            Assert.Equal(capturedBlobName, result.Data.BlobName);
            Assert.StartsWith($"workers/{ServiceHarness.WorkerProfileId}/certifications/{ServiceHarness.CreatedAttachmentId}/", result.Data.BlobName);
            harness.UnitOfWork.Verify(u => u.Commit(It.IsAny<CancellationToken>()), Times.AtLeast(2));
        }

        /// <summary>Verifies that completing an upload marks the attachment as Failed and returns 400 when the blob is missing from storage.</summary>
        [Fact]
        public async Task CompleteCertificationUploadAsync_ReturnsBadRequestAndMarksFailed_WhenBlobIsMissing()
        {
            var harness = new ServiceHarness();
            harness.SetupResolvableWorker();
            var (certification, attachment) = harness.CreatePendingCertification(ownerProfileId: ServiceHarness.WorkerProfileId);
            harness.SetupGetCertification(certification);
            harness.BlobStorage.Setup(b => b.ExistsAsync(attachment.BlobName!, It.IsAny<CancellationToken>())).ReturnsAsync(false);

            var result = await harness.Service.CompleteCertificationUploadAsync(certification.Id, CancellationToken.None);

            Assert.Equal(400, result.Validation.Code);
            Assert.Equal(UploadStatus.Failed, attachment.UploadStatus);
        }

        /// <summary>Verifies that completing an upload with an existing, valid blob updates the attachment's size/content
        /// type from the server-observed properties and marks it Uploaded.</summary>
        [Fact]
        public async Task CompleteCertificationUploadAsync_ReturnsSuccessAndMarksUploaded_WhenBlobExistsWithValidProperties()
        {
            var harness = new ServiceHarness();
            harness.SetupResolvableWorker();
            var (certification, attachment) = harness.CreatePendingCertification(ownerProfileId: ServiceHarness.WorkerProfileId);
            harness.SetupGetCertification(certification);
            harness.BlobStorage.Setup(b => b.ExistsAsync(attachment.BlobName!, It.IsAny<CancellationToken>())).ReturnsAsync(true);
            harness.BlobStorage
                .Setup(b => b.GetPropertiesAsync(attachment.BlobName!, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new BlobPropertiesResult(2048, "application/pdf", DateTimeOffset.UtcNow));

            var result = await harness.Service.CompleteCertificationUploadAsync(certification.Id, CancellationToken.None);

            Assert.Equal(200, result.Validation.Code);
            Assert.NotNull(result.Data);
            Assert.Equal(UploadStatus.Uploaded.ToString(), result.Data!.UploadStatus);
            Assert.Equal(UploadStatus.Uploaded, attachment.UploadStatus);
            Assert.Equal(2048, attachment.Size);
            Assert.Equal("application/pdf", attachment.Type);
            Assert.NotNull(attachment.UploadedAt);
        }

        /// <summary>Verifies that completing an upload for a certification belonging to a different worker profile
        /// returns NotFound rather than allowing a cross-worker confirmation.</summary>
        [Fact]
        public async Task CompleteCertificationUploadAsync_ReturnsNotFound_WhenCertificationBelongsToAnotherProfile()
        {
            var harness = new ServiceHarness();
            harness.SetupResolvableWorker();
            var (certification, _) = harness.CreatePendingCertification(ownerProfileId: ServiceHarness.WorkerProfileId + 1);
            harness.SetupGetCertification(certification);

            var result = await harness.Service.CompleteCertificationUploadAsync(certification.Id, CancellationToken.None);

            Assert.Equal(404, result.Validation.Code);
            harness.BlobStorage.Verify(b => b.ExistsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        /// <summary>Verifies that completing an already-uploaded certification is idempotent: it returns success
        /// without re-checking storage.</summary>
        [Fact]
        public async Task CompleteCertificationUploadAsync_IsIdempotent_WhenAlreadyUploaded()
        {
            var harness = new ServiceHarness();
            harness.SetupResolvableWorker();
            var (certification, attachment) = harness.CreatePendingCertification(ownerProfileId: ServiceHarness.WorkerProfileId);
            attachment.UploadStatus = UploadStatus.Uploaded;
            harness.SetupGetCertification(certification);

            var result = await harness.Service.CompleteCertificationUploadAsync(certification.Id, CancellationToken.None);

            Assert.Equal(200, result.Validation.Code);
            harness.BlobStorage.Verify(b => b.ExistsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        /// <summary>Verifies that a certification whose upload has not completed has no download URL issued.</summary>
        [Fact]
        public async Task GetCertificationDownloadUrlAsync_ReturnsNotFound_WhenNotYetUploaded()
        {
            var harness = new ServiceHarness();
            harness.SetupResolvableWorker();
            var (certification, _) = harness.CreatePendingCertification(ownerProfileId: ServiceHarness.WorkerProfileId);
            harness.SetupGetCertification(certification);

            var result = await harness.Service.GetCertificationDownloadUrlAsync(certification.Id, CancellationToken.None);

            Assert.Equal(404, result.Validation.Code);
            harness.BlobStorage.Verify(b => b.GenerateDownloadSasAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        /// <summary>Verifies that an uploaded certification returns a populated, short-lived download URL sourced
        /// directly from <see cref="IBlobStorageService.GenerateDownloadSasAsync"/>.</summary>
        [Fact]
        public async Task GetCertificationDownloadUrlAsync_ReturnsDownloadUrl_WhenUploaded()
        {
            var harness = new ServiceHarness();
            harness.SetupResolvableWorker();
            var (certification, attachment) = harness.CreatePendingCertification(ownerProfileId: ServiceHarness.WorkerProfileId);
            attachment.UploadStatus = UploadStatus.Uploaded;
            harness.SetupGetCertification(certification);
            harness.BlobStorage.Setup(b => b.ExistsAsync(attachment.BlobName!, It.IsAny<CancellationToken>())).ReturnsAsync(true);
            harness.BlobStorage
                .Setup(b => b.GenerateDownloadSasAsync(attachment.BlobName!, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new SasDownloadResult(new Uri("https://blob.test/certs-container/download?sig=xyz"), DateTimeOffset.UtcNow.AddMinutes(10)));

            var result = await harness.Service.GetCertificationDownloadUrlAsync(certification.Id, CancellationToken.None);

            Assert.Equal(200, result.Validation.Code);
            Assert.NotNull(result.Data);
            Assert.Equal("https://blob.test/certs-container/download?sig=xyz", result.Data!.DownloadUrl);
        }

        /// <summary>Verifies that deleting a certification with a stored blob deletes that exact blob from storage
        /// and marks the attachment Deleted.</summary>
        [Fact]
        public async Task DeleteCertificationAsync_DeletesStoredBlob()
        {
            var harness = new ServiceHarness();
            harness.SetupResolvableWorker();
            var (certification, attachment) = harness.CreatePendingCertification(ownerProfileId: ServiceHarness.WorkerProfileId);
            attachment.UploadStatus = UploadStatus.Uploaded;
            harness.SetupGetCertification(certification);

            var result = await harness.Service.DeleteCertificationAsync(certification.Id, CancellationToken.None);

            Assert.Equal(200, result.Validation.Code);
            harness.BlobStorage.Verify(b => b.DeleteAsync(attachment.BlobName!, It.IsAny<CancellationToken>()), Times.Once);
            Assert.Equal(UploadStatus.Deleted, attachment.UploadStatus);
        }

        private static UploadCertificationRequestDto ValidRequestModel()
        {
            return new UploadCertificationRequestDto
            {
                CertificationTypeKey = "wireman-license",
                OccupationSlug = "electrician",
                FileName = "wireman.pdf",
                ContentType = "application/pdf",
                FileSize = 1024,
            };
        }

        /// <summary>
        /// Builds a <see cref="TechnicalCapabilityService"/> wired to mocked collaborators, exposing only the
        /// repositories/services the certification SAS upload flow actually touches.
        /// </summary>
        private sealed class ServiceHarness
        {
            public const int WorkerProfileId = 5;
            public const int CreatedAttachmentId = 42;
            public const int CreatedCertificationId = 100;

            public ServiceHarness()
            {
                this.UnitOfWork = new Mock<IUnitOfWork>();
                this.Users = new Mock<IApplicationUserRepository>();
                this.Profiles = new Mock<IWorkerProfileRepository>();
                this.Attachments = new Mock<IAttachmentsRepository>();
                this.Certifications = new Mock<IWorkerCertificationRepository>();
                this.BlobStorage = new Mock<IBlobStorageService>();

                this.UnitOfWork.SetupGet(u => u.ApplicationUserRepository).Returns(this.Users.Object);
                this.UnitOfWork.SetupGet(u => u.ProfileRepository).Returns(this.Profiles.Object);
                this.UnitOfWork.SetupGet(u => u.AttachmentsRepository).Returns(this.Attachments.Object);
                this.UnitOfWork.SetupGet(u => u.WorkerCertificationRepository).Returns(this.Certifications.Object);
                this.UnitOfWork.Setup(u => u.Commit(It.IsAny<CancellationToken>())).ReturnsAsync(1);

                this.Attachments
                    .Setup(r => r.CreateAsync(It.IsAny<AttachmentsEntity>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
                    .Callback<AttachmentsEntity, int, CancellationToken>((entity, _, _) => entity.Id = CreatedAttachmentId)
                    .Returns(Task.CompletedTask);

                this.Certifications
                    .Setup(r => r.AddAsync(It.IsAny<WorkerCertificationEntity>(), It.IsAny<CancellationToken>()))
                    .Callback<WorkerCertificationEntity, CancellationToken>((entity, _) => entity.Id = CreatedCertificationId)
                    .Returns(Task.CompletedTask);

                this.Certifications
                    .Setup(r => r.DeleteAsync(It.IsAny<WorkerCertificationEntity>(), It.IsAny<CancellationToken>()))
                    .Returns(Task.CompletedTask);

                this.Service = new TechnicalCapabilityService(
                    this.UnitOfWork.Object,
                    Mock.Of<IDocumentStorageService>(),
                    this.BlobStorage.Object,
                    NullLogger<TechnicalCapabilityService>.Instance);
            }

            public TechnicalCapabilityService Service { get; }

            public Mock<IUnitOfWork> UnitOfWork { get; }

            public Mock<IApplicationUserRepository> Users { get; }

            public Mock<IWorkerProfileRepository> Profiles { get; }

            public Mock<IAttachmentsRepository> Attachments { get; }

            public Mock<IWorkerCertificationRepository> Certifications { get; }

            public Mock<IBlobStorageService> BlobStorage { get; }

            /// <summary>Wires up a logged-in worker user with a resolvable profile, as required by every method under test.</summary>
            public void SetupResolvableWorker()
            {
                var country = new CountryEntity
                {
                    Code = "ZA",
                    Name = "South Africa",
                    Prefix = "+27",
                    Currency = "ZAR",
                    TimeZone = "Africa/Johannesburg",
                    CreatedUser = "system",
                    CreatedDate = DateTime.UtcNow,
                };
                var user = new ApplicationUserEntity { Id = "user-1", UserType = UserType.Worker };
                var profile = new WorkerProfileEntity
                {
                    Id = WorkerProfileId,
                    FirstName = "Jane",
                    LastName = "Doe",
                    NationalityId = 1,
                    Nationality = country,
                    UserId = user.Id,
                    User = user,
                    CreatedUser = "system",
                    CreatedDate = DateTime.UtcNow,
                };
                user.Profile = profile;

                this.Users.Setup(r => r.GetLoggedInUser()).ReturnsAsync(user);
                this.Profiles
                    .Setup(r => r.GetAsync(
                        It.IsAny<Expression<Func<WorkerProfileEntity, bool>>>(),
                        It.IsAny<Func<System.Linq.IQueryable<WorkerProfileEntity>, IIncludableQueryable<WorkerProfileEntity, object?>>>(),
                        It.IsAny<bool>(),
                        It.IsAny<bool>()))
                    .ReturnsAsync(profile);
            }

            /// <summary>Creates a pending (not-yet-uploaded) certification/attachment pair owned by the given profile id.</summary>
            public (WorkerCertificationEntity Certification, AttachmentsEntity Attachment) CreatePendingCertification(int ownerProfileId)
            {
                var country = new CountryEntity
                {
                    Code = "ZA",
                    Name = "South Africa",
                    Prefix = "+27",
                    Currency = "ZAR",
                    TimeZone = "Africa/Johannesburg",
                    CreatedUser = "system",
                    CreatedDate = DateTime.UtcNow,
                };
                var user = new ApplicationUserEntity { Id = "owner-user", UserType = UserType.Worker };
                var ownerProfile = new WorkerProfileEntity
                {
                    Id = ownerProfileId,
                    FirstName = "Owner",
                    LastName = "Worker",
                    NationalityId = 1,
                    Nationality = country,
                    UserId = user.Id,
                    User = user,
                    CreatedUser = "system",
                    CreatedDate = DateTime.UtcNow,
                };

                var attachment = new AttachmentsEntity
                {
                    FileName = "wireman.pdf",
                    Size = 1024,
                    Type = "application/pdf",
                    StorageProvider = StorageProvider.Azure,
                    UploadStatus = UploadStatus.PendingUpload,
                    BlobName = $"workers/{ownerProfileId}/certifications/{CreatedAttachmentId}/{Guid.NewGuid():N}.pdf",
                    CreatedUser = "system",
                    CreatedDate = DateTime.UtcNow,
                };

                var certification = new WorkerCertificationEntity
                {
                    Id = CreatedCertificationId,
                    WorkerProfileId = ownerProfileId,
                    WorkerProfile = ownerProfile,
                    AttachmentId = CreatedAttachmentId,
                    Attachment = attachment,
                    OccupationSlug = "electrician",
                    CertificationTypeKey = "wireman-license",
                    CertificateName = "Wireman's License",
                    Status = CertificationVerificationStatus.Uploaded,
                    UploadedAt = DateTime.UtcNow,
                    IsActive = true,
                    CreatedUser = "system",
                    CreatedDate = DateTime.UtcNow,
                };

                return (certification, attachment);
            }

            /// <summary>Wires the mocked <see cref="IWorkerCertificationRepository.GetByIdAsync"/> to return the given
            /// certification regardless of the id argument passed by the service under test.</summary>
            public void SetupGetCertification(WorkerCertificationEntity certification)
            {
                this.Certifications
                    .Setup(r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(certification);
            }
        }
    }
}
