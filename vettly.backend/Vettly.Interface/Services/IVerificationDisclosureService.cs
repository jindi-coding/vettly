// <copyright file="IVerificationDisclosureService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services;

using Vettly.Dto;
using Vettly.Dto.Response;

public interface IVerificationDisclosureService
{
    Task<ResponseDto<List<EmployerWorkerDocumentSummaryDto>>> GetEmployerWorkerDocumentSummariesAsync(
        int workerProfileId,
        string ipAddress,
        string userAgent,
        CancellationToken cancellationToken = default);

    Task<ResponseDto<WorkerVerificationEvidenceDto>> GetEmployerWorkerVerificationEvidenceAsync(
        int workerProfileId,
        string ipAddress,
        string userAgent,
        CancellationToken cancellationToken = default);
}
