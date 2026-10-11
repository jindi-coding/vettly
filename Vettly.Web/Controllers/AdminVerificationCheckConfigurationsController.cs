// <copyright file="AdminVerificationCheckConfigurationsController.cs" company="Vettly Powered by Jindi Holdings">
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
    /// Exposes admin endpoints for managing verification check configurations.
    /// </summary>
    [ApiController]
    [Authorize(Policy = AuthPolicyConstants.AdminOnly)]
    [Route("api/v1/admin/verification-check-configurations")]
    public class AdminVerificationCheckConfigurationsController(
        IVerificationCheckConfigurationService service) : ControllerBase
    {
        /// <summary>
        /// Returns the verification check configurations, optionally filtered by subject type.
        /// </summary>
        /// <param name="subjectType">The subject type to filter by, if any.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The matching verification check configurations.</returns>
        [HttpGet]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<VerificationCheckConfigurationResponseDto>>))]
        public async Task<IActionResult> Get([FromQuery] VerificationSubjectType? subjectType, CancellationToken cancellationToken)
        {
            var response = await service.GetAsync(subjectType, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Creates a new verification check configuration.
        /// </summary>
        /// <param name="request">The configuration details to create.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The created verification check configuration.</returns>
        [HttpPost]
        [ProducesResponseType(201, Type = typeof(ResponseDto<VerificationCheckConfigurationResponseDto>))]
        public async Task<IActionResult> Create(VerificationCheckConfigurationRequestDto request, CancellationToken cancellationToken)
        {
            var response = await service.CreateAsync(request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Updates an existing verification check configuration.
        /// </summary>
        /// <param name="id">The identifier of the configuration to update.</param>
        /// <param name="request">The updated configuration details.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The updated verification check configuration.</returns>
        [HttpPut("{id:int}")]
        [ProducesResponseType(200, Type = typeof(ResponseDto<VerificationCheckConfigurationResponseDto>))]
        public async Task<IActionResult> Update(int id, VerificationCheckConfigurationRequestDto request, CancellationToken cancellationToken)
        {
            var response = await service.UpdateAsync(id, request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Deletes a verification check configuration.
        /// </summary>
        /// <param name="id">The identifier of the configuration to delete.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The deleted verification check configuration.</returns>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(200, Type = typeof(ResponseDto<VerificationCheckConfigurationResponseDto>))]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var response = await service.DeleteAsync(id, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }
    }
}
