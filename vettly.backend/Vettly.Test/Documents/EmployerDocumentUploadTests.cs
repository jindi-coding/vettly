// <copyright file="EmployerDocumentUploadTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.Documents
{
    using System;
    using System.Threading;
    using System.Threading.Tasks;
    using FluentValidation.TestHelper;
    using Mapster;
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
    /// Covers the employer business verification document SAS upload flow: request-URL validation, the
    /// <see cref="EmployerDocumentService.RequestUploadUrlAsync"/>/<see cref="EmployerDocumentService.CompleteUploadAsync"/>/
    /// <see cref="EmployerDocumentService.GetDownloadUrlAsync"/>/<see cref="EmployerDocumentService.DeleteDocumentAsync"/> service
    /// methods, and their interaction with a mocked <see cref="IBlobStorageService"/> and <see cref="IUnitOfWork"/>.
    /// </summary>
    public class EmployerDocumentUploadTests
    {
        /// <summary>
        /// Registers the same <c>EmployerDocumentEntity</c> -&gt; <see cref="EmployerDocumentResponseDto"/> Mapster
        /// mapping that <c>Vettly.Mapping.Profiles.DocumentsMapping</c> registers at application startup. Unit tests
        /// run without the DI container that normally triggers that registration, so <c>document.Adapt&lt;...&gt;()</c>
        /// inside the service under test would otherwise fall back to Mapster's default flattening and leave
        /// computed fields (DocumentTypeName, Status, UploadStatus, etc.) unset.
        /// </summary>
        static EmployerDocumentUploadTests()
        {
            TypeAdapterConfig.GlobalSettings.NewConfig<EmployerDocumentEntity, EmployerDocumentResponseDto>()
                .Map(dest => dest.DocumentType, src => (int)src.DocumentType)
                .Map(dest => dest.DocumentTypeName, src => src.DocumentType.ToString())
                .Map(dest => dest.Status, src => src.Status.ToString())
                .Map(dest => dest.FileName, src => src.Attachment != null ? src.Attachment.FileName : string.Empty)
                .Map(dest => dest.ContentType, src => src.Attachment != null ? src.Attachment.Type : string.Empty)
                .Map(dest => dest.Size, src => src.Attachment != null ? (long)src.Attachment.Size : 0L)
                .Map(dest => dest.IsExpired, src => src.ExpiresAt.HasValue && src.ExpiresAt.Value <= DateTime.UtcNow)
                .Map(dest => dest.UploadStatus, src => src.Attachment != null ? src.Attachment.UploadStatus.ToString() : string.Empty);
        }

        /// <summary>Verifies that a well-formed upload-url request passes validation.</summary>
        [Fact]
        public void Validator_AcceptsValidRequest()
        {
            var validator = new UploadEmployerDocumentDtoValidator();

            var result = validator.TestValidate(ValidRequestModel());

            result.ShouldNotHaveAnyValidationErrors();
        }

        /// <summary>Verifies that a missing file name fails validation.</summary>
        [Fact]
        public void Validator_RejectsMissingFileName()
        {
            var validator = new UploadEmployerDocumentDtoValidator();
            var model = ValidRequestModel();
            model.FileName = string.Empty;

            validator.TestValidate(model).ShouldHaveValidationErrorFor(x => x.FileName);
        }

        /// <summary>Verifies that a missing content type fails validation.</summary>
        [Fact]
        public void Validator_RejectsMissingContentType()
        {
            var validator = new UploadEmployerDocumentDtoValidator();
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
            var validator = new UploadEmployerDocumentDtoValidator();
            var model = ValidRequestModel();
            model.FileSize = fileSize;

            validator.TestValidate(model).ShouldHaveValidationErrorFor(x => x.FileSize);
        }

        /// <summary>Verifies that an out-of-range document type fails validation.</summary>
        [Fact]
        public void Validator_RejectsInvalidDocumentType()
        {
            var validator = new UploadEmployerDocumentDtoValidator();
            var model = ValidRequestModel();
            model.DocumentType = (EmployerDocumentType)999;

            validator.TestValidate(model).ShouldHaveValidationErrorFor(x => x.DocumentType);
        }

        /// <summary>Verifies that requesting an upload URL returns Unauthorized when there is no logged-in user.</summary>
        [Fact]
        public async Task RequestUploadUrlAsync_ReturnsUnauthorized_WhenNotLoggedIn()
        {
            var harness = new ServiceHarness();
            harness.Users.Setup(r => r.GetLoggedInUser()).ReturnsAsync((ApplicationUserEntity?)null);

            var result = await harness.Service.RequestUploadUrlAsync(ValidRequestModel(), CancellationToken.None);

            Assert.Equal(401, result.Validation.Code);
            harness.BlobStorage.Verify(b => b.GenerateUploadSasAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        /// <summary>Verifies that requesting an upload URL returns NotFound when the caller has no resolvable employer profile.</summary>
        [Fact]
        public async Task RequestUploadUrlAsync_ReturnsNotFound_WhenEmployerProfileIsUnresolvable()
        {
            var harness = new ServiceHarness();
            harness.SetupResolvableEmployer();
            harness.Profiles
                .Setup(r => r.GetAsync(
                    It.IsAny<System.Linq.Expressions.Expression<Func<EmployerProfileEntity, bool>>>(),
                    It.IsAny<Func<System.Linq.IQueryable<EmployerProfileEntity>, Microsoft.EntityFrameworkCore.Query.IIncludableQueryable<EmployerProfileEntity, object?>>>(),
                    It.IsAny<bool>(),
                    It.IsAny<bool>()))
                .ReturnsAsync((EmployerProfileEntity?)null);

            var result = await harness.Service.RequestUploadUrlAsync(ValidRequestModel(), CancellationToken.None);

            Assert.Equal(404, result.Validation.Code);
            harness.BlobStorage.Verify(b => b.GenerateUploadSasAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        /// <summary>Verifies that requesting an upload URL returns 400 for a declared content type the upload policy does not allow.</summary>
        [Fact]
        public async Task RequestUploadUrlAsync_ReturnsBadRequest_ForDisallowedContentType()
        {
            var harness = new ServiceHarness();
            harness.SetupResolvableEmployer();
            var model = ValidRequestModel();
            model.ContentType = "text/plain";

            var result = await harness.Service.RequestUploadUrlAsync(model, CancellationToken.None);

            Assert.Equal(400, result.Validation.Code);
            harness.BlobStorage.Verify(b => b.GenerateUploadSasAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        /// <summary>Verifies that requesting an upload URL returns 400 for a declared file size larger than the policy maximum.</summary>
        [Fact]
        public async Task RequestUploadUrlAsync_ReturnsBadRequest_ForOversizedDeclaredSize()
        {
            var harness = new ServiceHarness();
            harness.SetupResolvableEmployer();
            var model = ValidRequestModel();
            model.FileSize = (10 * 1024 * 1024) + 1;

            var result = await harness.Service.RequestUploadUrlAsync(model, CancellationToken.None);

            Assert.Equal(400, result.Validation.Code);
        }

        /// <summary>Verifies that a valid upload-url request creates the pending attachment/document records and returns a 201
        /// with a populated response whose blob name matches exactly what was passed to <see cref="IBlobStorageService.GenerateUploadSasAsync"/>.</summary>
        [Fact]
        public async Task RequestUploadUrlAsync_ReturnsCreated_WithSasUrlForGeneratedBlobName()
        {
            var harness = new ServiceHarness();
            harness.SetupResolvableEmployer();

            string? capturedBlobName = null;
            harness.BlobStorage
                .Setup(b => b.GenerateUploadSasAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .Callback<string, string, CancellationToken>((blobName, _, _) => capturedBlobName = blobName)
                .ReturnsAsync(new SasUploadResult(new Uri("https://blob.test/employers-container/upload?sig=abc"), DateTimeOffset.UtcNow.AddMinutes(15)));

            var result = await harness.Service.RequestUploadUrlAsync(ValidRequestModel(), CancellationToken.None);

            Assert.Equal(201, result.Validation.Code);
            Assert.NotNull(result.Data);
            Assert.Equal(ServiceHarness.CreatedDocumentId, result.Data!.DocumentId);
            Assert.Equal("https://blob.test/employers-container/upload?sig=abc", result.Data.UploadUrl);
            Assert.NotNull(capturedBlobName);
            Assert.Equal(capturedBlobName, result.Data.BlobName);
            Assert.StartsWith($"employers/{ServiceHarness.EmployerProfileId}/companyregistration/{ServiceHarness.CreatedAttachmentId}/", result.Data.BlobName);
            harness.UnitOfWork.Verify(u => u.Commit(It.IsAny<CancellationToken>()), Times.AtLeast(2));
        }

        /// <summary>Verifies that completing an upload marks the attachment as Failed and returns 400 when the blob is missing from storage.</summary>
        [Fact]
        public async Task CompleteUploadAsync_ReturnsBadRequestAndMarksFailed_WhenBlobIsMissing()
        {
            var harness = new ServiceHarness();
            harness.SetupResolvableEmployer();
            var (document, attachment) = harness.CreatePendingDocument(ownerEmployerProfileId: ServiceHarness.EmployerProfileId);
            harness.SetupGetDocument(document);
            harness.BlobStorage.Setup(b => b.ExistsAsync(attachment.BlobName!, It.IsAny<CancellationToken>())).ReturnsAsync(false);

            var result = await harness.Service.CompleteUploadAsync(document.Id, CancellationToken.None);

            Assert.Equal(400, result.Validation.Code);
            Assert.Equal(UploadStatus.Failed, attachment.UploadStatus);
        }

        /// <summary>Verifies that completing an upload with an existing, valid blob updates the attachment's size/content type
        /// from the server-observed properties and marks it Uploaded.</summary>
        [Fact]
        public async Task CompleteUploadAsync_ReturnsSuccessAndMarksUploaded_WhenBlobExistsWithValidProperties()
        {
            var harness = new ServiceHarness();
            harness.SetupResolvableEmployer();
            var (document, attachment) = harness.CreatePendingDocument(ownerEmployerProfileId: ServiceHarness.EmployerProfileId);
            harness.SetupGetDocument(document);
            harness.BlobStorage.Setup(b => b.ExistsAsync(attachment.BlobName!, It.IsAny<CancellationToken>())).ReturnsAsync(true);
            harness.BlobStorage
                .Setup(b => b.GetPropertiesAsync(attachment.BlobName!, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new BlobPropertiesResult(2048, "application/pdf", DateTimeOffset.UtcNow));

            var result = await harness.Service.CompleteUploadAsync(document.Id, CancellationToken.None);

            Assert.Equal(200, result.Validation.Code);
            Assert.NotNull(result.Data);
            Assert.Equal(UploadStatus.Uploaded.ToString(), result.Data!.UploadStatus);
            Assert.Equal(UploadStatus.Uploaded, attachment.UploadStatus);
            Assert.Equal(2048, attachment.Size);
            Assert.Equal("application/pdf", attachment.Type);
            Assert.NotNull(attachment.UploadedAt);
        }

        /// <summary>Verifies that completing an upload for a document owned by a different employer profile returns NotFound
        /// rather than allowing a cross-employer confirmation.</summary>
        [Fact]
        public async Task CompleteUploadAsync_ReturnsNotFound_WhenDocumentBelongsToAnotherEmployer()
        {
            var harness = new ServiceHarness();
            harness.SetupResolvableEmployer();
            var (document, _) = harness.CreatePendingDocument(ownerEmployerProfileId: ServiceHarness.EmployerProfileId + 1);
            harness.SetupGetDocument(document);

            var result = await harness.Service.CompleteUploadAsync(document.Id, CancellationToken.None);

            Assert.Equal(404, result.Validation.Code);
            harness.BlobStorage.Verify(b => b.ExistsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        /// <summary>Verifies that completing an already-uploaded document is idempotent: it returns success without re-checking storage.</summary>
        [Fact]
        public async Task CompleteUploadAsync_IsIdempotent_WhenAlreadyUploaded()
        {
            var harness = new ServiceHarness();
            harness.SetupResolvableEmployer();
            var (document, attachment) = harness.CreatePendingDocument(ownerEmployerProfileId: ServiceHarness.EmployerProfileId);
            attachment.UploadStatus = UploadStatus.Uploaded;
            harness.SetupGetDocument(document);

            var result = await harness.Service.CompleteUploadAsync(document.Id, CancellationToken.None);

            Assert.Equal(200, result.Validation.Code);
            harness.BlobStorage.Verify(b => b.ExistsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        /// <summary>Verifies that a document that has not finished uploading has no download URL issued.</summary>
        [Fact]
        public async Task GetDownloadUrlAsync_ReturnsNotFound_WhenNotYetUploaded()
        {
            var harness = new ServiceHarness();
            harness.SetupResolvableEmployer();
            var (document, _) = harness.CreatePendingDocument(ownerEmployerProfileId: ServiceHarness.EmployerProfileId);
            harness.SetupGetDocument(document);

            var result = await harness.Service.GetDownloadUrlAsync(document.Id, CancellationToken.None);

            Assert.Equal(404, result.Validation.Code);
            harness.BlobStorage.Verify(b => b.GenerateDownloadSasAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        /// <summary>Verifies that an uploaded document returns a populated, short-lived download URL sourced directly from
        /// <see cref="IBlobStorageService.GenerateDownloadSasAsync"/>.</summary>
        [Fact]
        public async Task GetDownloadUrlAsync_ReturnsDownloadUrl_WhenUploaded()
        {
            var harness = new ServiceHarness();
            harness.SetupResolvableEmployer();
            var (document, attachment) = harness.CreatePendingDocument(ownerEmployerProfileId: ServiceHarness.EmployerProfileId);
            attachment.UploadStatus = UploadStatus.Uploaded;
            harness.SetupGetDocument(document);
            harness.BlobStorage.Setup(b => b.ExistsAsync(attachment.BlobName!, It.IsAny<CancellationToken>())).ReturnsAsync(true);
            harness.BlobStorage
                .Setup(b => b.GenerateDownloadSasAsync(attachment.BlobName!, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new SasDownloadResult(new Uri("https://blob.test/employers-container/download?sig=xyz"), DateTimeOffset.UtcNow.AddMinutes(10)));

            var result = await harness.Service.GetDownloadUrlAsync(document.Id, CancellationToken.None);

            Assert.Equal(200, result.Validation.Code);
            Assert.NotNull(result.Data);
            Assert.False(string.IsNullOrWhiteSpace(result.Data!.DownloadUrl));
            Assert.Equal("https://blob.test/employers-container/download?sig=xyz", result.Data.DownloadUrl);
        }

        /// <summary>Verifies that deleting a document deletes the underlying blob using the blob name read from the loaded
        /// attachment record -- there is no client-supplied blob name anywhere in this flow.</summary>
        [Fact]
        public async Task DeleteDocumentAsync_DeletesBlob_UsingStoredBlobName()
        {
            var harness = new ServiceHarness();
            harness.SetupResolvableEmployer();
            var (document, attachment) = harness.CreatePendingDocument(ownerEmployerProfileId: ServiceHarness.EmployerProfileId);
            attachment.UploadStatus = UploadStatus.Uploaded;
            harness.SetupGetDocument(document);
            harness.Documents
                .Setup(r => r.DeleteAsync(document, It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var result = await harness.Service.DeleteDocumentAsync(document.Id, CancellationToken.None);

            Assert.Equal(204, result.Validation.Code);
            harness.BlobStorage.Verify(b => b.DeleteAsync(attachment.BlobName!, It.IsAny<CancellationToken>()), Times.Once);
            Assert.Equal(UploadStatus.Deleted, attachment.UploadStatus);
            Assert.False(document.IsActive);
        }

        private static UploadEmployerDocumentDto ValidRequestModel()
        {
            return new UploadEmployerDocumentDto
            {
                DocumentType = EmployerDocumentType.CompanyRegistration,
                FileName = "registration.pdf",
                ContentType = "application/pdf",
                FileSize = 1024,
            };
        }

        /// <summary>
        /// Builds an <see cref="EmployerDocumentService"/> wired to mocked collaborators, exposing only the
        /// repositories/services the SAS upload flow actually touches.
        /// </summary>
        private sealed class ServiceHarness
        {
            public const int EmployerProfileId = 7;
            public const int CreatedAttachmentId = 42;
            public const int CreatedDocumentId = 100;

            public ServiceHarness()
            {
                this.UnitOfWork = new Mock<IUnitOfWork>();
                this.Users = new Mock<IApplicationUserRepository>();
                this.Profiles = new Mock<IEmployerProfileRepository>();
                this.Attachments = new Mock<IAttachmentsRepository>();
                this.Documents = new Mock<IEmployerDocumentRepository>();
                this.BlobStorage = new Mock<IBlobStorageService>();

                this.UnitOfWork.SetupGet(u => u.ApplicationUserRepository).Returns(this.Users.Object);
                this.UnitOfWork.SetupGet(u => u.EmployerProfileRepository).Returns(this.Profiles.Object);
                this.UnitOfWork.SetupGet(u => u.AttachmentsRepository).Returns(this.Attachments.Object);
                this.UnitOfWork.SetupGet(u => u.EmployerDocumentRepository).Returns(this.Documents.Object);
                this.UnitOfWork.Setup(u => u.Commit(It.IsAny<CancellationToken>())).ReturnsAsync(1);

                this.Attachments
                    .Setup(r => r.CreateAsync(It.IsAny<AttachmentsEntity>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
                    .Callback<AttachmentsEntity, int, CancellationToken>((entity, _, _) => entity.Id = CreatedAttachmentId)
                    .Returns(Task.CompletedTask);

                this.Documents
                    .Setup(r => r.AddAsync(It.IsAny<EmployerDocumentEntity>(), It.IsAny<CancellationToken>()))
                    .Callback<EmployerDocumentEntity, CancellationToken>((entity, _) => entity.Id = CreatedDocumentId)
                    .Returns(Task.CompletedTask);

                this.Service = new EmployerDocumentService(
                    this.UnitOfWork.Object,
                    Mock.Of<IDocumentStorageService>(),
                    this.BlobStorage.Object,
                    NullLogger<EmployerDocumentService>.Instance);
            }

            public EmployerDocumentService Service { get; }

            public Mock<IUnitOfWork> UnitOfWork { get; }

            public Mock<IApplicationUserRepository> Users { get; }

            public Mock<IEmployerProfileRepository> Profiles { get; }

            public Mock<IAttachmentsRepository> Attachments { get; }

            public Mock<IEmployerDocumentRepository> Documents { get; }

            public Mock<IBlobStorageService> BlobStorage { get; }

            /// <summary>Wires up a logged-in employer user with a resolvable employer profile, as required by every method under test.</summary>
            public void SetupResolvableEmployer()
            {
                var user = new ApplicationUserEntity { Id = "user-1", UserType = UserType.Employer };
                var employerProfile = new EmployerProfileEntity
                {
                    Id = EmployerProfileId,
                    UserId = user.Id,
                    User = user,
                    EmployerType = EmployerType.Company,
                    CreatedUser = "system",
                    CreatedDate = DateTime.UtcNow,
                };

                this.Users.Setup(r => r.GetLoggedInUser()).ReturnsAsync(user);
                this.Profiles
                    .Setup(r => r.GetAsync(
                        It.IsAny<System.Linq.Expressions.Expression<Func<EmployerProfileEntity, bool>>>(),
                        It.IsAny<Func<System.Linq.IQueryable<EmployerProfileEntity>, Microsoft.EntityFrameworkCore.Query.IIncludableQueryable<EmployerProfileEntity, object?>>>(),
                        It.IsAny<bool>(),
                        It.IsAny<bool>()))
                    .ReturnsAsync(employerProfile);
            }

            /// <summary>Creates a pending (not-yet-uploaded) document/attachment pair owned by the given employer profile id.</summary>
            public (EmployerDocumentEntity Document, AttachmentsEntity Attachment) CreatePendingDocument(int ownerEmployerProfileId)
            {
                var user = new ApplicationUserEntity { Id = "owner-user", UserType = UserType.Employer };
                var ownerProfile = new EmployerProfileEntity
                {
                    Id = ownerEmployerProfileId,
                    UserId = user.Id,
                    User = user,
                    EmployerType = EmployerType.Company,
                    CreatedUser = "system",
                    CreatedDate = DateTime.UtcNow,
                };

                var attachment = new AttachmentsEntity
                {
                    FileName = "registration.pdf",
                    Size = 1024,
                    Type = "application/pdf",
                    StorageProvider = StorageProvider.Azure,
                    UploadStatus = UploadStatus.PendingUpload,
                    BlobName = $"employers/{ownerEmployerProfileId}/companyregistration/{CreatedAttachmentId}/{Guid.NewGuid():N}.pdf",
                    CreatedUser = "system",
                    CreatedDate = DateTime.UtcNow,
                };

                var document = new EmployerDocumentEntity
                {
                    Id = CreatedDocumentId,
                    EmployerProfileId = ownerEmployerProfileId,
                    EmployerProfile = ownerProfile,
                    AttachmentId = CreatedAttachmentId,
                    Attachment = attachment,
                    DocumentType = EmployerDocumentType.CompanyRegistration,
                    Status = VerificationStatus.Submitted,
                    UploadedAt = DateTime.UtcNow,
                    IsActive = true,
                    CreatedUser = "system",
                    CreatedDate = DateTime.UtcNow,
                };

                return (document, attachment);
            }

            /// <summary>Wires the mocked <see cref="IEmployerDocumentRepository.GetByIdAsync"/> to return the given document.</summary>
            public void SetupGetDocument(EmployerDocumentEntity document)
            {
                this.Documents
                    .Setup(r => r.GetByIdAsync(document.Id, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(document);
            }
        }
    }
}
