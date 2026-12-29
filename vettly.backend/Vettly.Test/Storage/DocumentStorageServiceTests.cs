// <copyright file="DocumentStorageServiceTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.Storage
{
    using System.Text;
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Services;
    using Vettly.Service;
    using Vettly.Service.Storage;

    /// <summary>Covers document storage across the database-backed and MinIO-backed blob stores, and the document storage service's provider-based dispatch.</summary>
    public class DocumentStorageServiceTests
    {
        private static readonly byte[] SampleBytes = Encoding.UTF8.GetBytes("hello vettly document");
        private static readonly AttachmentScope SampleScope = new("workers", "42", "Identity");

        /// <summary>Verifies that the database blob store stores content as base64 without assigning an object key.</summary>
        /// <returns>A task representing the asynchronous test.</returns>
        [Fact]
        public async Task DatabaseBlobStore_PutAsync_StoresBase64AndNoObjectKey()
        {
            var store = new DatabaseBlobStore();

            var blob = await store.PutAsync(SampleBytes, "application/pdf", "doc.pdf", SampleScope);

            Assert.Equal(StorageProvider.Database, blob.Provider);
            Assert.Equal(Convert.ToBase64String(SampleBytes), blob.Base64);
            Assert.Null(blob.ObjectKey);
        }

        /// <summary>Verifies that opening a database-stored attachment decodes its base64 content back to the original bytes.</summary>
        /// <returns>A task representing the asynchronous test.</returns>
        [Fact]
        public async Task DatabaseBlobStore_OpenAsync_RoundTripsOriginalBytes()
        {
            var store = new DatabaseBlobStore();
            var attachment = NewAttachment(StorageProvider.Database, base64: Convert.ToBase64String(SampleBytes));

            await using var stream = await store.OpenAsync(attachment);
            var read = await ReadAllBytesAsync(stream);

            Assert.Equal(SampleBytes, read);
        }

        /// <summary>Verifies that opening a database-provider attachment decodes its base64 content inline without calling the blob store.</summary>
        /// <returns>A task representing the asynchronous test.</returns>
        [Fact]
        public async Task OpenAsync_WhenDatabaseProvider_DecodesBase64WithoutTouchingBlobStore()
        {
            // unitOfWork and blobStore are unused on the Database read path, so a throwing blob store
            // proves the decode happens inline.
            var service = new DocumentStorageService(unitOfWork: null!, blobStore: new ThrowingBlobStore());
            var attachment = NewAttachment(StorageProvider.Database, base64: Convert.ToBase64String(SampleBytes));

            await using var stream = await service.OpenAsync(attachment);
            var read = await ReadAllBytesAsync(stream);

            Assert.Equal(SampleBytes, read);
        }

        /// <summary>Verifies that opening a MinIO-provider attachment delegates to the underlying blob store.</summary>
        /// <returns>A task representing the asynchronous test.</returns>
        [Fact]
        public async Task OpenAsync_WhenMinioProvider_DelegatesToBlobStore()
        {
            var delegated = false;
            var service = new DocumentStorageService(
                unitOfWork: null!,
                blobStore: new CapturingBlobStore(() => delegated = true));
            var attachment = NewAttachment(StorageProvider.Minio, objectKey: "attachments/abc.pdf");

            await using var stream = await service.OpenAsync(attachment);

            Assert.True(delegated);
        }

        /// <summary>Verifies that opening a database-provider attachment with no stored base64 content throws an invalid operation exception.</summary>
        /// <returns>A task representing the asynchronous test.</returns>
        [Fact]
        public async Task OpenAsync_WhenDatabaseProviderHasNoBase64_Throws()
        {
            var service = new DocumentStorageService(unitOfWork: null!, blobStore: new ThrowingBlobStore());
            var attachment = NewAttachment(StorageProvider.Database, base64: null);

            await Assert.ThrowsAsync<InvalidOperationException>(() => service.OpenAsync(attachment));
        }

        private static AttachmentsEntity NewAttachment(
            StorageProvider provider,
            string? base64 = null,
            string? objectKey = null) => new()
            {
                StorageProvider = provider,
                Base64 = base64,
                ObjectKey = objectKey,
                FileName = "doc.pdf",
                Size = SampleBytes.Length,
                Type = "application/pdf",
                CreatedUser = "test-user",
                CreatedDate = DateTime.UtcNow,
            };

        private static async Task<byte[]> ReadAllBytesAsync(Stream stream)
        {
            using var memory = new MemoryStream();
            await stream.CopyToAsync(memory);
            return memory.ToArray();
        }

        private sealed class ThrowingBlobStore : IFileBlobStore
        {
            public Task<BlobRef> PutAsync(byte[] content, string contentType, string fileName, AttachmentScope scope, CancellationToken cancellationToken = default)
                => throw new InvalidOperationException("PutAsync should not be called.");

            public Task<Stream> OpenAsync(AttachmentsEntity attachment, CancellationToken cancellationToken = default)
                => throw new InvalidOperationException("OpenAsync should not be called for database-backed attachments.");
        }

        private sealed class CapturingBlobStore(Action onOpen) : IFileBlobStore
        {
            public Task<BlobRef> PutAsync(byte[] content, string contentType, string fileName, AttachmentScope scope, CancellationToken cancellationToken = default)
                => Task.FromResult(new BlobRef(StorageProvider.Minio, null, "workers/42/Identity/x"));

            public Task<Stream> OpenAsync(AttachmentsEntity attachment, CancellationToken cancellationToken = default)
            {
                onOpen();
                return Task.FromResult<Stream>(new MemoryStream(SampleBytes));
            }
        }
    }
}
