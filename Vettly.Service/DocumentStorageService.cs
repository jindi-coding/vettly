// <copyright file="DocumentStorageService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Services;

    /// <summary>
    /// Validates uploaded documents and persists them through the configured <see cref="IFileBlobStore"/>
    /// (database Base64 locally, MinIO in production), recording metadata in the attachments table.
    /// </summary>
    internal class DocumentStorageService(IUnitOfWork unitOfWork, IFileBlobStore blobStore) : IDocumentStorageService
    {
        private const int MaxDocumentBytes = 10 * 1024 * 1024;
        private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            "application/pdf",
            "image/jpeg",
            "image/png",
        };

        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".pdf",
            ".jpg",
            ".jpeg",
            ".png",
        };

        /// <inheritdoc/>
        public async Task<AttachmentsEntity> StoreAsync(
            string fileName,
            string contentType,
            long length,
            Stream content,
            string createdBy,
            AttachmentScope scope,
            CancellationToken cancellationToken = default)
        {
            ValidateMetadata(fileName, contentType, length);

            using var memoryStream = new MemoryStream();
            await content.CopyToAsync(memoryStream, cancellationToken);
            var bytes = memoryStream.ToArray();

            if (bytes.Length == 0 || bytes.Length != length || !HasValidSignature(bytes, contentType))
            {
                throw new InvalidOperationException("The uploaded file content does not match the declared document type.");
            }

            var blob = await blobStore.PutAsync(bytes, contentType, fileName, scope, cancellationToken);

            var attachment = new AttachmentsEntity
            {
                StorageProvider = blob.Provider,
                IsPublic = scope.IsPublic,
                Base64 = blob.Base64,
                ObjectKey = blob.ObjectKey,
                FileName = Path.GetFileName(fileName),
                Size = bytes.Length,
                Type = contentType,
                UploadStatus = UploadStatus.Uploaded,
                UploadedAt = DateTime.UtcNow,
                CreatedUser = createdBy,
                CreatedDate = DateTime.UtcNow,
            };

            await unitOfWork.AttachmentsRepository.CreateAsync(attachment, 0, cancellationToken);
            return attachment;
        }

        /// <inheritdoc/>
        public async Task<Stream> OpenAsync(AttachmentsEntity attachment, CancellationToken cancellationToken = default)
        {
            // Database-backed rows are decoded inline so retrieval keeps working even after the live
            // backend is switched to MinIO (existing rows remain StorageProvider.Database). MinIO rows
            // are delegated to the configured blob store, which is the MinIO store in production.
            if (attachment.StorageProvider == StorageProvider.Database)
            {
                if (string.IsNullOrEmpty(attachment.Base64))
                {
                    throw new InvalidOperationException($"Attachment {attachment.Id} has no Base64 content to read.");
                }

                return new MemoryStream(Convert.FromBase64String(attachment.Base64));
            }

            return await blobStore.OpenAsync(attachment, cancellationToken);
        }

        private static void ValidateMetadata(string fileName, string contentType, long length)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(contentType))
            {
                throw new InvalidOperationException("A file name and content type are required.");
            }

            if (length <= 0 || length > MaxDocumentBytes)
            {
                throw new InvalidOperationException("Uploaded documents must be between 1 byte and 10 MB.");
            }

            if (!AllowedContentTypes.Contains(contentType))
            {
                throw new InvalidOperationException("Only PDF, JPEG, and PNG documents are supported.");
            }

            var extension = Path.GetExtension(fileName);
            if (!AllowedExtensions.Contains(extension))
            {
                throw new InvalidOperationException("The uploaded document extension is not supported.");
            }
        }

        private static bool HasValidSignature(byte[] bytes, string contentType)
        {
            return contentType.ToLowerInvariant() switch
            {
                "application/pdf" => bytes.Length >= 4 && bytes[0] == 0x25 && bytes[1] == 0x50 && bytes[2] == 0x44 && bytes[3] == 0x46,
                "image/jpeg" => bytes.Length >= 3 && bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF,
                "image/png" => bytes.Length >= 8 && bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47,
                _ => false,
            };
        }
    }
}
