// <copyright file="IEmployerService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Response;
    using Vettly.Entities.Account;

    /// <summary>
    /// Provides employer access checks and privacy-aware worker marketplace reads.
    /// </summary>
    public interface IEmployerService
    {
        /// <summary>
        /// Evaluates the current marketplace access state for the given employer profile.
        /// </summary>
        /// <param name="profile">The employer profile entity to evaluate, or null if no profile exists.</param>
        /// <returns>An access response indicating whether the employer can search and hire workers.</returns>
        EmployerAccessResponseDto EvaluateAccess(EmployerProfileEntity? profile);

        /// <summary>
        /// Returns the marketplace access state for the currently authenticated employer.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Access response for the authenticated employer.</returns>
        Task<ResponseDto<EmployerAccessResponseDto>> GetAccess(CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns the list of worker profiles visible to the currently authenticated employer, applying privacy rules.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>A list of privacy-filtered worker profile summaries.</returns>
        Task<ResponseDto<List<EmployerWorkerProfileSummaryDto>>> GetVisibleWorkers(CancellationToken cancellationToken = default);
    }
}
