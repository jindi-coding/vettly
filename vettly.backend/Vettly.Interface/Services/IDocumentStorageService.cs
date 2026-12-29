// <copyright file="IDocumentStorageService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Entities;

    /// <summary>
    /// Validates and stores uploaded document content behind a reusable storage abstraction.
    /// </summary>
    public interface IDocumentStorageService
    {
        /// <summary>
        /// Validates, stores, and records the uploaded file, returning the persisted attachment entity.
        /// </summary>
        /// <param name="fileName">The original file name supplied by the client.</param>
        /// <param name="contentType">The MIME content type of the uploaded file.</param>
        /// <param name="length">The file size in bytes.</param>
        /// <param name="content">A stream containing the file bytes.</param>
        /// <param name="createdBy">The identity of the user uploading the document.</param>
        /// <param name="scope">Domain grouping and visibility used to organise the stored object.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The persisted attachment entity with its generated storage URL.</returns>
        Task<AttachmentsEntity> StoreAsync(
            string fileName,
            string contentType,
            long length,
            Stream content,
            string createdBy,
            AttachmentScope scope,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Opens a readable stream over the stored content of the given attachment, regardless of
        /// which backend (database Base64 or MinIO object) the bytes live in.
        /// </summary>
        /// <param name="attachment">The attachment whose content to read.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>A readable stream positioned at the start of the file content.</returns>
        Task<Stream> OpenAsync(AttachmentsEntity attachment, CancellationToken cancellationToken = default);
    }
}
