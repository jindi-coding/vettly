// <copyright file="ReputationController.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Web.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Vettly.Dto;
    using Vettly.Dto.Response;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Exposes reputation profile endpoints for workers and employers.
    /// </summary>
    [ApiController]
    [Authorize]
    [Route(RouteConstants.ReputationControllerBase)]
    public class ReputationController(IReputationService reputationService) : ControllerBase
    {
        /// <summary>
        /// Returns the reputation profile for the currently authenticated worker. Returns a zeroed default when no ratings exist yet.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Aggregated reputation profile or an empty default.</returns>
        /// <response code="200">Profile returned successfully.</response>
        [Authorize(Policy = AuthPolicyConstants.WorkerOnly)]
        [HttpGet(RouteConstants.ReputationWorkerMe)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<ReputationProfileResponseDto>))]
        public async Task<ActionResult<ResponseDto<ReputationProfileResponseDto>>> GetMyWorkerReputation(CancellationToken cancellationToken)
        {
            var response = await reputationService.GetMyWorkerReputationAsync(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns the reputation profile for a worker.
        /// </summary>
        /// <param name="workerProfileId">The worker profile to retrieve reputation for.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Aggregated reputation profile.</returns>
        /// <response code="200">Profile returned successfully.</response>
        /// <response code="404">No reputation profile exists for this worker.</response>
        [Authorize(Policy = AuthPolicyConstants.ActiveAccountOnly)]
        [HttpGet(RouteConstants.ReputationWorker)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<ReputationProfileResponseDto>))]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ResponseDto<ReputationProfileResponseDto>>> GetWorkerReputation(int workerProfileId, CancellationToken cancellationToken)
        {
            var response = await reputationService.GetWorkerReputationAsync(workerProfileId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns the reputation profile for the currently authenticated employer. Returns a zeroed default when no ratings exist yet.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Aggregated reputation profile or an empty default.</returns>
        /// <response code="200">Profile returned successfully.</response>
        [Authorize(Policy = AuthPolicyConstants.EmployerAccountOnly)]
        [HttpGet(RouteConstants.ReputationEmployerMe)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<ReputationProfileResponseDto>))]
        public async Task<ActionResult<ResponseDto<ReputationProfileResponseDto>>> GetMyEmployerReputation(CancellationToken cancellationToken)
        {
            var response = await reputationService.GetMyEmployerReputationAsync(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns the reputation profile for an employer.
        /// </summary>
        /// <param name="employerProfileId">The employer profile to retrieve reputation for.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Aggregated reputation profile.</returns>
        /// <response code="200">Profile returned successfully.</response>
        /// <response code="404">No reputation profile exists for this employer.</response>
        [Authorize(Policy = AuthPolicyConstants.ActiveAccountOnly)]
        [HttpGet(RouteConstants.ReputationEmployer)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<ReputationProfileResponseDto>))]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ResponseDto<ReputationProfileResponseDto>>> GetEmployerReputation(int employerProfileId, CancellationToken cancellationToken)
        {
            var response = await reputationService.GetEmployerReputationAsync(employerProfileId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Recalculates the reputation profile for a worker; restricted to admin.
        /// </summary>
        /// <param name="workerProfileId">The worker profile to recalculate.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Updated reputation profile.</returns>
        /// <response code="200">Recalculation completed successfully.</response>
        /// <response code="404">Worker has no ratings to recalculate from.</response>
        [Authorize(Policy = AuthPolicyConstants.AdminOnly)]
        [HttpPost(RouteConstants.ReputationRecalculateWorker)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<ReputationProfileResponseDto>))]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ResponseDto<ReputationProfileResponseDto>>> RecalculateWorker(int workerProfileId, CancellationToken cancellationToken)
        {
            var response = await reputationService.RecalculateWorkerReputationAsync(workerProfileId, TriggerReasonConstants.AdminManual, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Recalculates the reputation profile for an employer; restricted to admin.
        /// </summary>
        /// <param name="employerProfileId">The employer profile to recalculate.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Updated reputation profile.</returns>
        /// <response code="200">Recalculation completed successfully.</response>
        /// <response code="404">Employer has no ratings to recalculate from.</response>
        [Authorize(Policy = AuthPolicyConstants.AdminOnly)]
        [HttpPost(RouteConstants.ReputationRecalculateEmployer)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<ReputationProfileResponseDto>))]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ResponseDto<ReputationProfileResponseDto>>> RecalculateEmployer(int employerProfileId, CancellationToken cancellationToken)
        {
            var response = await reputationService.RecalculateEmployerReputationAsync(employerProfileId, TriggerReasonConstants.AdminManual, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }
    }
}
