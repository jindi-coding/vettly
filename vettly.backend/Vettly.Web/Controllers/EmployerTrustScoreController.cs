// <copyright file="EmployerTrustScoreController.cs" company="Vettly Powered by Jindi Holdings">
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
    /// Exposes employer trust score retrieval and recalculation endpoints.
    /// </summary>
    [ApiController]
    [Authorize]
    [Route(RouteConstants.EmployerTrustControllerBase)]
    public class EmployerTrustScoreController(IEmployerTrustScoreService employerTrustScoreService) : ControllerBase
    {
        /// <summary>
        /// Returns the current trust score for an employer.
        /// </summary>
        /// <param name="employerProfileId">The employer profile whose trust score to retrieve.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Trust score record.</returns>
        /// <response code="200">Trust score returned successfully.</response>
        /// <response code="404">No trust score exists for this employer yet.</response>
        [Authorize(Policy = AuthPolicyConstants.ActiveAccountOnly)]
        [HttpGet(RouteConstants.EmployerTrustByProfile)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<EmployerTrustScoreResponseDto>))]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ResponseDto<EmployerTrustScoreResponseDto>>> GetTrustScore(int employerProfileId, CancellationToken cancellationToken)
        {
            var response = await employerTrustScoreService.GetAsync(employerProfileId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Recalculates the trust score for an employer; restricted to admin.
        /// </summary>
        /// <param name="employerProfileId">The employer profile to recalculate for.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Updated trust score record.</returns>
        /// <response code="200">Recalculation completed successfully.</response>
        /// <response code="404">Employer has no ratings to recalculate from.</response>
        [Authorize(Policy = AuthPolicyConstants.AdminOnly)]
        [HttpPost(RouteConstants.EmployerTrustRecalculate)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<EmployerTrustScoreResponseDto>))]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ResponseDto<EmployerTrustScoreResponseDto>>> RecalculateTrustScore(int employerProfileId, CancellationToken cancellationToken)
        {
            var response = await employerTrustScoreService.RecalculateAsync(employerProfileId, TriggerReasonConstants.AdminManual, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }
    }
}
