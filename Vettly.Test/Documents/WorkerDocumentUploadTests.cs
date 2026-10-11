// <copyright file="WorkerDocumentUploadTests.cs" company="Vettly Powered by Jindi Holdings">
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
    using Vettly.Dto.Response;
    using Vettly.Entities;
    using Vettly.Entities.Account;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Repositories;
    using Vettly.Interface.Services;
    using Vettly.Service;
    using Vettly.Validations.Requests;

    /// <summary>
    /// Covers the worker document SAS upload flow: request-URL validation, the
    /// <see cref="WorkerVerificationService.RequestDocumentUploadUrl"/>/<see cref="WorkerVerificationService.CompleteDocumentUpload"/>/
    /// <see cref="WorkerVerificationService.GetDocumentDownloadUrl"/> service methods, and their interaction with a mocked
    /// <see cref="IBlobStorageService"/> and <see cref="IUnitOfWork"/>.
    /// </summary>
    public class WorkerDocumentUploadTests
    {
        /// <summary>Verifies that a well-formed upload-url request passes validation.</summary>
        [Fact]
        public void Validator_AcceptsValidRequest()
        {
            var validator = new WorkerDocumentUploadRequestDtoValidator();

            var result = validator.TestValidate(ValidRequestModel());

            result.ShouldNotHaveAnyValidationErrors();
        }

        /// <summary>Verifies that a missing file name fails validation.</summary>
        [Fact]
        public void Validator_RejectsMissingFileName()
        {
            var validator = new WorkerDocumentUploadRequestDtoValidator();
            var model = ValidRequestModel();
            model.FileName = string.Empty;

            validator.TestValidate(model).ShouldHaveValidationErrorFor(x => x.FileName);
        }

        /// <summary>Verifies that a missing content type fails validation.</summary>
        [Fact]
        public void Validator_RejectsMissingContentType()
        {
            var validator = new WorkerDocumentUploadRequestDtoValidator();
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
            var validator = new WorkerDocumentUploadRequestDtoValidator();
            var model = ValidRequestModel();
            model.FileSize = fileSize;

            validator.TestValidate(model).ShouldHaveValidationErrorFor(x => x.FileSize);
        }

        /// <summary>Verifies that an out-of-range document type fails validation.</summary>
        [Fact]
        public void Validator_RejectsInvalidDocumentType()
        {
            var validator = new WorkerDocumentUploadRequestDtoValidator();
            var model = ValidRequestModel();
            model.DocumentType = (DocumentType)999;

            validator.TestValidate(model).ShouldHaveValidationErrorFor(x => x.DocumentType);
        }

        /// <summary>Verifies that requesting an upload URL returns NotFound when the caller has no resolvable worker profile.</summary>
        [Fact]
        public async Task RequestDocumentUploadUrl_ReturnsNotFound_WhenProfileIsUnresolvable()
        {
            var harness = new ServiceHarness();
            harness.Users.Setup(r => r.GetLoggedInUser()).ReturnsAsync((ApplicationUserEntity?)null);

            var result = await harness.Service.RequestDocumentUploadUrl(ValidRequestModel(), CancellationToken.None);

            Assert.Equal(404, result.Validation.Code);
            harness.BlobStorage.Verify(b => b.GenerateUploadSasAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        /// <summary>Verifies that requesting an upload URL returns 400 for a declared content type the upload policy does not allow.</summary>
        [Fact]
        public async Task RequestDocumentUploadUrl_ReturnsBadRequest_ForDisallowedContentType()
        {
            var harness = new ServiceHarness();
            harness.SetupResolvableWorker();
            var model = ValidRequestModel();
            model.ContentType = "text/plain";

            var result = await harness.Service.RequestDocumentUploadUrl(model, CancellationToken.None);

            Assert.Equal(400, result.Validation.Code);
            harness.BlobStorage.Verify(b => b.GenerateUploadSasAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        /// <summary>Verifies that requesting an upload URL returns 400 for a declared file size larger than the policy maximum.</summary>
        [Fact]
        public async Task RequestDocumentUploadUrl_ReturnsBadRequest_ForOversizedDeclaredSize()
        {
            var harness = new ServiceHarness();
            harness.SetupResolvableWorker();
            var model = ValidRequestModel();
            model.FileSize = (10 * 1024 * 1024) + 1;

            var result = await harness.Service.RequestDocumentUploadUrl(model, CancellationToken.None);

            Assert.Equal(400, result.Validation.Code);
        }

        /// <summary>Verifies that a valid upload-url request creates the pending attachment/document records and returns a 201
        /// with a populated response whose blob name matches exactly what was passed to <see cref="IBlobStorageService.GenerateUploadSasAsync"/>.</summary>
        [Fact]
        public async Task RequestDocumentUploadUrl_ReturnsCreated_WithSasUrlForGeneratedBlobName()
        {
            var harness = new ServiceHarness();
            harness.SetupResolvableWorker();

            string? capturedBlobName = null;
            harness.BlobStorage
                .Setup(b => b.GenerateUploadSasAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .Callback<string, string, CancellationToken>((blobName, _, _) => capturedBlobName = blobName)
                .ReturnsAsync(new SasUploadResult(new Uri("https://blob.test/workers-container/upload?sig=abc"), DateTimeOffset.UtcNow.AddMinutes(15)));

            var result = await harness.Service.RequestDocumentUploadUrl(ValidRequestModel(), CancellationToken.None);

            Assert.Equal(201, result.Validation.Code);
            Assert.NotNull(result.Data);
            Assert.Equal(ServiceHarness.CreatedDocumentId, result.Data!.DocumentId);
            Assert.Equal("https://blob.test/workers-container/upload?sig=abc", result.Data.UploadUrl);
            Assert.NotNull(capturedBlobName);
            Assert.Equal(capturedBlobName, result.Data.BlobName);
            Assert.StartsWith($"workers/{ServiceHarness.WorkerProfileId}/identity/{ServiceHarness.CreatedAttachmentId}/", result.Data.BlobName);
            harness.UnitOfWork.Verify(u => u.Commit(It.IsAny<CancellationToken>()), Times.AtLeast(2));
        }

        /// <summary>Verifies that completing an upload marks the attachment as Failed and returns 400 when the blob is missing from storage.</summary>
        [Fact]
        public async Task CompleteDocumentUpload_ReturnsBadRequestAndMarksFailed_WhenBlobIsMissing()
        {
            var harness = new ServiceHarness();
            harness.SetupResolvableWorker();
            var (document, attachment) = harness.CreatePendingDocument(ownerProfileId: ServiceHarness.WorkerProfileId);
            harness.SetupGetDocument(document);
            harness.BlobStorage.Setup(b => b.ExistsAsync(attachment.BlobName!, It.IsAny<CancellationToken>())).ReturnsAsync(false);

            var result = await harness.Service.CompleteDocumentUpload(document.Id, CancellationToken.None);

            Assert.Equal(400, result.Validation.Code);
            Assert.Equal(UploadStatus.Failed, attachment.UploadStatus);
        }

        /// <summary>Verifies that completing an upload with an existing, valid blob updates the attachment's size/content type
        /// from the server-observed properties and marks it Uploaded.</summary>
        [Fact]
        public async Task CompleteDocumentUpload_ReturnsSuccessAndMarksUploaded_WhenBlobExistsWithValidProperties()
        {
            var harness = new ServiceHarness();
            harness.SetupResolvableWorker();
            var (document, attachment) = harness.CreatePendingDocument(ownerProfileId: ServiceHarness.WorkerProfileId);
            harness.SetupGetDocument(document);
            harness.BlobStorage.Setup(b => b.ExistsAsync(attachment.BlobName!, It.IsAny<CancellationToken>())).ReturnsAsync(true);
            harness.BlobStorage
                .Setup(b => b.GetPropertiesAsync(attachment.BlobName!, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new BlobPropertiesResult(2048, "application/pdf", DateTimeOffset.UtcNow));

            // Ensure download SAS generation is mocked so MapWorkerDocument can produce a file URL
            harness.BlobStorage
                .Setup(b => b.GenerateDownloadSasAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new SasDownloadResult(new Uri("https://blob.test/workers-container/download?sig=abc"), DateTimeOffset.UtcNow.AddMinutes(15)));

            var result = await harness.Service.CompleteDocumentUpload(document.Id, CancellationToken.None);

            Assert.Equal(200, result.Validation.Code);
            Assert.NotNull(result.Data);
            Assert.Equal(UploadStatus.Uploaded.ToString(), result.Data!.UploadStatus);
            Assert.Equal(UploadStatus.Uploaded, attachment.UploadStatus);
            Assert.Equal(2048, attachment.Size);
            Assert.Equal("application/pdf", attachment.Type);
            Assert.NotNull(attachment.UploadedAt);
        }

        /// <summary>Verifies that completing an upload for a document owned by a different worker profile returns NotFound
        /// rather than allowing a cross-worker confirmation.</summary>
        [Fact]
        public async Task CompleteDocumentUpload_ReturnsNotFound_WhenDocumentBelongsToAnotherProfile()
        {
            var harness = new ServiceHarness();
            harness.SetupResolvableWorker();
            var (document, _) = harness.CreatePendingDocument(ownerProfileId: ServiceHarness.WorkerProfileId + 1);
            harness.SetupGetDocument(document);

            var result = await harness.Service.CompleteDocumentUpload(document.Id, CancellationToken.None);

            Assert.Equal(404, result.Validation.Code);
            harness.BlobStorage.Verify(b => b.ExistsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        /// <summary>Verifies that completing an already-uploaded document is idempotent: it returns success without re-checking storage.</summary>
        [Fact]
        public async Task CompleteDocumentUpload_IsIdempotent_WhenAlreadyUploaded()
        {
            var harness = new ServiceHarness();
            harness.SetupResolvableWorker();
            var (document, attachment) = harness.CreatePendingDocument(ownerProfileId: ServiceHarness.WorkerProfileId);
            attachment.UploadStatus = UploadStatus.Uploaded;
            harness.SetupGetDocument(document);

            // MapWorkerDocument will try to generate a download SAS for uploaded attachments; mock it here.
            harness.BlobStorage
                .Setup(b => b.GenerateDownloadSasAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new SasDownloadResult(new Uri("https://blob.test/workers-container/download?sig=abc"), DateTimeOffset.UtcNow.AddMinutes(15)));

            var result = await harness.Service.CompleteDocumentUpload(document.Id, CancellationToken.None);

            Assert.Equal(200, result.Validation.Code);
            harness.BlobStorage.Verify(b => b.ExistsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        /// <summary>Verifies that a document that has not finished uploading has no download URL issued.</summary>
        [Fact]
        public async Task GetDocumentDownloadUrl_ReturnsNotFound_WhenNotYetUploaded()
        {
            var harness = new ServiceHarness();
            harness.SetupResolvableWorker();
            var (document, _) = harness.CreatePendingDocument(ownerProfileId: ServiceHarness.WorkerProfileId);
            harness.SetupGetDocument(document);

            var result = await harness.Service.GetDocumentDownloadUrl(document.Id, CancellationToken.None);

            Assert.Equal(404, result.Validation.Code);
            harness.BlobStorage.Verify(b => b.GenerateDownloadSasAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        /// <summary>Verifies that an uploaded document returns a populated, short-lived download URL sourced directly from
        /// <see cref="IBlobStorageService.GenerateDownloadSasAsync"/>.</summary>
        [Fact]
        public async Task GetDocumentDownloadUrl_ReturnsDownloadUrl_WhenUploaded()
        {
            var harness = new ServiceHarness();
            harness.SetupResolvableWorker();
            var (document, attachment) = harness.CreatePendingDocument(ownerProfileId: ServiceHarness.WorkerProfileId);
            attachment.UploadStatus = UploadStatus.Uploaded;
            harness.SetupGetDocument(document);
            harness.BlobStorage.Setup(b => b.ExistsAsync(attachment.BlobName!, It.IsAny<CancellationToken>())).ReturnsAsync(true);
            harness.BlobStorage
                .Setup(b => b.GenerateDownloadSasAsync(attachment.BlobName!, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new SasDownloadResult(new Uri("https://blob.test/workers-container/download?sig=xyz"), DateTimeOffset.UtcNow.AddMinutes(10)));

            var result = await harness.Service.GetDocumentDownloadUrl(document.Id, CancellationToken.None);

            Assert.Equal(200, result.Validation.Code);
            Assert.NotNull(result.Data);
            Assert.False(string.IsNullOrWhiteSpace(result.Data!.DownloadUrl));
            Assert.Equal("https://blob.test/workers-container/download?sig=xyz", result.Data.DownloadUrl);
        }

        private static WorkerDocumentUploadRequestDto ValidRequestModel()
        {
            return new WorkerDocumentUploadRequestDto
            {
                DocumentType = DocumentType.Identity,
                FileName = "id.pdf",
                ContentType = "application/pdf",
                FileSize = 1024,
            };
        }

        /// <summary>
        /// Builds a <see cref="WorkerVerificationService"/> wired to mocked collaborators, exposing only the
        /// repositories/services the SAS upload flow actually touches.
        /// </summary>
        private sealed class ServiceHarness
        {
            public const int WorkerProfileId = 5;
            public const int CreatedAttachmentId = 42;
            public const int CreatedDocumentId = 100;

            public ServiceHarness()
            {
                this.UnitOfWork = new Mock<IUnitOfWork>();
                this.Users = new Mock<IApplicationUserRepository>();
                this.Profiles = new Mock<IWorkerProfileRepository>();
                this.Attachments = new Mock<IAttachmentsRepository>();
                this.Documents = new Mock<IProfileDocumentRepository>();
                this.History = new Mock<IVerificationHistoryRepository>();
                this.BlobStorage = new Mock<IBlobStorageService>();

                this.UnitOfWork.SetupGet(u => u.ApplicationUserRepository).Returns(this.Users.Object);
                this.UnitOfWork.SetupGet(u => u.ProfileRepository).Returns(this.Profiles.Object);
                this.UnitOfWork.SetupGet(u => u.AttachmentsRepository).Returns(this.Attachments.Object);
                this.UnitOfWork.SetupGet(u => u.ProfileDocumentRepository).Returns(this.Documents.Object);
                this.UnitOfWork.SetupGet(u => u.VerificationHistoryRepository).Returns(this.History.Object);
                this.UnitOfWork.Setup(u => u.Commit(It.IsAny<CancellationToken>())).ReturnsAsync(1);

                this.Attachments
                    .Setup(r => r.CreateAsync(It.IsAny<AttachmentsEntity>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
                    .Callback<AttachmentsEntity, int, CancellationToken>((entity, _, _) => entity.Id = CreatedAttachmentId)
                    .Returns(Task.CompletedTask);

                this.Documents
                    .Setup(r => r.CreateAsync(It.IsAny<ProfileDocumentEntity>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
                    .Callback<ProfileDocumentEntity, int, CancellationToken>((entity, _, _) => entity.Id = CreatedDocumentId)
                    .Returns(Task.CompletedTask);

                this.History
                    .Setup(r => r.CreateAsync(It.IsAny<VerificationHistoryEntity>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
                    .Returns(Task.CompletedTask);

                this.Service = new WorkerVerificationService(
                    NullLogger<WorkerVerificationService>.Instance,
                    this.UnitOfWork.Object,
                    Mock.Of<IDocumentStorageService>(),
                    Mock.Of<IVerificationWorkflowService>(),
                    Mock.Of<IDemandScoreService>(),
                    Mock.Of<ITransactionalEmailService>(),
                    this.BlobStorage.Object);
            }

            public WorkerVerificationService Service { get; }

            public Mock<IUnitOfWork> UnitOfWork { get; }

            public Mock<IApplicationUserRepository> Users { get; }

            public Mock<IWorkerProfileRepository> Profiles { get; }

            public Mock<IAttachmentsRepository> Attachments { get; }

            public Mock<IProfileDocumentRepository> Documents { get; }

            public Mock<IVerificationHistoryRepository> History { get; }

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

            /// <summary>Creates a pending (not-yet-uploaded) document/attachment pair owned by the given profile id.</summary>
            public (ProfileDocumentEntity Document, AttachmentsEntity Attachment) CreatePendingDocument(int ownerProfileId)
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
                    FileName = "id.pdf",
                    Size = 1024,
                    Type = "application/pdf",
                    StorageProvider = StorageProvider.Azure,
                    UploadStatus = UploadStatus.PendingUpload,
                    BlobName = $"workers/{ownerProfileId}/identity/{CreatedAttachmentId}/{Guid.NewGuid():N}.pdf",
                    CreatedUser = "system",
                    CreatedDate = DateTime.UtcNow,
                };

                var document = new ProfileDocumentEntity
                {
                    Id = CreatedDocumentId,
                    ProfileId = ownerProfileId,
                    Profile = ownerProfile,
                    AttachmentId = CreatedAttachmentId,
                    Attachment = attachment,
                    DocumentType = DocumentType.Identity,
                    Status = VerificationStatus.Submitted,
                    SubmittedAt = DateTime.UtcNow,
                    IsActive = true,
                    CreatedUser = "system",
                    CreatedDate = DateTime.UtcNow,
                };

                return (document, attachment);
            }

            /// <summary>Wires the mocked <see cref="IProfileDocumentRepository.GetAsync"/> to return the given document
            /// regardless of the predicate/include/tracking arguments passed by the service under test.</summary>
            public void SetupGetDocument(ProfileDocumentEntity document)
            {
                this.Documents
                    .Setup(r => r.GetAsync(
                        It.IsAny<Expression<Func<ProfileDocumentEntity, bool>>>(),
                        It.IsAny<Func<System.Linq.IQueryable<ProfileDocumentEntity>, IIncludableQueryable<ProfileDocumentEntity, object?>>>(),
                        It.IsAny<bool>(),
                        It.IsAny<bool>()))
                    .ReturnsAsync(document);
            }
        }
    }
}
