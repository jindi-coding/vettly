// <copyright file="EmployerController.cs" company="Vettly Powered by Jindi Holdings">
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
    /// Exposes employer onboarding, company profile, and access-readiness endpoints.
    /// </summary>
    [ApiController]
    [Authorize(Policy = AuthPolicyConstants.EmployerAccountOnly)]
    [Route(RouteConstants.EmployerControlerBase)]
    public class EmployerController(
        IEmployerProfileService employerProfileService,
        IEmployerService employerService,
        IWorkerSearchService workerSearchService,
        IHiringService hiringService,
        ITechnicalCapabilityService technicalCapabilityService,
        IVerificationDisclosureService verificationDisclosureService) : ControllerBase
    {
        /// <summary>
        /// Returns the authenticated employer's onboarding profile.
        /// </summary>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The onboarding profile response.</returns>
        [HttpGet(RouteConstants.EmployerProfile)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<EmployerOnboardingProfileResponseDto>))]
        public async Task<IActionResult> GetOnboardingProfile(CancellationToken cancellationToken)
        {
            var response = await employerProfileService.GetOnboardingProfile(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Saves the authenticated employer's onboarding profile.
        /// </summary>
        /// <param name="model">The onboarding profile fields to save.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The saved onboarding profile response.</returns>
        [HttpPut(RouteConstants.EmployerProfile)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<EmployerOnboardingProfileResponseDto>))]
        public async Task<IActionResult> SaveOnboardingProfile(EmployerProfileRequestDto model, CancellationToken cancellationToken)
        {
            var response = await employerProfileService.SaveOnboardingProfile(model, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns the authenticated employer's company profile.
        /// </summary>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The company profile response.</returns>
        [HttpGet(RouteConstants.EmployerCompanyProfile)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<EmployerProfileResponseDto>))]
        public async Task<IActionResult> GetCompanyProfile(CancellationToken cancellationToken)
        {
            var response = await employerProfileService.GetProfile(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Saves the authenticated employer's company profile.
        /// </summary>
        /// <param name="model">The company profile fields to save.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The saved company profile response.</returns>
        [HttpPut(RouteConstants.EmployerCompanyProfile)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<EmployerProfileResponseDto>))]
        public async Task<IActionResult> SaveCompanyProfile(EmployerCompanyProfileRequestDto model, CancellationToken cancellationToken)
        {
            var response = await employerProfileService.SaveCompanyProfile(model, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns the authenticated employer's current access level and available actions.
        /// </summary>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The employer access response.</returns>
        [HttpGet(RouteConstants.EmployerAccess)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<EmployerAccessResponseDto>))]
        public async Task<IActionResult> GetAccess(CancellationToken cancellationToken)
        {
            var response = await employerService.GetAccess(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns the worker profiles visible to the authenticated employer.
        /// </summary>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>A list of visible worker profile summaries.</returns>
        [HttpGet(RouteConstants.EmployerVisibleWorkers)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<EmployerWorkerProfileSummaryDto>>))]
        public async Task<IActionResult> GetVisibleWorkers(CancellationToken cancellationToken)
        {
            var response = await employerService.GetVisibleWorkers(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Searches the worker marketplace using the given filters.
        /// </summary>
        /// <param name="request">The search filters, sorting, and pagination parameters.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The matching worker search results.</returns>
        [HttpGet(RouteConstants.EmployerWorkerSearch)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<WorkerSearchResultDto>))]
        public async Task<IActionResult> SearchWorkers([FromQuery] WorkerSearchRequestDto request, CancellationToken cancellationToken)
        {
            var response = await workerSearchService.SearchAsync(request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns a preview of the specified worker's profile for the authenticated employer.
        /// </summary>
        /// <param name="workerProfileId">The identifier of the worker profile to preview.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The worker profile preview response.</returns>
        [HttpGet(RouteConstants.EmployerWorkerProfile)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<EmployerWorkerProfilePreviewDto>))]
        public async Task<IActionResult> GetWorkerProfilePreview(int workerProfileId, CancellationToken cancellationToken)
        {
            var response = await workerSearchService.GetPreview(workerProfileId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Unlocks the specified worker's profile for the authenticated employer, consuming an unlock credit.
        /// </summary>
        /// <param name="workerProfileId">The identifier of the worker profile to unlock.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The unlock result response.</returns>
        [HttpPost(RouteConstants.EmployerWorkerUnlock)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<UnlockWorkerProfileResponseDto>))]
        public async Task<IActionResult> UnlockWorkerProfile(int workerProfileId, CancellationToken cancellationToken)
        {
            var response = await workerSearchService.UnlockWorkerProfile(workerProfileId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Sends a hire request from the authenticated employer to the specified worker.
        /// </summary>
        /// <param name="workerProfileId">The identifier of the worker profile to hire.</param>
        /// <param name="request">The hire request details.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The created hire request response.</returns>
        [HttpPost(RouteConstants.EmployerWorkerHireRequests)]
        [ProducesResponseType(201, Type = typeof(ResponseDto<HireRequestResponseDto>))]
        public async Task<IActionResult> SendWorkerHireRequest(int workerProfileId, SendHireRequestRequestDto request, CancellationToken cancellationToken)
        {
            var response = await hiringService.SendHireRequest(workerProfileId, request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns the technical capability profile for the specified worker.
        /// </summary>
        /// <param name="workerProfileId">The identifier of the worker profile.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The capability profile, or 404 if not found.</returns>
        [HttpGet(RouteConstants.EmployerWorkerCapability)]
        [ProducesResponseType(200, Type = typeof(TechCapabilityProfileResponseDto))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetWorkerCapabilityProfile(int workerProfileId, CancellationToken cancellationToken)
        {
            var response = await technicalCapabilityService.GetCapabilityProfileByWorkerProfileIdAsync(workerProfileId, cancellationToken);
            return response.Validation.Code switch
            {
                200 => this.Ok(response.Data),
                404 => this.NotFound(),
                _ => this.StatusCode(response.Validation.Code),
            };
        }

        /// <summary>
        /// Returns the file content of the specified worker certification.
        /// </summary>
        /// <param name="workerProfileId">The identifier of the worker profile.</param>
        /// <param name="certificationId">The identifier of the certification.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The certification file, or 404 if not found.</returns>
        [HttpGet(RouteConstants.EmployerWorkerCertificationFile)]
        [ProducesResponseType(200, Type = typeof(CertificationFileResponseDto))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetWorkerCertificationFile(int workerProfileId, int certificationId, CancellationToken cancellationToken)
        {
            var response = await technicalCapabilityService.GetCertificationFileAsync(workerProfileId, certificationId, cancellationToken);
            return response.Validation.Code switch
            {
                200 => this.Ok(response.Data),
                404 => this.NotFound(),
                _ => this.StatusCode(response.Validation.Code),
            };
        }

        /// <summary>
        /// Returns a disclosure-audited summary of the specified worker's verification documents.
        /// </summary>
        /// <param name="workerProfileId">The identifier of the worker profile.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The document summaries, or an error if disclosure is not permitted.</returns>
        [HttpGet(RouteConstants.EmployerWorkerDocuments)]
        [ProducesResponseType(200, Type = typeof(List<EmployerWorkerDocumentSummaryDto>))]
        public async Task<IActionResult> GetWorkerDocuments(int workerProfileId, CancellationToken cancellationToken)
        {
            var response = await verificationDisclosureService.GetEmployerWorkerDocumentSummariesAsync(
                workerProfileId,
                this.HttpContext.Connection.RemoteIpAddress?.ToString() ?? string.Empty,
                this.Request.Headers.UserAgent.ToString(),
                cancellationToken);
            return response.Validation.Code switch
            {
                200 => this.Ok(response.Data),
                401 => this.Unauthorized(),
                403 => this.Forbid(),
                404 => this.NotFound(),
                _ => this.StatusCode(response.Validation.Code),
            };
        }

        /// <summary>
        /// Returns a disclosure-audited summary of the specified worker's verification evidence.
        /// </summary>
        /// <param name="workerProfileId">The identifier of the worker profile.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The verification evidence, or an error if disclosure is not permitted.</returns>
        [HttpGet(RouteConstants.EmployerWorkerVerificationEvidence)]
        [ProducesResponseType(200, Type = typeof(WorkerVerificationEvidenceDto))]
        public async Task<IActionResult> GetWorkerVerificationEvidence(int workerProfileId, CancellationToken cancellationToken)
        {
            var response = await verificationDisclosureService.GetEmployerWorkerVerificationEvidenceAsync(
                workerProfileId,
                this.HttpContext.Connection.RemoteIpAddress?.ToString() ?? string.Empty,
                this.Request.Headers.UserAgent.ToString(),
                cancellationToken);
            return response.Validation.Code switch
            {
                200 => this.Ok(response.Data),
                401 => this.Unauthorized(),
                403 => this.Forbid(),
                404 => this.NotFound(),
                _ => this.StatusCode(response.Validation.Code),
            };
        }
    }
}
