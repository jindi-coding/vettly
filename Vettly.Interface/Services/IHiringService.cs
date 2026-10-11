// <copyright file="IHiringService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;

    /// <summary>
    /// Coordinates employer and worker hiring workflows.
    /// </summary>
    public interface IHiringService
    {
        /// <summary>
        /// Creates a detailed hire request from the authenticated employer to a worker.
        /// </summary>
        /// <param name="request">Full hire request details provided by the employer.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The created hire request, or an error response on failure.</returns>
        Task<ResponseDto<HireRequestResponseDto>> CreateHireRequest(CreateHireRequestDto request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Sends a quick hire request from the authenticated employer to the specified worker, applying default values for fields not provided.
        /// </summary>
        /// <param name="workerProfileId">The worker profile to send the request to.</param>
        /// <param name="request">Simplified hire request details provided by the employer.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The created hire request, or an error response on failure.</returns>
        Task<ResponseDto<HireRequestResponseDto>> SendHireRequest(int workerProfileId, SendHireRequestRequestDto request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Accepts a pending hire request on behalf of the authenticated worker.
        /// </summary>
        /// <param name="hireRequestId">The identifier of the hire request to accept.</param>
        /// <param name="request">Optional decision notes from the worker.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated hire request.</returns>
        Task<ResponseDto<HireRequestResponseDto>> AcceptHireRequest(int hireRequestId, HireRequestDecisionDto request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Rejects a pending hire request on behalf of the authenticated worker.
        /// </summary>
        /// <param name="hireRequestId">The identifier of the hire request to reject.</param>
        /// <param name="request">Decision notes including rejection reason.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated hire request.</returns>
        Task<ResponseDto<HireRequestResponseDto>> RejectHireRequest(int hireRequestId, HireRequestDecisionDto request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Transitions an accepted hire request into active hiring, creating the hire contract.
        /// </summary>
        /// <param name="hireRequestId">The hire request to start.</param>
        /// <param name="request">Optional start details from the employer.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated hire request.</returns>
        Task<ResponseDto<HireRequestResponseDto>> StartHiring(int hireRequestId, StartHiringRequestDto? request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns the hire request dashboard for the currently authenticated employer.
        /// </summary>
        /// <param name="request">Filtering and pagination parameters.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Paginated hire request results for the employer.</returns>
        Task<ResponseDto<EmployerHireRequestDashboardResponseDto>> GetEmployerHireRequests(EmployerHireRequestQueryDto request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns the hire request inbox for the currently authenticated worker.
        /// </summary>
        /// <param name="request">Filtering and pagination parameters.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Paginated hire request results for the worker.</returns>
        Task<ResponseDto<WorkerHireRequestInboxResponseDto>> GetWorkerHireRequests(WorkerHireRequestQueryDto request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Expires all hire requests that have passed their expiry date without a worker decision.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>A list of the hire requests that were expired.</returns>
        Task<ResponseDto<List<HireRequestResponseDto>>> ExpireHireRequests(CancellationToken cancellationToken = default);

        /// <summary>
        /// Marks a hire request and its active contract as completed, unlocking rating eligibility for both parties.
        /// </summary>
        /// <param name="hireRequestId">The hire request to complete.</param>
        /// <param name="request">Optional completion notes from the employer.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated hire request.</returns>
        Task<ResponseDto<HireRequestResponseDto>> CompleteHireRequest(int hireRequestId, CompleteHireRequestDto? request, CancellationToken cancellationToken = default);
    }
}
