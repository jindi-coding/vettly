// <copyright file="ITechnicalCapabilityService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;

    /// <summary>
    /// Manages technical capability profiles and certification documents for workers.
    /// </summary>
    public interface ITechnicalCapabilityService
    {
        /// <summary>
        /// Returns the aggregated capability profile containing all occupation sub-profiles
        /// and certification documents for the specified worker.
        /// </summary>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>
        /// The aggregated profile response, or an error response if the worker profile cannot be found.
        /// Certifications whose expiry date has passed are automatically transitioned to Expired status.
        /// </returns>
        Task<ResponseDto<TechCapabilityProfileResponseDto>> GetCapabilityProfileAsync(
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Creates or updates the capability profile for one occupation of the authenticated worker.
        /// </summary>
        /// <param name="slug">The occupation slug from the route, e.g. "electrician".</param>
        /// <param name="request">The capability profile data to persist.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>A success response, or an error response if validation or lookup fails.</returns>
        Task<ResponseDto<WorkerCapabilityProfileResponseDto>> SaveCapabilityProfileAsync(
            string slug,
            SaveCapabilityProfileRequestDto request,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Validates the declared upload metadata, creates a pending attachment/certification record, and
        /// issues a short-lived SAS URL the client uses to upload the file bytes directly to Azure Blob Storage.
        /// </summary>
        /// <param name="dto">Metadata describing the certification type, optional dates, and declared file properties.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The created certification's upload URL, or an error response if the caller/worker profile is not found or the file metadata is invalid.</returns>
        Task<ResponseDto<DocumentUploadUrlResponseDto>> RequestCertificationUploadUrlAsync(
            UploadCertificationRequestDto dto,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Confirms that a previously issued SAS upload actually completed by checking the blob's existence
        /// and server-observed properties, then marks the attachment as uploaded.
        /// </summary>
        /// <param name="certificationId">The identifier of the certification whose upload to confirm.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The updated certification response, or an error response if not found, not owned by the caller, or the blob is missing/invalid.</returns>
        Task<ResponseDto<WorkerCertificationResponseDto>> CompleteCertificationUploadAsync(
            int certificationId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Issues a short-lived, read-only SAS URL for viewing/downloading an uploaded certification document.
        /// </summary>
        /// <param name="certificationId">The identifier of the certification to download.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The download URL response, or an error response if not found, not owned by the caller, or not yet uploaded.</returns>
        Task<ResponseDto<DocumentDownloadUrlResponseDto>> GetCertificationDownloadUrlAsync(
            int certificationId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all active certification documents for the authenticated worker.
        /// </summary>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>A list of certification documents, or an error response if the worker profile cannot be found.</returns>
        Task<ResponseDto<List<WorkerCertificationResponseDto>>> GetWorkerCertificationsAsync(
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Soft-deletes a certification document after verifying caller ownership.
        /// </summary>
        /// <param name="certificationId">The identifier of the certification to delete.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>A success response, or an error response if the certification is not found or not owned by the caller.</returns>
        Task<ResponseDto<object>> DeleteCertificationAsync(
            int certificationId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns the aggregated capability profile (all occupation sub-profiles and certifications)
        /// for a worker identified by their numeric profile ID. Used by employer-facing endpoints.
        /// </summary>
        Task<ResponseDto<TechCapabilityProfileResponseDto>> GetCapabilityProfileByWorkerProfileIdAsync(
            int workerProfileId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns the raw file content for a specific certification belonging to the given worker profile.
        /// Used by employer-facing endpoints to allow document preview without requiring worker auth.
        /// </summary>
        Task<ResponseDto<CertificationFileResponseDto>> GetCertificationFileAsync(
            int workerProfileId,
            int certificationId,
            CancellationToken cancellationToken = default);
    }
}
