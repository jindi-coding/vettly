// <copyright file="IWorkerIdentityVerificationService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;

    public interface IWorkerIdentityVerificationService
    {
        Task<ResponseDto<VerifyWorkerIdentityResponse>> VerifyAsync(
            VerifyWorkerIdentityRequest request,
            CancellationToken cancellationToken = default);

        Task<ResponseDto<VerifyWorkerIdentityResponse>> VerifySubjectAsync(
            VerifySubjectIdentityRequest request,
            CancellationToken cancellationToken = default);

        Task<ResponseDto<VerifyWorkerSelfieResponse>> VerifySelfieAsync(
            VerifyWorkerSelfieRequest request,
            CancellationToken cancellationToken = default);

        Task<ResponseDto<VerifyWorkerSelfieResponse>> VerifySubjectSelfieAsync(
            VerifySubjectSelfieRequest request,
            CancellationToken cancellationToken = default);

        Task<ResponseDto<WorkerVerificationSummaryResponseDto>> GetSummaryAsync(
            int profileId,
            CancellationToken cancellationToken = default);

        Task RetryAsync(int verificationRequestId, CancellationToken cancellationToken = default);
    }
}
