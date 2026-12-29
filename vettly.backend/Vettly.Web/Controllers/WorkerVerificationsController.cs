// <copyright file="WorkerVerificationsController.cs" company="Vettly Powered by Jindi Holdings">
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

    /// <summary>
    /// Exposes worker-initiated identity, alive or deceased, and selfie face-match verification endpoints.
    /// </summary>
    [ApiController]
    [Authorize]
    [Route("api/v1/worker-verifications")]
    public sealed class WorkerVerificationsController(
        IWorkerIdentityVerificationService workerIdentityVerificationService) : ControllerBase
    {
        /// <summary>
        /// Runs identity and alive/deceased verification for the authenticated worker in a single VerifyNow call.
        /// </summary>
        /// <param name="request">The subject identity details to verify.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The identity and alive/deceased verification result.</returns>
        [HttpPost("identity")]
        [ProducesResponseType(200, Type = typeof(ResponseDto<VerifyWorkerIdentityResponse>))]
        [ProducesResponseType(400, Type = typeof(ResponseDto<object>))]
        [ProducesResponseType(401)]
        [ProducesResponseType(403, Type = typeof(ResponseDto<VerifyWorkerIdentityResponse>))]
        public async Task<IActionResult> VerifyIdentity(
            VerifyWorkerIdentityRequest request,
            CancellationToken cancellationToken)
        {
            var response = await workerIdentityVerificationService.VerifyAsync(request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Runs identity and alive/deceased verification for the given worker in a single VerifyNow call.
        /// </summary>
        /// <param name="workerId">The worker profile identifier.</param>
        /// <param name="request">The identity details to verify. <c>ProfileId</c> is taken from the route.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The identity and alive/deceased verification result.</returns>
        [HttpPost("{workerId:int}/identity")]
        [ProducesResponseType(200, Type = typeof(ResponseDto<VerifyWorkerIdentityResponse>))]
        [ProducesResponseType(400, Type = typeof(ResponseDto<object>))]
        [ProducesResponseType(401)]
        [ProducesResponseType(403, Type = typeof(ResponseDto<VerifyWorkerIdentityResponse>))]
        public async Task<IActionResult> VerifyIdentityForWorker(
            int workerId,
            VerifyWorkerIdentityRequest request,
            CancellationToken cancellationToken)
        {
            request.ProfileId = workerId;
            var response = await workerIdentityVerificationService.VerifyAsync(request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Runs selfie face-match verification for the authenticated worker as a separate VerifyNow call.
        /// Requires a completed identity verification.
        /// </summary>
        /// <param name="request">The selfie image to verify.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The selfie face-match verification result.</returns>
        [HttpPost("selfie")]
        [ProducesResponseType(200, Type = typeof(ResponseDto<VerifyWorkerSelfieResponse>))]
        [ProducesResponseType(400, Type = typeof(ResponseDto<object>))]
        [ProducesResponseType(401)]
        [ProducesResponseType(403, Type = typeof(ResponseDto<VerifyWorkerSelfieResponse>))]
        public async Task<IActionResult> VerifySelfie(
            VerifyWorkerSelfieRequest request,
            CancellationToken cancellationToken)
        {
            var response = await workerIdentityVerificationService.VerifySelfieAsync(request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Runs selfie face-match verification for the given worker as a separate VerifyNow call.
        /// Requires a completed identity verification.
        /// </summary>
        /// <param name="workerId">The worker profile identifier.</param>
        /// <param name="request">The selfie image to verify. <c>ProfileId</c> is taken from the route.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The selfie face-match verification result.</returns>
        [HttpPost("{workerId:int}/selfie")]
        [ProducesResponseType(200, Type = typeof(ResponseDto<VerifyWorkerSelfieResponse>))]
        [ProducesResponseType(400, Type = typeof(ResponseDto<object>))]
        [ProducesResponseType(401)]
        [ProducesResponseType(403, Type = typeof(ResponseDto<VerifyWorkerSelfieResponse>))]
        public async Task<IActionResult> VerifySelfieForWorker(
            int workerId,
            VerifyWorkerSelfieRequest request,
            CancellationToken cancellationToken)
        {
            request.ProfileId = workerId;
            var response = await workerIdentityVerificationService.VerifySelfieAsync(request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns the consolidated identity, alive/deceased, and selfie verification status for the given worker.
        /// </summary>
        /// <param name="workerId">The worker profile identifier.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The consolidated worker verification status.</returns>
        [HttpGet("{workerId:int}")]
        [ProducesResponseType(200, Type = typeof(ResponseDto<WorkerVerificationSummaryResponseDto>))]
        [ProducesResponseType(401)]
        [ProducesResponseType(403, Type = typeof(ResponseDto<WorkerVerificationSummaryResponseDto>))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetSummary(int workerId, CancellationToken cancellationToken)
        {
            var response = await workerIdentityVerificationService.GetSummaryAsync(workerId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }
    }
}
