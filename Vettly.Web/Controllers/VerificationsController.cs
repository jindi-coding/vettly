// <copyright file="VerificationsController.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Web.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;
    using Vettly.Enums;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Exposes worker identity, document, and company verification endpoints, including consent capture and status queries.
    /// </summary>
    [ApiController]
    [Authorize]
    [Route("api/v1/verifications")]
    public class VerificationsController(
        IVerificationConsentService consentService,
        IVerificationService verificationService,
        IWorkerIdentityVerificationService workerIdentityVerificationService,
        IVerifyNowVerificationService verifyNowVerificationService) : ControllerBase
    {
        /// <summary>
        /// Captures the authenticated subject's consent to run verification checks.
        /// </summary>
        /// <param name="request">The consent details to record.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The created consent record response.</returns>
        [HttpPost("consent")]
        [ProducesResponseType(201, Type = typeof(ResponseDto<VerificationConsentResponseDto>))]
        public async Task<IActionResult> CaptureConsent(VerificationConsentRequestDto request, CancellationToken cancellationToken)
        {
            var userIp = this.HttpContext.Connection.RemoteIpAddress?.ToString() ?? string.Empty;
            var userAgent = this.Request.Headers.UserAgent.ToString();
            var response = await consentService.CaptureConsentAsync(request, userIp, userAgent, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Starts an identity verification request for the given subject.
        /// </summary>
        /// <param name="request">The subject and identity details to verify.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The created verification request response.</returns>
        [HttpPost("identity/start")]
        [ProducesResponseType(201, Type = typeof(ResponseDto<VerificationRequestResponseDto>))]
        public async Task<IActionResult> StartIdentity(StartIdentityVerificationRequestDto request, CancellationToken cancellationToken)
        {
            var response = await verificationService.StartIdentityVerificationAsync(request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Runs identity verification for a worker via the VerifyNow provider.
        /// </summary>
        /// <param name="request">The subject identity details to verify.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The identity verification result.</returns>
        [HttpPost("identity/verifynow")]
        [HttpPost("identity")]
        [ProducesResponseType(200, Type = typeof(ResponseDto<VerifyWorkerIdentityResponse>))]
        [ProducesResponseType(400, Type = typeof(ResponseDto<object>))]
        [ProducesResponseType(401)]
        [ProducesResponseType(403, Type = typeof(ResponseDto<VerifyWorkerIdentityResponse>))]
        public async Task<IActionResult> VerifyNowIdentity(VerifySubjectIdentityRequest request, CancellationToken cancellationToken)
        {
            var response = await workerIdentityVerificationService.VerifySubjectAsync(request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Runs selfie face-match verification for a subject via the VerifyNow provider, as a separate call from identity verification.
        /// </summary>
        /// <param name="request">The subject and selfie image details to verify.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The selfie face-match verification result.</returns>
        [HttpPost("verifynow/selfie")]
        [ProducesResponseType(200, Type = typeof(ResponseDto<VerifyWorkerSelfieResponse>))]
        [ProducesResponseType(400, Type = typeof(ResponseDto<object>))]
        [ProducesResponseType(401)]
        [ProducesResponseType(403, Type = typeof(ResponseDto<VerifyWorkerSelfieResponse>))]
        public async Task<IActionResult> VerifyNowSelfie(VerifySubjectSelfieRequest request, CancellationToken cancellationToken)
        {
            var response = await workerIdentityVerificationService.VerifySubjectSelfieAsync(request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Runs OCR-based document verification via the VerifyNow provider.
        /// </summary>
        /// <param name="request">The document details to verify.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The verification request response.</returns>
        [HttpPost("verifynow/document-ocr")]
        [ProducesResponseType(200, Type = typeof(ResponseDto<VerificationRequestResponseDto>))]
        public async Task<IActionResult> VerifyDocumentOcr(VerifyDocumentOcrRequestDto request, CancellationToken cancellationToken)
        {
            var response = await verifyNowVerificationService.VerifyDocumentOcrAsync(request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Runs passport verification via the VerifyNow provider.
        /// </summary>
        /// <param name="request">The passport details to verify.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The verification request response.</returns>
        [HttpPost("verifynow/passport")]
        [ProducesResponseType(200, Type = typeof(ResponseDto<VerificationRequestResponseDto>))]
        public async Task<IActionResult> VerifyPassport(VerifyPassportRequestDto request, CancellationToken cancellationToken)
        {
            var response = await verifyNowVerificationService.VerifyPassportAsync(request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Runs company registration verification via the VerifyNow provider.
        /// </summary>
        /// <param name="request">The company details to verify.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The verification request response.</returns>
        [HttpPost("verifynow/company")]
        [ProducesResponseType(200, Type = typeof(ResponseDto<VerificationRequestResponseDto>))]
        public async Task<IActionResult> VerifyCompany(VerifyCompanyRequestDto request, CancellationToken cancellationToken)
        {
            var response = await verifyNowVerificationService.VerifyCompanyAsync(request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Runs vehicle registration verification via the VerifyNow provider.
        /// </summary>
        /// <param name="request">The vehicle details to verify.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The verification request response.</returns>
        [HttpPost("verifynow/vehicle")]
        [ProducesResponseType(200, Type = typeof(ResponseDto<VerificationRequestResponseDto>))]
        public async Task<IActionResult> VerifyVehicle(VerifyVehicleRequestDto request, CancellationToken cancellationToken)
        {
            var response = await verifyNowVerificationService.VerifyVehicleAsync(request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Runs bank account verification via the VerifyNow provider.
        /// </summary>
        /// <param name="request">The bank account details to verify.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The verification request response.</returns>
        [HttpPost("verifynow/bank-account")]
        [ProducesResponseType(200, Type = typeof(ResponseDto<VerificationRequestResponseDto>))]
        public async Task<IActionResult> VerifyBankAccount(VerifyBankAccountRequestDto request, CancellationToken cancellationToken)
        {
            var response = await verifyNowVerificationService.VerifyBankAccountAsync(request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Runs an AML/PEP screening check via the VerifyNow provider.
        /// </summary>
        /// <param name="request">The subject details to screen.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The verification request response.</returns>
        [HttpPost("verifynow/aml-screening")]
        [ProducesResponseType(200, Type = typeof(ResponseDto<VerificationRequestResponseDto>))]
        public async Task<IActionResult> RunAmlScreening(AmlScreeningRequestDto request, CancellationToken cancellationToken)
        {
            var response = await verifyNowVerificationService.RunAmlScreeningAsync(request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns the verification status for the given request, or the authenticated user's overall status if omitted.
        /// </summary>
        /// <param name="verificationRequestId">The identifier of a specific verification request, if any.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The verification status response.</returns>
        [HttpGet("status")]
        [ProducesResponseType(200, Type = typeof(ResponseDto<VerificationStatusResponseDto>))]
        public async Task<IActionResult> GetStatus([FromQuery] int? verificationRequestId, CancellationToken cancellationToken)
        {
            var response = await verificationService.GetStatusAsync(verificationRequestId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns the authenticated user's own verification status for the given subject type.
        /// </summary>
        /// <param name="subjectType">The subject type to query, or the caller's default if omitted.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The verification status response.</returns>
        [HttpGet("me")]
        [ProducesResponseType(200, Type = typeof(ResponseDto<VerificationStatusResponseDto>))]
        public async Task<IActionResult> GetMine([FromQuery] VerificationSubjectType? subjectType, CancellationToken cancellationToken)
        {
            var response = await verificationService.GetMineAsync(subjectType, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Uploads a selfie image for use in face-match verification checks.
        /// </summary>
        /// <param name="selfie">The selfie image file.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>A reference to the stored selfie, or 400 if the file is missing or empty.</returns>
        [HttpPost("selfie")]
        [ProducesResponseType(200, Type = typeof(ResponseDto<UploadSelfieResponseDto>))]
        [ProducesResponseType(400)]
        public async Task<IActionResult> UploadSelfie(IFormFile selfie, CancellationToken cancellationToken)
        {
            if (selfie is null || selfie.Length == 0)
            {
                return this.BadRequest(new ResponseDto<UploadSelfieResponseDto>
                {
                    Validation = new ValidationMessage { Code = 400, Messages = ["A selfie image is required."] },
                });
            }

            using var stream = selfie.OpenReadStream();
            var fileName = string.IsNullOrWhiteSpace(selfie.FileName) ? "selfie.jpg" : selfie.FileName;
            var response = await verificationService.UploadSelfieAsync(fileName, selfie.ContentType, selfie.Length, stream, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }
    }
}
