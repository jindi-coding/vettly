// <copyright file="EmployerDocumentController.cs" company="Vettly Powered by Jindi Holdings">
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
    /// Manages employer business verification document uploads, retrieval, and deletion.
    /// </summary>
    [ApiController]
    [Authorize(Policy = AuthPolicyConstants.EmployerOnly)]
    [Route(RouteConstants.EmployerDocumentControllerBase)]
    public class EmployerDocumentController(IEmployerDocumentService employerDocumentService) : ControllerBase
    {
        /// <summary>
        /// Requests a short-lived SAS URL so the authenticated employer can upload a business verification
        /// document directly to Azure Blob Storage.
        /// </summary>
        /// <param name="model">Metadata describing the document type, optional expiry, and declared file properties.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The created document's upload URL.</returns>
        /// <response code="201">Upload URL issued successfully.</response>
        /// <response code="400">Metadata is invalid.</response>
        [HttpPost(RouteConstants.EmployerDocumentUploadUrl)]
        [ProducesResponseType(201, Type = typeof(ResponseDto<DocumentUploadUrlResponseDto>))]
        [ProducesResponseType(400)]
        public async Task<ActionResult<ResponseDto<DocumentUploadUrlResponseDto>>> RequestUploadUrl(
            [FromBody] UploadEmployerDocumentDto model,
            CancellationToken cancellationToken)
        {
            var response = await employerDocumentService.RequestUploadUrlAsync(model, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Confirms that a previously issued SAS upload completed, verifying the blob's existence and
        /// properties before marking the document as uploaded.
        /// </summary>
        /// <param name="documentId">The identifier of the document whose upload to confirm.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The updated document record.</returns>
        /// <response code="200">Upload confirmed successfully.</response>
        /// <response code="400">The uploaded blob is missing or invalid.</response>
        /// <response code="404">Document not found, or not owned by the caller.</response>
        [HttpPost(RouteConstants.EmployerDocumentComplete)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<EmployerDocumentResponseDto>))]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ResponseDto<EmployerDocumentResponseDto>>> CompleteUpload(
            int documentId,
            CancellationToken cancellationToken)
        {
            var response = await employerDocumentService.CompleteUploadAsync(documentId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Issues a short-lived, read-only SAS URL for viewing/downloading an uploaded employer document.
        /// </summary>
        /// <param name="documentId">The identifier of the document to download.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The download URL.</returns>
        /// <response code="200">Download URL issued successfully.</response>
        /// <response code="404">Document not found, not owned by the caller, or not yet uploaded.</response>
        [HttpGet(RouteConstants.EmployerDocumentDownloadUrl)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<DocumentDownloadUrlResponseDto>))]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ResponseDto<DocumentDownloadUrlResponseDto>>> GetDownloadUrl(
            int documentId,
            CancellationToken cancellationToken)
        {
            var response = await employerDocumentService.GetDownloadUrlAsync(documentId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns all documents uploaded by the authenticated employer.
        /// </summary>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>A list of employer documents.</returns>
        /// <response code="200">Documents returned successfully.</response>
        [HttpGet]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<EmployerDocumentResponseDto>>))]
        public async Task<ActionResult<ResponseDto<List<EmployerDocumentResponseDto>>>> GetDocuments(CancellationToken cancellationToken)
        {
            var response = await employerDocumentService.GetDocumentsAsync(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Streams the stored content of an employer document for download.
        /// </summary>
        /// <param name="documentId">The identifier of the document to download.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The document file content.</returns>
        /// <response code="200">Document content returned successfully.</response>
        /// <response code="404">Document not found, or not owned by the caller.</response>
        [HttpGet(RouteConstants.EmployerDocumentContent)]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DownloadDocument(int documentId, CancellationToken cancellationToken)
        {
            var result = await employerDocumentService.GetDocumentContentAsync(documentId, cancellationToken);
            if (result == null)
            {
                return this.NotFound();
            }

            return this.File(result.Content, result.ContentType, result.FileName);
        }

        /// <summary>
        /// Soft-deletes an employer document.
        /// </summary>
        /// <param name="documentId">The identifier of the document to delete.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>No content on success.</returns>
        /// <response code="204">Document deleted successfully.</response>
        /// <response code="404">Document not found.</response>
        [HttpDelete(RouteConstants.EmployerDocumentById)]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ResponseDto<object>>> DeleteDocument(int documentId, CancellationToken cancellationToken)
        {
            var response = await employerDocumentService.DeleteDocumentAsync(documentId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }
    }
}
