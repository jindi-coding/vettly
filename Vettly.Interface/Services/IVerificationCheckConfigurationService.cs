// <copyright file="IVerificationCheckConfigurationService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;
    using Vettly.Enums;

    public interface IVerificationCheckConfigurationService
    {
        Task<ResponseDto<List<VerificationCheckConfigurationResponseDto>>> GetAsync(
            VerificationSubjectType? subjectType = null,
            CancellationToken cancellationToken = default);

        Task<ResponseDto<VerificationCheckConfigurationResponseDto>> CreateAsync(
            VerificationCheckConfigurationRequestDto request,
            CancellationToken cancellationToken = default);

        Task<ResponseDto<VerificationCheckConfigurationResponseDto>> UpdateAsync(
            int id,
            VerificationCheckConfigurationRequestDto request,
            CancellationToken cancellationToken = default);

        Task<ResponseDto<VerificationCheckConfigurationResponseDto>> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default);
    }
}
