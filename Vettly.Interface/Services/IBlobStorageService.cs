// <copyright file="IBlobStorageService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    /// <summary>
    /// Generates scoped, short-lived SAS URLs against the Azure Blob Storage <c>documents</c> container
    /// and performs blob existence/property/delete operations needed to confirm and manage direct-to-blob
    /// document uploads. Every SAS returned here is scoped to a single blob — never the container or
    /// account — and callers must treat the resulting URLs as secrets (never logged, never persisted).
    /// </summary>
    public interface IBlobStorageService
    {
        /// <summary>
        /// Generates a short-lived SAS URL granting Create+Write on a single blob so the client can
        /// upload directly to Azure Blob Storage without the file passing through the API.
        /// </summary>
        /// <param name="blobName">The unique blob name (object key) within the documents container.</param>
        /// <param name="contentType">The declared content type the client will upload with.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<SasUploadResult> GenerateUploadSasAsync(
            string blobName,
            string contentType,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Generates a short-lived, read-only SAS URL for viewing/downloading a single blob.
        /// </summary>
        /// <param name="blobName">The unique blob name (object key) within the documents container.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<SasDownloadResult> GenerateDownloadSasAsync(
            string blobName,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Deletes the given blob if it exists. No-op if it does not.
        /// </summary>
        /// <param name="blobName">The unique blob name (object key) within the documents container.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task DeleteAsync(string blobName, CancellationToken cancellationToken = default);

        /// <summary>
        /// Checks whether a blob exists in the documents container.
        /// </summary>
        /// <param name="blobName">The unique blob name (object key) within the documents container.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<bool> ExistsAsync(string blobName, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves the server-observed properties (size, content type, last modified) of a blob, used to
        /// verify an upload actually completed before marking a document as uploaded. Returns null if the
        /// blob does not exist.
        /// </summary>
        /// <param name="blobName">The unique blob name (object key) within the documents container.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task<BlobPropertiesResult?> GetPropertiesAsync(string blobName, CancellationToken cancellationToken = default);
    }
}
