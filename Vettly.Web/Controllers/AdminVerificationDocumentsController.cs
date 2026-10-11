// <copyright file="AdminVerificationDocumentsController.cs" company="Vettly Powered by Jindi Holdings">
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
    /// Exposes admin endpoints for reviewing worker-submitted verification documents.
    /// </summary>
    [ApiController]
    [Authorize(Policy = AuthPolicyConstants.AdminOnly)]
    [Route("api/v1/admin/verification-documents")]
    public class AdminVerificationDocumentsController(IWorkerVerificationService workerVerificationService) : ControllerBase
    {
        /// <summary>
        /// Returns the queue of submitted verification documents matching the given filter.
        /// </summary>
        /// <param name="request">The filter criteria for the document queue.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The matching verification documents.</returns>
        [HttpGet]
        [ProducesResponseType(200, Type = typeof(ResponseDto<AdminVerificationDocumentQueueResponseDto>))]
        public async Task<IActionResult> GetDocuments([FromQuery] AdminVerificationDocumentQueueQueryDto request, CancellationToken cancellationToken)
        {
            var response = await workerVerificationService.GetSubmittedDocuments(request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns the review details for a single verification document.
        /// </summary>
        /// <param name="id">The identifier of the verification document.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The verification document's review details.</returns>
        [HttpGet("{id:int}")]
        [ProducesResponseType(200, Type = typeof(ResponseDto<AdminVerificationDocumentReviewDetailDto>))]
        public async Task<IActionResult> GetDocumentDetail(int id, CancellationToken cancellationToken)
        {
            var response = await workerVerificationService.GetDocumentReview(id, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Records an admin's review decision for a verification document.
        /// </summary>
        /// <param name="id">The identifier of the verification document.</param>
        /// <param name="request">The review decision and notes.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The updated verification document review details.</returns>
        [HttpPut("{id:int}/review")]
        [ProducesResponseType(200, Type = typeof(ResponseDto<AdminVerificationDocumentReviewDetailDto>))]
        public async Task<IActionResult> ReviewDocument(int id, [FromBody] AdminDocumentReviewRequestDto request, CancellationToken cancellationToken)
        {
            var response = await workerVerificationService.ReviewDocument(id, request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns the moderation history for a verification document.
        /// </summary>
        /// <param name="id">The identifier of the verification document.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The verification document's moderation history.</returns>
        [HttpGet("{id:int}/history")]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<VerificationHistoryResponseDto>>))]
        public async Task<IActionResult> GetDocumentHistory(int id, CancellationToken cancellationToken)
        {
            var response = await workerVerificationService.GetModerationHistory(id, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }
    }
}
