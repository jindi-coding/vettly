// <copyright file="WorkerCertificationsController.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Web.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Swashbuckle.AspNetCore.Annotations;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Manages occupation-specific certification documents for the authenticated worker.
    /// </summary>
    [ApiController]
    [Authorize(Policy = AuthPolicyConstants.WorkerOnly)]
    [Route(RouteConstants.WorkerCertificationsControllerBase)]
    public class WorkerCertificationsController(ITechnicalCapabilityService technicalCapabilityService)
        : ControllerBase
    {
        /// <summary>
        /// Returns all certification documents for the authenticated worker.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>A list of the worker's certification documents.</returns>
        /// <response code="200">Certifications returned successfully.</response>
        /// <response code="404">Worker profile not found.</response>
        [HttpGet]
        [SwaggerOperation(Summary = "List all certifications for the authenticated worker")]
        [ProducesResponseType(typeof(List<WorkerCertificationResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCertificationsAsync(CancellationToken cancellationToken)
        {
            var result = await technicalCapabilityService.GetWorkerCertificationsAsync(cancellationToken);

            return result.Validation.Code switch
            {
                200 => this.Ok(result.Data),
                404 => this.NotFound(),
                _ => this.StatusCode(result.Validation.Code),
            };
        }

        /// <summary>
        /// Requests a short-lived SAS URL the client uses to upload a certification document directly to
        /// Azure Blob Storage, and creates the pending certification record.
        /// </summary>
        /// <param name="dto">Certification metadata — type key, occupation, optional dates, and declared file properties.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The upload URL and the created certification's identifier.</returns>
        /// <response code="201">Upload URL issued and certification record created.</response>
        /// <response code="400">File or metadata validation failed.</response>
        /// <response code="404">Worker profile not found.</response>
        [HttpPost(RouteConstants.WorkerCertificationUploadUrl)]
        [SwaggerOperation(Summary = "Request a SAS upload URL for a certification document")]
        [ProducesResponseType(typeof(DocumentUploadUrlResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RequestUploadUrlAsync(
            [FromBody] UploadCertificationRequestDto dto,
            CancellationToken cancellationToken)
        {
            var result = await technicalCapabilityService.RequestCertificationUploadUrlAsync(dto, cancellationToken);

            return result.Validation.Code switch
            {
                201 => this.StatusCode(StatusCodes.Status201Created, result.Data),
                400 => this.BadRequest(result.Validation.Messages),
                404 => this.NotFound(),
                _ => this.StatusCode(result.Validation.Code),
            };
        }

        /// <summary>
        /// Confirms that a previously issued SAS upload for a certification document completed successfully.
        /// </summary>
        /// <param name="certificationId">The identifier of the certification whose upload to confirm.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated certification record.</returns>
        /// <response code="200">Upload confirmed.</response>
        /// <response code="400">The uploaded blob was missing or invalid.</response>
        /// <response code="404">Certification not found or does not belong to this worker.</response>
        [HttpPost(RouteConstants.WorkerCertificationComplete)]
        [SwaggerOperation(Summary = "Confirm a certification document upload completed")]
        [ProducesResponseType(typeof(WorkerCertificationResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CompleteUploadAsync(
            [FromRoute] int certificationId,
            CancellationToken cancellationToken)
        {
            var result = await technicalCapabilityService.CompleteCertificationUploadAsync(certificationId, cancellationToken);

            return result.Validation.Code switch
            {
                200 => this.Ok(result.Data),
                400 => this.BadRequest(result.Validation.Messages),
                404 => this.NotFound(),
                _ => this.StatusCode(result.Validation.Code),
            };
        }

        /// <summary>
        /// Returns a short-lived download URL for viewing an uploaded certification document.
        /// </summary>
        /// <param name="certificationId">The identifier of the certification to download.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The download URL response.</returns>
        /// <response code="200">Download URL issued.</response>
        /// <response code="404">Certification not found, not owned by this worker, or not yet uploaded.</response>
        [HttpGet(RouteConstants.WorkerCertificationDownloadUrl)]
        [SwaggerOperation(Summary = "Get a short-lived download URL for a certification document")]
        [ProducesResponseType(typeof(DocumentDownloadUrlResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetDownloadUrlAsync(
            [FromRoute] int certificationId,
            CancellationToken cancellationToken)
        {
            var result = await technicalCapabilityService.GetCertificationDownloadUrlAsync(certificationId, cancellationToken);

            return result.Validation.Code switch
            {
                200 => this.Ok(result.Data),
                404 => this.NotFound(),
                _ => this.StatusCode(result.Validation.Code),
            };
        }

        /// <summary>
        /// Soft-deletes a certification document owned by the authenticated worker.
        /// </summary>
        /// <param name="certificationId">The identifier of the certification to remove.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>No content on success.</returns>
        /// <response code="204">Certification removed successfully.</response>
        /// <response code="404">Certification not found or does not belong to this worker.</response>
        [HttpDelete(RouteConstants.WorkerCertificationById)]
        [SwaggerOperation(Summary = "Delete a worker certification document")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteCertificationAsync(
            [FromRoute] int certificationId,
            CancellationToken cancellationToken)
        {
            var result = await technicalCapabilityService.DeleteCertificationAsync(certificationId, cancellationToken);

            return result.Validation.Code switch
            {
                200 => this.NoContent(),
                404 => this.NotFound(),
                _ => this.StatusCode(result.Validation.Code),
            };
        }
    }
}
