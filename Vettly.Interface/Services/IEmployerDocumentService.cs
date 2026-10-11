// <copyright file="IEmployerDocumentService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;

    /// <summary>
    /// Manages business verification document uploads, retrieval, and deletion for employer profiles.
    /// </summary>
    public interface IEmployerDocumentService
    {
        /// <summary>
        /// Validates the declared upload metadata, creates a pending attachment/document record, and issues
        /// a short-lived SAS URL the client uses to upload the file bytes directly to Azure Blob Storage.
        /// </summary>
        /// <param name="dto">Metadata describing the document type, optional expiry, and declared file properties.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The created document's upload URL, or an error response if the caller/employer profile is not found or the file metadata is invalid.</returns>
        Task<ResponseDto<DocumentUploadUrlResponseDto>> RequestUploadUrlAsync(
            UploadEmployerDocumentDto dto,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Confirms that a previously issued SAS upload actually completed by checking the blob's existence
        /// and server-observed properties, then marks the attachment as uploaded.
        /// </summary>
        /// <param name="documentId">The identifier of the document whose upload to confirm.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The updated document response, or an error response if not found, not owned by the caller, or the blob is missing/invalid.</returns>
        Task<ResponseDto<EmployerDocumentResponseDto>> CompleteUploadAsync(
            int documentId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Issues a short-lived, read-only SAS URL for viewing/downloading an uploaded employer document.
        /// </summary>
        /// <param name="documentId">The identifier of the document to download.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The download URL response, or an error response if not found, not owned by the caller, or not yet uploaded.</returns>
        Task<ResponseDto<DocumentDownloadUrlResponseDto>> GetDownloadUrlAsync(
            int documentId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all active documents uploaded by the authenticated employer.
        /// </summary>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>A list of document responses, or an empty list if none exist.</returns>
        Task<ResponseDto<List<EmployerDocumentResponseDto>>> GetDocumentsAsync(
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Opens the stored content of an employer document for download after verifying caller ownership.
        /// Returns <c>null</c> for documents stored in Azure Blob Storage; callers should use
        /// <see cref="GetDownloadUrlAsync"/> for those instead.
        /// </summary>
        /// <param name="documentId">The identifier of the document to download.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The document content and metadata, or <c>null</c> if not found, not owned by the caller, or stored in Azure.</returns>
        Task<DocumentDownloadDto?> GetDocumentContentAsync(
            int documentId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Soft-deletes an employer document after verifying caller ownership, and deletes the underlying
        /// blob if the attachment was stored in Azure Blob Storage.
        /// </summary>
        /// <param name="documentId">The identifier of the document to delete.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>A success response, or an error response if the document is not found or not owned by the caller.</returns>
        Task<ResponseDto<object>> DeleteDocumentAsync(
            int documentId,
            CancellationToken cancellationToken = default);
    }
}
