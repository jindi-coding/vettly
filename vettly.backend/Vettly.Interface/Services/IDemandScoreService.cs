// <copyright file="IDemandScoreService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;

    /// <summary>
    /// Recalculates and reads persisted worker demand scores used by marketplace ranking.
    /// </summary>
    public interface IDemandScoreService
    {
        Task<ResponseDto<AdminDemandScoreRecalculationResultDto>> RecalculateProfileOccupationAsync(int profileOccupationId, CancellationToken cancellationToken = default);

        Task<ResponseDto<AdminDemandScoreRecalculationResultDto>> RecalculateWorkerProfileAsync(int profileId, CancellationToken cancellationToken = default);

        Task<ResponseDto<AdminDemandScoreRecalculationResultDto>> RecalculateAsync(DemandScoreRecalculationRequestDto request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Recalculates demand scores for every active profile occupation; intended for the background scheduler.
        /// </summary>
        /// <param name="cancellationToken">Token used to cancel the operation when the host is shutting down.</param>
        /// <returns>The number of profile occupations whose scores were recalculated.</returns>
        Task<int> RecalculateAllAsync(CancellationToken cancellationToken = default);

        Task<ResponseDto<List<AdminDemandScoreHistoryDto>>> GetHistoryAsync(int profileOccupationId, CancellationToken cancellationToken = default);

        Task<ResponseDto<DemandScoreSearchResponseDto>> SearchAsync(DemandScoreSearchRequestDto request, CancellationToken cancellationToken = default);

        Task<ResponseDto<AdminDemandScoreRecalculationResultDto>> RecalculateAllVisibleWorkersAsync(CancellationToken cancellationToken = default);
    }
}
