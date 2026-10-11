// <copyright file="IVehicleDocumentService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;

    /// <summary>
    /// Manages document uploads, retrieval, deletion, and readiness scoring for employer vehicles.
    /// </summary>
    public interface IVehicleDocumentService
    {
        /// <summary>
        /// Validates the declared upload metadata, creates a pending document record, and issues a
        /// short-lived SAS URL the client can PUT the file bytes to directly against Azure Blob Storage.
        /// </summary>
        /// <param name="vehicleId">The identifier of the vehicle to attach the document to.</param>
        /// <param name="dto">Metadata describing the document type, optional expiry, and declared file properties.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The upload URL response, or an error response if ownership or validation fails.</returns>
        Task<ResponseDto<DocumentUploadUrlResponseDto>> RequestUploadUrlAsync(
            int vehicleId,
            UploadVehicleDocumentDto dto,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Confirms that a previously requested upload actually landed in blob storage, validating the
        /// server-observed size/content type before marking the document as uploaded.
        /// </summary>
        /// <param name="vehicleId">The identifier of the vehicle that owns the document.</param>
        /// <param name="documentId">The identifier of the document whose upload to confirm.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The completed document response, or an error response if ownership, existence, or blob validation fails.</returns>
        Task<ResponseDto<VehicleDocumentResponseDto>> CompleteUploadAsync(
            int vehicleId,
            int documentId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Issues a short-lived, read-only SAS URL for downloading a document that has finished uploading.
        /// </summary>
        /// <param name="vehicleId">The identifier of the vehicle that owns the document.</param>
        /// <param name="documentId">The identifier of the document to download.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The download URL response, or an error response if not found, not owned, or not yet uploaded.</returns>
        Task<ResponseDto<DocumentDownloadUrlResponseDto>> GetDownloadUrlAsync(
            int vehicleId,
            int documentId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all active documents uploaded for the specified vehicle.
        /// </summary>
        /// <param name="vehicleId">The identifier of the vehicle whose documents to retrieve.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>A list of document responses, or an error response if ownership fails.</returns>
        Task<ResponseDto<List<VehicleDocumentResponseDto>>> GetDocumentsAsync(
            int vehicleId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Opens the stored content of a vehicle document for download after verifying caller ownership.
        /// </summary>
        /// <param name="vehicleId">The identifier of the vehicle that owns the document.</param>
        /// <param name="documentId">The identifier of the document to download.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The document content and metadata, or <c>null</c> if not found or not owned by the caller.</returns>
        Task<DocumentDownloadDto?> GetDocumentContentAsync(
            int vehicleId,
            int documentId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Soft-deletes a vehicle document after verifying caller ownership.
        /// </summary>
        /// <param name="vehicleId">The identifier of the vehicle that owns the document.</param>
        /// <param name="documentId">The identifier of the document to delete.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>A success response, or an error response if the document or vehicle is not found or not owned by the caller.</returns>
        Task<ResponseDto<object>> DeleteDocumentAsync(
            int vehicleId,
            int documentId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Calculates the document readiness score and badge for the specified vehicle.
        /// </summary>
        /// <param name="vehicleId">The identifier of the vehicle to assess.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The readiness response including score, badge, documents, and missing recommended types.</returns>
        Task<ResponseDto<VehicleReadinessResponseDto>> GetReadinessAsync(
            int vehicleId,
            CancellationToken cancellationToken = default);
    }
}
