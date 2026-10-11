// <copyright file="IWorkerVerificationService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;

    /// <summary>
    /// Coordinates worker document submissions and admin verification review operations.
    /// </summary>
    public interface IWorkerVerificationService
    {
        /// <summary>
        /// Validates the declared upload metadata, creates the pending attachment/document records, and
        /// returns a short-lived SAS URL the client should PUT the file to directly.
        /// </summary>
        Task<ResponseDto<DocumentUploadUrlResponseDto>> RequestDocumentUploadUrl(
            WorkerDocumentUploadRequestDto model,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Confirms a direct-to-blob upload actually completed (blob exists, size/content-type are
        /// valid) and marks the document as uploaded.
        /// </summary>
        Task<ResponseDto<WorkerDocumentResponseDto>> CompleteDocumentUpload(
            int documentId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns a short-lived, read-only SAS URL for the given document, owned by the authenticated worker.
        /// </summary>
        Task<ResponseDto<DocumentDownloadUrlResponseDto>> GetDocumentDownloadUrl(
            int documentId,
            CancellationToken cancellationToken = default);

        /// <summary>Deletes a document owned by the authenticated worker and its stored blob.</summary>
        Task<ResponseDto<object>> DeleteDocumentAsync(
            int documentId,
            CancellationToken cancellationToken = default);

        Task<ResponseDto<List<WorkerDocumentResponseDto>>> GetMyDocuments(CancellationToken cancellationToken = default);

        Task<ResponseDto<AdminVerificationDocumentQueueResponseDto>> GetSubmittedDocuments(AdminVerificationDocumentQueueQueryDto request, CancellationToken cancellationToken = default);

        Task<ResponseDto<AdminVerificationDocumentReviewDetailDto>> ReviewDocument(
            int profileDocumentId,
            AdminDocumentReviewRequestDto model,
            CancellationToken cancellationToken = default);

        Task<ResponseDto<AdminVerificationDocumentReviewDetailDto>> GetDocumentReview(int profileDocumentId, CancellationToken cancellationToken = default);

        Task<ResponseDto<List<VerificationHistoryResponseDto>>> GetModerationHistory(int profileDocumentId, CancellationToken cancellationToken = default);

        Task<ResponseDto<AdminVerificationReviewResponseDto>> ReviewVerification(
            int verificationId,
            AdminVerificationReviewRequestDto model,
            CancellationToken cancellationToken = default);
    }
}
