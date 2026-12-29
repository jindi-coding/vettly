// <copyright file="IVerificationConsentService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;

    public interface IVerificationConsentService
    {
        Task<ResponseDto<VerificationConsentResponseDto>> CaptureConsentAsync(
            VerificationConsentRequestDto request,
            string userIp,
            string userAgent,
            CancellationToken cancellationToken = default);
    }
}
