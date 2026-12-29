// <copyright file="AdminVerificationsController.cs" company="Vettly Powered by Jindi Holdings">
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
    /// Exposes admin endpoints for reviewing, reconciling, and retrying worker verification requests.
    /// </summary>
    [ApiController]
    [Authorize(Policy = AuthPolicyConstants.AdminOnly)]
    [Route("api/v1/admin/verifications")]
    public class AdminVerificationsController(IVerificationService verificationService) : ControllerBase
    {
        /// <summary>
        /// Returns the queue of verification requests awaiting admin action.
        /// </summary>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The admin verification queue.</returns>
        [HttpGet]
        [ProducesResponseType(200, Type = typeof(ResponseDto<VerificationStatusResponseDto>))]
        public async Task<IActionResult> GetQueue(CancellationToken cancellationToken)
        {
            var response = await verificationService.GetAdminQueueAsync(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns the verification evidence collected for a worker profile.
        /// </summary>
        /// <param name="workerProfileId">The identifier of the worker profile.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The worker's verification evidence.</returns>
        [HttpGet("workers/{workerProfileId:int}/evidence")]
        [ProducesResponseType(200, Type = typeof(ResponseDto<WorkerVerificationEvidenceDto>))]
        public async Task<IActionResult> GetWorkerEvidence(int workerProfileId, CancellationToken cancellationToken)
        {
            var response = await verificationService.GetWorkerEvidenceForAdminAsync(workerProfileId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns the transaction history for a verification request.
        /// </summary>
        /// <param name="id">The identifier of the verification request.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The verification request's transaction history.</returns>
        [HttpGet("{id:int}/transactions")]
        [ProducesResponseType(200, Type = typeof(ResponseDto<VerificationTransactionHistoryResponseDto>))]
        public async Task<IActionResult> GetTransactions(int id, CancellationToken cancellationToken)
        {
            var response = await verificationService.GetAdminTransactionsAsync(id, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Records an admin's manual review decision for a verification request.
        /// </summary>
        /// <param name="id">The identifier of the verification request.</param>
        /// <param name="request">The review decision and notes.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The updated verification request.</returns>
        [HttpPut("{id:int}/review")]
        [ProducesResponseType(200, Type = typeof(ResponseDto<VerificationRequestResponseDto>))]
        public async Task<IActionResult> Review(int id, ManualVerificationReviewRequestDto request, CancellationToken cancellationToken)
        {
            var response = await verificationService.ReviewManualVerificationAsync(id, request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Reconciles a verification request's status with the upstream provider.
        /// </summary>
        /// <param name="id">The identifier of the verification request.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The result of the reconciliation operation.</returns>
        [HttpPost("{id:int}/reconcile")]
        [ProducesResponseType(200, Type = typeof(ResponseDto<AdminVerificationOperationResponseDto>))]
        public async Task<IActionResult> Reconcile(int id, CancellationToken cancellationToken)
        {
            var response = await verificationService.ReconcileAdminVerificationAsync(id, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Retries a failed verification request.
        /// </summary>
        /// <param name="id">The identifier of the verification request.</param>
        /// <param name="request">The retry options.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The result of the retry operation.</returns>
        [HttpPost("{id:int}/retry")]
        [ProducesResponseType(200, Type = typeof(ResponseDto<AdminVerificationOperationResponseDto>))]
        public async Task<IActionResult> Retry(int id, AdminVerificationRetryRequestDto request, CancellationToken cancellationToken)
        {
            var response = await verificationService.RetryAdminVerificationAsync(id, request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Restarts a verification request from the beginning.
        /// </summary>
        /// <param name="id">The identifier of the verification request.</param>
        /// <param name="request">The restart options.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The result of the restart operation.</returns>
        [HttpPost("{id:int}/restart")]
        [ProducesResponseType(201, Type = typeof(ResponseDto<AdminVerificationOperationResponseDto>))]
        public async Task<IActionResult> Restart(int id, AdminVerificationRestartRequestDto request, CancellationToken cancellationToken)
        {
            var response = await verificationService.RestartAdminVerificationAsync(id, request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }
    }
}
