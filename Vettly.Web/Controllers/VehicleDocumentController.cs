// <copyright file="VehicleDocumentController.cs" company="Vettly Powered by Jindi Holdings">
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
    /// Manages document uploads and readiness scoring for employer-owned vehicles.
    /// </summary>
    [ApiController]
    [Authorize(Policy = AuthPolicyConstants.EmployerOnly)]
    [Route(RouteConstants.VehicleDocumentControllerBase)]
    public class VehicleDocumentController(IVehicleDocumentService vehicleDocumentService) : ControllerBase
    {
        /// <summary>
        /// Requests a short-lived SAS URL so the client can upload a vehicle document directly to Azure Blob Storage.
        /// </summary>
        /// <param name="vehicleId">The identifier of the vehicle to attach the document to.</param>
        /// <param name="model">Metadata describing the document type, optional expiry, and declared file properties.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The upload URL response.</returns>
        /// <response code="201">Upload URL issued successfully.</response>
        /// <response code="400">Metadata is invalid.</response>
        /// <response code="401">Caller does not own the vehicle.</response>
        [HttpPost(RouteConstants.VehicleDocumentUploadUrl)]
        [ProducesResponseType(201, Type = typeof(ResponseDto<DocumentUploadUrlResponseDto>))]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        public async Task<ActionResult<ResponseDto<DocumentUploadUrlResponseDto>>> RequestUploadUrl(
            int vehicleId,
            [FromBody] UploadVehicleDocumentDto model,
            CancellationToken cancellationToken)
        {
            var response = await vehicleDocumentService.RequestUploadUrlAsync(vehicleId, model, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Confirms that a previously requested upload finished landing in blob storage.
        /// </summary>
        /// <param name="vehicleId">The identifier of the vehicle that owns the document.</param>
        /// <param name="documentId">The identifier of the document whose upload to confirm.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The completed document record.</returns>
        /// <response code="200">Upload confirmed and the document record updated.</response>
        /// <response code="400">The uploaded file is missing or invalid.</response>
        /// <response code="404">Document or vehicle not found, or not owned by the caller.</response>
        [HttpPost(RouteConstants.VehicleDocumentComplete)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<VehicleDocumentResponseDto>))]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ResponseDto<VehicleDocumentResponseDto>>> CompleteUpload(
            int vehicleId,
            int documentId,
            CancellationToken cancellationToken)
        {
            var response = await vehicleDocumentService.CompleteUploadAsync(vehicleId, documentId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Issues a short-lived, read-only SAS URL for downloading an uploaded vehicle document.
        /// </summary>
        /// <param name="vehicleId">The identifier of the vehicle that owns the document.</param>
        /// <param name="documentId">The identifier of the document to download.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The download URL response.</returns>
        /// <response code="200">Download URL issued successfully.</response>
        /// <response code="404">Document or vehicle not found, not owned by the caller, or not yet uploaded.</response>
        [HttpGet(RouteConstants.VehicleDocumentDownloadUrl)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<DocumentDownloadUrlResponseDto>))]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ResponseDto<DocumentDownloadUrlResponseDto>>> GetDownloadUrl(
            int vehicleId,
            int documentId,
            CancellationToken cancellationToken)
        {
            var response = await vehicleDocumentService.GetDownloadUrlAsync(vehicleId, documentId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns all documents uploaded for the specified vehicle.
        /// </summary>
        /// <param name="vehicleId">The identifier of the vehicle whose documents to list.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>A list of vehicle documents.</returns>
        /// <response code="200">Documents returned successfully.</response>
        [HttpGet]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<VehicleDocumentResponseDto>>))]
        public async Task<ActionResult<ResponseDto<List<VehicleDocumentResponseDto>>>> GetDocuments(int vehicleId, CancellationToken cancellationToken)
        {
            var response = await vehicleDocumentService.GetDocumentsAsync(vehicleId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Streams the stored content of a vehicle document for download.
        /// </summary>
        /// <param name="vehicleId">The identifier of the vehicle that owns the document.</param>
        /// <param name="documentId">The identifier of the document to download.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The document file content.</returns>
        /// <response code="200">Document content returned successfully.</response>
        /// <response code="404">Document or vehicle not found, or not owned by the caller.</response>
        [HttpGet(RouteConstants.VehicleDocumentContent)]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DownloadDocument(int vehicleId, int documentId, CancellationToken cancellationToken)
        {
            var result = await vehicleDocumentService.GetDocumentContentAsync(vehicleId, documentId, cancellationToken);
            if (result == null)
            {
                return this.NotFound();
            }

            return this.File(result.Content, result.ContentType, result.FileName);
        }

        /// <summary>
        /// Soft-deletes a vehicle document.
        /// </summary>
        /// <param name="vehicleId">The identifier of the vehicle that owns the document.</param>
        /// <param name="documentId">The identifier of the document to delete.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>No content on success.</returns>
        /// <response code="204">Document deleted successfully.</response>
        /// <response code="404">Document or vehicle not found.</response>
        [HttpDelete(RouteConstants.VehicleDocumentById)]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ResponseDto<object>>> DeleteDocument(int vehicleId, int documentId, CancellationToken cancellationToken)
        {
            var response = await vehicleDocumentService.DeleteDocumentAsync(vehicleId, documentId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }
    }
}
