// <copyright file="IWorkerOccupationService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;

    /// <summary>
    /// Application service for worker occupation selections during onboarding.
    /// </summary>
    public interface IWorkerOccupationService
    {
        /// <summary>
        /// Returns the available occupation categories and the worker's current selections.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Available occupations grouped by category and the worker's existing selection state.</returns>
        Task<ResponseDto<WorkerOccupationSelectionResponseDto>> GetOccupations(CancellationToken cancellationToken = default);

        /// <summary>
        /// Saves the authenticated worker's occupation selections and advances onboarding state as appropriate.
        /// </summary>
        /// <param name="model">The selected occupation identifiers.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated onboarding response reflecting the new occupation state.</returns>
        Task<ResponseDto<WorkerOnboardingResponseDto>> SelectOccupations(WorkerOccupationSelectionRequestDto model, CancellationToken cancellationToken = default);
    }
}
