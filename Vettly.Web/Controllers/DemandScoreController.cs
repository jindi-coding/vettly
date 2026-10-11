// <copyright file="DemandScoreController.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Web.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Exposes admin demand score recalculation and history workflows.
    /// </summary>
    [ApiController]
    [Authorize(Policy = AuthPolicyConstants.AdminOnly)]
    [Route(RouteConstants.DemandScoreControlerBase)]
    public class DemandScoreController(IDemandScoreService demandScoreService) : ControllerBase
    {
        /// <summary>Recalculates the demand score for a single profile occupation.</summary>
        /// <param name="profileOccupationId">The profile occupation identifier to recalculate.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The recalculation result.</returns>
        [HttpPost(RouteConstants.DemandScoreProfileOccupationRecalculate)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<AdminDemandScoreRecalculationResultDto>))]
        public async Task<IActionResult> RecalculateProfileOccupation(int profileOccupationId, CancellationToken cancellationToken)
        {
            var response = await demandScoreService.RecalculateProfileOccupationAsync(profileOccupationId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Recalculates demand scores for all occupations on a specific worker profile.</summary>
        /// <param name="profileId">The worker profile identifier.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The recalculation result.</returns>
        [HttpPost(RouteConstants.DemandScoreProfileRecalculate)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<AdminDemandScoreRecalculationResultDto>))]
        public async Task<IActionResult> RecalculateProfile(int profileId, CancellationToken cancellationToken)
        {
            var response = await demandScoreService.RecalculateWorkerProfileAsync(profileId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Triggers a bulk demand score recalculation for all visible workers.</summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The recalculation result.</returns>
        [HttpPost(RouteConstants.DemandScoreRecalculate)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<AdminDemandScoreRecalculationResultDto>))]
        public async Task<IActionResult> Recalculate(CancellationToken cancellationToken)
        {
            var response = await demandScoreService.RecalculateAllVisibleWorkersAsync(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Returns the demand score calculation history for a profile occupation.</summary>
        /// <param name="profileOccupationId">The profile occupation identifier.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The demand score calculation history.</returns>
        [HttpGet(RouteConstants.DemandScoreProfileOccupationHistory)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<AdminDemandScoreHistoryDto>>))]
        public async Task<IActionResult> GetHistory(int profileOccupationId, CancellationToken cancellationToken)
        {
            var response = await demandScoreService.GetHistoryAsync(profileOccupationId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Searches worker demand scores by name or email.</summary>
        /// <param name="request">Search text and pagination parameters.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The matching demand scores.</returns>
        [HttpGet(RouteConstants.DemandScoreSearch)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<DemandScoreSearchResponseDto>))]
        public async Task<IActionResult> Search([FromQuery] DemandScoreSearchRequestDto request, CancellationToken cancellationToken)
        {
            var response = await demandScoreService.SearchAsync(request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }
    }
}
