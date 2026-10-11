// <copyright file="IAdminEmployerDocumentService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;

    public interface IAdminEmployerDocumentService
    {
        Task<ResponseDto<AdminEmployerDocumentQueueResponseDto>> GetDocumentsAsync(
            AdminEmployerDocumentQueryDto query,
            CancellationToken cancellationToken = default);

        Task<ResponseDto<AdminEmployerDocumentDetailDto>> GetDocumentAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<ResponseDto<AdminEmployerDocumentDetailDto>> ReviewDocumentAsync(
            int id,
            ReviewEmployerDocumentRequestDto request,
            CancellationToken cancellationToken = default);
    }
}
