// <copyright file="IVerificationService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;
    using Vettly.Enums;

    public interface IVerificationService
    {
        Task<ResponseDto<VerificationRequestResponseDto>> StartIdentityVerificationAsync(
            StartIdentityVerificationRequestDto request,
            CancellationToken cancellationToken = default);

        Task<ResponseDto<VerificationStatusResponseDto>> GetStatusAsync(
            int? verificationRequestId = null,
            CancellationToken cancellationToken = default);

        Task<ResponseDto<VerificationStatusResponseDto>> GetMineAsync(
            VerificationSubjectType? subjectType = null,
            CancellationToken cancellationToken = default);

        Task<ResponseDto<VerificationStatusResponseDto>> GetAdminQueueAsync(CancellationToken cancellationToken = default);

        /// <summary>Recomputes whether a subject's overall verification status is currently "Verified" from source records.</summary>
        Task<bool> IsSubjectFullyVerifiedAsync(
            VerificationSubjectType subjectType,
            int subjectId,
            CancellationToken cancellationToken = default);

        Task<ResponseDto<WorkerVerificationEvidenceDto>> GetWorkerEvidenceForAdminAsync(
            int workerProfileId,
            CancellationToken cancellationToken = default);

        Task<ResponseDto<VerificationTransactionHistoryResponseDto>> GetAdminTransactionsAsync(
            int verificationRequestId,
            CancellationToken cancellationToken = default);

        Task<ResponseDto<VerificationRequestResponseDto>> ReviewManualVerificationAsync(
            int verificationRequestId,
            ManualVerificationReviewRequestDto request,
            CancellationToken cancellationToken = default);

        Task<ResponseDto<AdminVerificationOperationResponseDto>> ReconcileAdminVerificationAsync(
            int verificationRequestId,
            CancellationToken cancellationToken = default);

        Task<ResponseDto<AdminVerificationOperationResponseDto>> RetryAdminVerificationAsync(
            int verificationRequestId,
            AdminVerificationRetryRequestDto request,
            CancellationToken cancellationToken = default);

        Task<ResponseDto<AdminVerificationOperationResponseDto>> RestartAdminVerificationAsync(
            int verificationRequestId,
            AdminVerificationRestartRequestDto request,
            CancellationToken cancellationToken = default);

        Task<ResponseDto<UploadSelfieResponseDto>> UploadSelfieAsync(
            string fileName,
            string contentType,
            long length,
            Stream content,
            CancellationToken cancellationToken = default);
    }
}
