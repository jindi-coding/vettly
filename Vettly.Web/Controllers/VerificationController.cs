// <copyright file="VerificationController.cs" company="Vettly Powered by Jindi Holdings">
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
    /// Exposes admin document review and moderation audit endpoints.
    /// </summary>
    [ApiController]
    [Authorize(Policy = AuthPolicyConstants.AdminOnly)]
    [Route(RouteConstants.VerificationControlerBase)]
    public class VerificationController(IWorkerVerificationService workerVerificationService) : ControllerBase
    {
        /// <summary>Returns the paginated queue of submitted worker verification documents awaiting admin review.</summary>
        /// <param name="request">Pagination and status filter parameters.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The matching verification documents.</returns>
        [HttpGet(RouteConstants.VerificationDocumentsQueue)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<AdminVerificationDocumentQueueResponseDto>))]
        public async Task<IActionResult> GetSubmittedDocuments([FromQuery] AdminVerificationDocumentQueueQueryDto request, CancellationToken cancellationToken)
        {
            var response = await workerVerificationService.GetSubmittedDocuments(request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Returns the full review detail for a specific verification document.</summary>
        /// <param name="profileDocumentId">The identifier of the profile document to review.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The verification document's review details.</returns>
        [HttpGet(RouteConstants.VerificationDocumentReview)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<AdminVerificationDocumentReviewDetailDto>))]
        public async Task<IActionResult> GetDocumentReview(int profileDocumentId, CancellationToken cancellationToken)
        {
            var response = await workerVerificationService.GetDocumentReview(profileDocumentId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Records an admin approval or rejection decision for a verification document.</summary>
        /// <param name="profileDocumentId">The identifier of the profile document being reviewed.</param>
        /// <param name="model">The review decision and optional notes.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated verification document review details.</returns>
        [HttpPut(RouteConstants.VerificationDocumentReview)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<AdminVerificationDocumentReviewDetailDto>))]
        public async Task<IActionResult> ReviewDocument(int profileDocumentId, AdminDocumentReviewRequestDto model, CancellationToken cancellationToken)
        {
            var response = await workerVerificationService.ReviewDocument(profileDocumentId, model, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Returns the moderation history for a specific verification document.</summary>
        /// <param name="profileDocumentId">The identifier of the document whose history is requested.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The document's moderation history.</returns>
        [HttpGet(RouteConstants.VerificationDocumentHistory)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<VerificationHistoryResponseDto>>))]
        public async Task<IActionResult> GetModerationHistory(int profileDocumentId, CancellationToken cancellationToken)
        {
            var response = await workerVerificationService.GetModerationHistory(profileDocumentId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Records an admin review decision for an occupation-level verification check.</summary>
        /// <param name="verificationId">The identifier of the verification record to review.</param>
        /// <param name="model">The review decision and optional notes.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated verification review result.</returns>
        [HttpPut(RouteConstants.VerificationReview)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<AdminVerificationReviewResponseDto>))]
        public async Task<IActionResult> ReviewVerification(int verificationId, AdminVerificationReviewRequestDto model, CancellationToken cancellationToken)
        {
            var response = await workerVerificationService.ReviewVerification(verificationId, model, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }
    }
}
