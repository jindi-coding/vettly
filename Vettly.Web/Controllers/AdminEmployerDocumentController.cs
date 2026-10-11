// <copyright file="AdminEmployerDocumentController.cs" company="Vettly Powered by Jindi Holdings">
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
    /// Exposes admin endpoints for reviewing employer-submitted documents.
    /// </summary>
    [ApiController]
    [Authorize(Policy = AuthPolicyConstants.AdminOnly)]
    [Route("api/v1/admin/employer-documents")]
    public class AdminEmployerDocumentController(IAdminEmployerDocumentService adminEmployerDocumentService) : ControllerBase
    {
        /// <summary>
        /// Returns the queue of employer documents matching the given filter.
        /// </summary>
        /// <param name="query">The filter criteria for the document queue.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The matching employer documents.</returns>
        [HttpGet]
        [ProducesResponseType(200, Type = typeof(ResponseDto<AdminEmployerDocumentQueueResponseDto>))]
        public async Task<IActionResult> GetDocuments([FromQuery] AdminEmployerDocumentQueryDto query, CancellationToken cancellationToken)
        {
            var response = await adminEmployerDocumentService.GetDocumentsAsync(query, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns the details of a single employer document.
        /// </summary>
        /// <param name="id">The identifier of the employer document.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The employer document details, or 404 if not found.</returns>
        [HttpGet("{id:int}")]
        [ProducesResponseType(200, Type = typeof(ResponseDto<AdminEmployerDocumentDetailDto>))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetDocument(int id, CancellationToken cancellationToken)
        {
            var response = await adminEmployerDocumentService.GetDocumentAsync(id, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Records an admin's review decision for an employer document.
        /// </summary>
        /// <param name="id">The identifier of the employer document.</param>
        /// <param name="request">The review decision and notes.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The updated employer document details, or 404 if not found.</returns>
        [HttpPut("{id:int}/review")]
        [ProducesResponseType(200, Type = typeof(ResponseDto<AdminEmployerDocumentDetailDto>))]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> ReviewDocument(int id, [FromBody] ReviewEmployerDocumentRequestDto request, CancellationToken cancellationToken)
        {
            var response = await adminEmployerDocumentService.ReviewDocumentAsync(id, request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }
    }
}
