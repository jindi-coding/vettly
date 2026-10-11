// <copyright file="IReputationService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Response;

    /// <summary>
    /// Calculates and retrieves aggregated reputation profiles for workers and employers.
    /// </summary>
    public interface IReputationService
    {
        /// <summary>
        /// Returns the current reputation profile for a worker.
        /// </summary>
        /// <param name="workerProfileId">The worker profile ID to retrieve reputation for.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Reputation profile, or not-found when no ratings exist yet.</returns>
        Task<ResponseDto<ReputationProfileResponseDto>> GetWorkerReputationAsync(int workerProfileId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns the reputation profile for the currently authenticated worker. Returns a zeroed default when no ratings exist yet.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Reputation profile or a zeroed default; never returns not-found.</returns>
        Task<ResponseDto<ReputationProfileResponseDto>> GetMyWorkerReputationAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns the current reputation profile for an employer.
        /// </summary>
        /// <param name="employerProfileId">The employer profile ID to retrieve reputation for.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Reputation profile, or not-found when no ratings exist yet.</returns>
        Task<ResponseDto<ReputationProfileResponseDto>> GetEmployerReputationAsync(int employerProfileId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns the reputation profile for the currently authenticated employer. Returns a zeroed default when no ratings exist yet.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Reputation profile or a zeroed default; never returns not-found.</returns>
        Task<ResponseDto<ReputationProfileResponseDto>> GetMyEmployerReputationAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Recalculates and persists the reputation profile for a worker, triggered after a rating or dispute change.
        /// </summary>
        /// <param name="workerProfileId">The worker profile to recalculate reputation for.</param>
        /// <param name="triggeredBy">Identity of the actor that triggered recalculation.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Updated reputation profile.</returns>
        Task<ResponseDto<ReputationProfileResponseDto>> RecalculateWorkerReputationAsync(int workerProfileId, string triggeredBy, CancellationToken cancellationToken = default);

        /// <summary>
        /// Recalculates and persists the reputation profile for an employer, triggered after a rating or dispute change.
        /// </summary>
        /// <param name="employerProfileId">The employer profile to recalculate reputation for.</param>
        /// <param name="triggeredBy">Identity of the actor that triggered recalculation.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Updated reputation profile, or not-found when the employer has no ratings.</returns>
        Task<ResponseDto<ReputationProfileResponseDto>> RecalculateEmployerReputationAsync(int employerProfileId, string triggeredBy, CancellationToken cancellationToken = default);
    }
}
