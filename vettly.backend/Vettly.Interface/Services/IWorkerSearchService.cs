// <copyright file="IWorkerSearchService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;

    /// <summary>
    /// Centralizes worker marketplace search and privacy-safe result projection.
    /// </summary>
    public interface IWorkerSearchService
    {
        /// <summary>
        /// Searches the worker marketplace using the provided criteria and returns paginated results.
        /// </summary>
        /// <param name="request">Search criteria including filters, sorting, and pagination parameters.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Paginated search results with privacy-filtered worker summaries.</returns>
        Task<ResponseDto<WorkerSearchResultDto>> SearchAsync(WorkerSearchRequestDto request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns a privacy-filtered preview of the specified worker's profile for the authenticated employer.
        /// </summary>
        /// <param name="workerProfileId">The numeric ID of the worker profile to preview.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The worker preview DTO, or a not-found error if the profile does not exist.</returns>
        Task<ResponseDto<EmployerWorkerProfilePreviewDto>> GetPreview(int workerProfileId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Unlocks the full contact details of the specified worker's profile, deducting an unlock credit.
        /// </summary>
        /// <param name="workerProfileId">The numeric ID of the worker profile to unlock.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The unlock response including the revealed contact details, or an error if credits are exhausted.</returns>
        Task<ResponseDto<UnlockWorkerProfileResponseDto>> UnlockWorkerProfile(int workerProfileId, CancellationToken cancellationToken = default);
    }
}
