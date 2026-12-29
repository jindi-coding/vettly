// <copyright file="RatingController.cs" company="Vettly Powered by Jindi Holdings">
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
    /// Exposes rating submission and retrieval endpoints for employers and workers.
    /// </summary>
    [ApiController]
    [Authorize]
    [Route(RouteConstants.RatingControllerBase)]
    public class RatingController(IRatingService ratingService, IRatingEligibilityService eligibilityService) : ControllerBase
    {
        /// <summary>
        /// Returns whether the authenticated user may submit a rating for the given hire request.
        /// </summary>
        /// <param name="hireRequestId">The hire request to evaluate eligibility against.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Eligibility result including direction and reason.</returns>
        /// <response code="200">Eligibility result returned.</response>
        [Authorize(Policy = AuthPolicyConstants.ActiveAccountOnly)]
        [HttpGet(RouteConstants.RatingEligibility)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<RatingEligibilityResponseDto>))]
        public async Task<ActionResult<ResponseDto<RatingEligibilityResponseDto>>> GetEligibility(int hireRequestId, CancellationToken cancellationToken)
        {
            var response = await eligibilityService.GetEligibilityAsync(hireRequestId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Submits a new rating from the authenticated user for a completed hire engagement.
        /// </summary>
        /// <param name="request">Rating payload including criteria scores and written review.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The created rating record.</returns>
        /// <response code="200">Rating submitted successfully.</response>
        /// <response code="400">Not eligible to rate or validation failed.</response>
        [Authorize(Policy = AuthPolicyConstants.ActiveAccountOnly)]
        [HttpPost]
        [ProducesResponseType(200, Type = typeof(ResponseDto<RatingResponseDto>))]
        [ProducesResponseType(400)]
        public async Task<ActionResult<ResponseDto<RatingResponseDto>>> SubmitRating([FromBody] SubmitRatingRequestDto request, CancellationToken cancellationToken)
        {
            var response = await ratingService.SubmitRatingAsync(request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns all ratings linked to the given hire request.
        /// </summary>
        /// <param name="hireRequestId">The hire request whose ratings to retrieve.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>List of ratings for the engagement.</returns>
        /// <response code="200">Ratings returned successfully.</response>
        [Authorize(Policy = AuthPolicyConstants.ActiveAccountOnly)]
        [HttpGet(RouteConstants.RatingHireRequest)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<RatingResponseDto>>))]
        public async Task<ActionResult<ResponseDto<List<RatingResponseDto>>>> GetByHireRequest(int hireRequestId, CancellationToken cancellationToken)
        {
            var response = await ratingService.GetRatingsByHireRequestAsync(hireRequestId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns all ratings received by the currently authenticated worker.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>List of visible rating records.</returns>
        /// <response code="200">Ratings returned successfully.</response>
        [Authorize(Policy = AuthPolicyConstants.WorkerOnly)]
        [HttpGet(RouteConstants.RatingWorkerMe)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<RatingResponseDto>>))]
        public async Task<ActionResult<ResponseDto<List<RatingResponseDto>>>> GetMyWorkerRatings(CancellationToken cancellationToken)
        {
            var response = await ratingService.GetMyWorkerRatingsAsync(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns all public ratings received by a worker.
        /// </summary>
        /// <param name="workerProfileId">The worker profile ID whose ratings to retrieve.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>List of worker ratings.</returns>
        /// <response code="200">Ratings returned successfully.</response>
        [Authorize(Policy = AuthPolicyConstants.ActiveAccountOnly)]
        [HttpGet(RouteConstants.RatingWorker)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<RatingResponseDto>>))]
        public async Task<ActionResult<ResponseDto<List<RatingResponseDto>>>> GetWorkerRatings(int workerProfileId, CancellationToken cancellationToken)
        {
            var response = await ratingService.GetWorkerRatingsAsync(workerProfileId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns all ratings received by the currently authenticated employer.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>List of visible rating records.</returns>
        /// <response code="200">Ratings returned successfully.</response>
        [Authorize(Policy = AuthPolicyConstants.EmployerAccountOnly)]
        [HttpGet(RouteConstants.RatingEmployerMe)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<RatingResponseDto>>))]
        public async Task<ActionResult<ResponseDto<List<RatingResponseDto>>>> GetMyEmployerRatings(CancellationToken cancellationToken)
        {
            var response = await ratingService.GetMyEmployerRatingsAsync(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns all public ratings received by an employer.
        /// </summary>
        /// <param name="employerProfileId">The employer profile ID whose ratings to retrieve.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>List of employer ratings.</returns>
        /// <response code="200">Ratings returned successfully.</response>
        [Authorize(Policy = AuthPolicyConstants.ActiveAccountOnly)]
        [HttpGet(RouteConstants.RatingEmployer)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<RatingResponseDto>>))]
        public async Task<ActionResult<ResponseDto<List<RatingResponseDto>>>> GetEmployerRatings(int employerProfileId, CancellationToken cancellationToken)
        {
            var response = await ratingService.GetEmployerRatingsAsync(employerProfileId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }
    }
}
