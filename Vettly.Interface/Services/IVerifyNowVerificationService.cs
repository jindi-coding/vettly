// <copyright file="IVerifyNowVerificationService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;

    public interface IVerifyNowVerificationService
    {
        Task<ResponseDto<VerificationRequestResponseDto>> VerifyDocumentOcrAsync(VerifyDocumentOcrRequestDto request, CancellationToken cancellationToken = default);

        Task<ResponseDto<VerificationRequestResponseDto>> VerifyPassportAsync(VerifyPassportRequestDto request, CancellationToken cancellationToken = default);

        Task<ResponseDto<VerificationRequestResponseDto>> VerifyCompanyAsync(VerifyCompanyRequestDto request, CancellationToken cancellationToken = default);

        Task<ResponseDto<VerificationRequestResponseDto>> VerifyVehicleAsync(VerifyVehicleRequestDto request, CancellationToken cancellationToken = default);

        Task<ResponseDto<VerificationRequestResponseDto>> VerifyBankAccountAsync(VerifyBankAccountRequestDto request, CancellationToken cancellationToken = default);

        Task<ResponseDto<VerificationRequestResponseDto>> RunAmlScreeningAsync(AmlScreeningRequestDto request, CancellationToken cancellationToken = default);
    }
}
