// <copyright file="IFileBlobStore.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Entities;

    /// <summary>
    /// Abstracts the raw byte sink for attachments. Implementations persist and read file content
    /// without knowing about validation, document records, or HTTP concerns.
    /// </summary>
    public interface IFileBlobStore
    {
        /// <summary>
        /// Persists the given file bytes and returns a reference describing where they were stored.
        /// </summary>
        /// <param name="content">The raw file bytes.</param>
        /// <param name="contentType">The MIME content type of the file.</param>
        /// <param name="fileName">The original file name (used to derive an object-key name and extension).</param>
        /// <param name="scope">Domain grouping and visibility used to build the object key and pick the bucket.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>A <see cref="BlobRef"/> describing the stored content.</returns>
        Task<BlobRef> PutAsync(
            byte[] content,
            string contentType,
            string fileName,
            AttachmentScope scope,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Opens a readable stream over the bytes referenced by the given attachment.
        /// </summary>
        /// <param name="attachment">The attachment whose content to read.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>A readable stream positioned at the start of the file content.</returns>
        Task<Stream> OpenAsync(AttachmentsEntity attachment, CancellationToken cancellationToken = default);
    }
}
