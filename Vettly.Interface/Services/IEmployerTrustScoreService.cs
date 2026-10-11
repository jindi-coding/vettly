// <copyright file="IEmployerTrustScoreService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Response;

    /// <summary>
    /// Calculates and retrieves trust scores for employer profiles.
    /// </summary>
    public interface IEmployerTrustScoreService
    {
        /// <summary>
        /// Returns the current trust score for an employer.
        /// </summary>
        /// <param name="employerProfileId">The employer profile whose trust score to retrieve.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Trust score, or not-found when no worker ratings exist yet.</returns>
        Task<ResponseDto<EmployerTrustScoreResponseDto>> GetAsync(int employerProfileId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Recalculates and persists the trust score for an employer based on current worker ratings.
        /// </summary>
        /// <param name="employerProfileId">The employer profile to recalculate for.</param>
        /// <param name="triggeredBy">Identity of the actor that initiated recalculation.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Updated trust score record, or null when the employer has no ratings.</returns>
        /// <returns>Updated trust score, or not-found when the employer has no ratings.</returns>
        Task<ResponseDto<EmployerTrustScoreResponseDto>> RecalculateAsync(int employerProfileId, string triggeredBy, CancellationToken cancellationToken = default);
    }
}
