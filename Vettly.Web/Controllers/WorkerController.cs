// <copyright file="WorkerController.cs" company="Vettly Powered by Jindi Holdings">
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
    /// Exposes worker onboarding endpoints while delegating workflow rules to services.
    /// </summary>
    [ApiController]
    [Authorize(Policy = AuthPolicyConstants.WorkerOnly)]
    [Route(RouteConstants.WorkerControlerBase)]
    public class WorkerController(
        IWorkerProfileService workerProfileService,
        IWorkerOccupationService workerOccupationService,
        IWorkerVerificationService workerVerificationService) : ControllerBase
    {
        /// <summary>Returns the authenticated worker's core profile.</summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The authenticated worker's core profile.</returns>
        [HttpGet(RouteConstants.WorkerProfile)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<WorkerProfileResponseDto>))]
        public async Task<IActionResult> GetProfile(CancellationToken cancellationToken)
        {
            var response = await workerProfileService.GetProfile(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Creates or updates the authenticated worker's core profile.</summary>
        /// <param name="model">Profile setup data.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated onboarding response.</returns>
        [HttpPut(RouteConstants.WorkerProfile)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<WorkerOnboardingResponseDto>))]
        public async Task<IActionResult> SaveProfile(WorkerProfileSetupRequestDto model, CancellationToken cancellationToken)
        {
            var response = await workerProfileService.SaveProfile(model, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Returns the authenticated worker's selected occupation identifiers.</summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The authenticated worker's selected occupation identifiers.</returns>
        [HttpGet(RouteConstants.WorkerOccupations)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<WorkerOccupationSelectionResponseDto>))]
        public async Task<IActionResult> GetOccupations(CancellationToken cancellationToken)
        {
            var response = await workerOccupationService.GetOccupations(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Replaces the authenticated worker's occupation selection.</summary>
        /// <param name="model">The new set of occupation identifiers.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated onboarding response.</returns>
        [HttpPut(RouteConstants.WorkerOccupations)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<WorkerOnboardingResponseDto>))]
        public async Task<IActionResult> SelectOccupations(WorkerOccupationSelectionRequestDto model, CancellationToken cancellationToken)
        {
            var response = await workerOccupationService.SelectOccupations(model, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Returns the authenticated worker's saved address.</summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The authenticated worker's saved address.</returns>
        [HttpGet(RouteConstants.WorkerAddress)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<WorkerAddressResponseDto>))]
        public async Task<IActionResult> GetAddress(CancellationToken cancellationToken)
        {
            var response = await workerProfileService.GetAddress(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Adds or updates the authenticated worker's address.</summary>
        /// <param name="model">Address data including coordinates and type.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated onboarding response.</returns>
        [HttpPut(RouteConstants.WorkerAddress)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<WorkerOnboardingResponseDto>))]
        public async Task<IActionResult> AddOrUpdateAddress(WorkerAddressSetupRequestDto model, CancellationToken cancellationToken)
        {
            var response = await workerProfileService.AddOrUpdateAddress(model, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Returns the authenticated worker's saved identity verification numbers.</summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The authenticated worker's saved identity verification numbers.</returns>
        [HttpGet(RouteConstants.WorkerRequiredInformation)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<WorkerRequiredInformationResponseDto>))]
        public async Task<IActionResult> GetRequiredInformation(CancellationToken cancellationToken)
        {
            var response = await workerProfileService.GetRequiredInformation(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Saves the authenticated worker's identity verification numbers.</summary>
        /// <param name="model">Identity or passport number data.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated onboarding response.</returns>
        [HttpPut(RouteConstants.WorkerRequiredInformation)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<WorkerOnboardingResponseDto>))]
        public async Task<IActionResult> SaveRequiredInformation(WorkerRequiredInformationRequestDto model, CancellationToken cancellationToken)
        {
            var response = await workerProfileService.SaveRequiredInformation(model, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Submits the authenticated worker's completed onboarding profile for admin review.</summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated onboarding response.</returns>
        [HttpPost(RouteConstants.WorkerOnboardingSubmit)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<WorkerOnboardingResponseDto>))]
        public async Task<IActionResult> SubmitForOnboarding(CancellationToken cancellationToken)
        {
            var response = await workerProfileService.SubmitForOnboarding(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Returns the authenticated worker's step-by-step onboarding progress.</summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The authenticated worker's onboarding progress.</returns>
        [HttpGet(RouteConstants.WorkerOnboardingProgress)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<WorkerOnboardingProgressDto>))]
        public async Task<IActionResult> GetOnboardingProgress(CancellationToken cancellationToken)
        {
            var response = await workerProfileService.GetOnboardingProgress(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Returns the authenticated worker's current demand score.</summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The authenticated worker's current demand score.</returns>
        [HttpGet(RouteConstants.WorkerDemandScore)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<WorkerDemandScoreResponseDto>))]
        public async Task<IActionResult> GetDemandScore(CancellationToken cancellationToken)
        {
            var response = await workerProfileService.GetDemandScore(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Requests a short-lived SAS URL for the authenticated worker to upload a document directly to Azure Blob Storage.</summary>
        /// <param name="model">Document metadata, including the declared file name, content type, and size.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The upload URL and the id of the pending document record.</returns>
        [HttpPost(RouteConstants.WorkerDocumentUploadUrl)]
        [ProducesResponseType(201, Type = typeof(ResponseDto<DocumentUploadUrlResponseDto>))]
        public async Task<IActionResult> RequestDocumentUploadUrl(WorkerDocumentUploadRequestDto model, CancellationToken cancellationToken)
        {
            var response = await workerVerificationService.RequestDocumentUploadUrl(model, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Confirms a direct-to-blob upload completed and finalizes the document for admin review.</summary>
        /// <param name="documentId">The id of the pending document record.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The finalized document record.</returns>
        [HttpPost(RouteConstants.WorkerDocumentComplete)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<WorkerDocumentResponseDto>))]
        public async Task<IActionResult> CompleteDocumentUpload(int documentId, CancellationToken cancellationToken)
        {
            var response = await workerVerificationService.CompleteDocumentUpload(documentId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Returns a short-lived, read-only SAS URL for a document owned by the authenticated worker.</summary>
        /// <param name="documentId">The id of the document to download.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The download URL.</returns>
        [HttpGet(RouteConstants.WorkerDocumentDownloadUrl)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<DocumentDownloadUrlResponseDto>))]
        public async Task<IActionResult> GetDocumentDownloadUrl(int documentId, CancellationToken cancellationToken)
        {
            var response = await workerVerificationService.GetDocumentDownloadUrl(documentId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Returns all verification documents uploaded by the authenticated worker.</summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The authenticated worker's verification documents.</returns>
        [HttpGet(RouteConstants.WorkerDocuments)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<WorkerDocumentResponseDto>>))]
        public async Task<IActionResult> GetMyDocuments(CancellationToken cancellationToken)
        {
            var response = await workerVerificationService.GetMyDocuments(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Deletes a verification document owned by the authenticated worker.</summary>
        [HttpDelete(RouteConstants.WorkerDocumentById)]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteDocument(int documentId, CancellationToken cancellationToken)
        {
            var response = await workerVerificationService.DeleteDocumentAsync(documentId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }
    }
}
