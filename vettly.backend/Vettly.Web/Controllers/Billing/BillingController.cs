// <copyright file="BillingController.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Web.Controllers.Billing
{
    using Microsoft.AspNetCore.Mvc;
    using Swashbuckle.AspNetCore.Annotations;
    using Vettly.Dto;
    using Vettly.Dto.Response.Billing;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Provides public endpoints for querying available billing plans across all plan categories.
    /// </summary>
    /// <remarks>Base route is defined by RouteConstants.BillingControllerBase. Endpoints return ResponseDto
    /// responses and use validation-derived status codes.</remarks>
    /// <param name="billingService">Service handling billing plan retrieval operations.</param>
    [ApiController]
    [Route(RouteConstants.BillingControllerBase)]
    public class BillingController(IBillingService billingService) : ControllerBase
    {
        /// <summary>
        /// Retrieves all available billing plans organized by category.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>A grouped list of employer, worker, unlock, and premium-support plans.</returns>
        /// <response code="200">Plans retrieved successfully.</response>
        [HttpGet(RouteConstants.BillingPlans)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<BillingPlanListResponseDto>))]
        [SwaggerOperation(SwaggerOperationConstants.BILLINGGETALLPLANSOPERATION, OperationId = nameof(GetAllBillingPlans))]
        public async Task<IActionResult> GetAllBillingPlans(CancellationToken cancellationToken)
        {
            var result = await billingService.GetAllBillingPlansAsync(cancellationToken);
            return this.StatusCode(result.Validation.Code, result);
        }

        /// <summary>
        /// Retrieves billing plans available for employers.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The list of active employer billing plans.</returns>
        /// <response code="200">Plans retrieved successfully.</response>
        [HttpGet(RouteConstants.BillingPlansEmployer)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<BillingPlanResponseDto>>))]
        [SwaggerOperation(SwaggerOperationConstants.BILLINGGETEMPLOYERPLANSOPERATION, OperationId = nameof(GetEmployerPlans))]
        public async Task<IActionResult> GetEmployerPlans(CancellationToken cancellationToken)
        {
            var result = await billingService.GetEmployerPlansAsync(cancellationToken);
            return this.StatusCode(result.Validation.Code, result);
        }

        /// <summary>
        /// Retrieves billing plans available for workers.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The list of active worker billing plans.</returns>
        /// <response code="200">Plans retrieved successfully.</response>
        [HttpGet(RouteConstants.BillingPlansWorker)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<BillingPlanResponseDto>>))]
        [SwaggerOperation(SwaggerOperationConstants.BILLINGGETWORKERPLANSOPERATION, OperationId = nameof(GetWorkerPlans))]
        public async Task<IActionResult> GetWorkerPlans(CancellationToken cancellationToken)
        {
            var result = await billingService.GetWorkerPlansAsync(cancellationToken);
            return this.StatusCode(result.Validation.Code, result);
        }

        /// <summary>
        /// Retrieves unlock credit packages.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The list of available unlock credit packages.</returns>
        /// <response code="200">Packages retrieved successfully.</response>
        [HttpGet(RouteConstants.BillingPlansUnlockPackages)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<BillingPlanResponseDto>>))]
        [SwaggerOperation(SwaggerOperationConstants.BILLINGGETUNLOCKPACKAGESOPERATION, OperationId = nameof(GetUnlockPackages))]
        public async Task<IActionResult> GetUnlockPackages(CancellationToken cancellationToken)
        {
            var result = await billingService.GetUnlockPackagesAsync(cancellationToken);
            return this.StatusCode(result.Validation.Code, result);
        }

        /// <summary>
        /// Retrieves premium support plans.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The list of active premium support plans.</returns>
        /// <response code="200">Plans retrieved successfully.</response>
        [HttpGet(RouteConstants.BillingPlansPremiumSupport)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<BillingPlanResponseDto>>))]
        [SwaggerOperation(SwaggerOperationConstants.BILLINGGETPREMIUMSUPPORTPLANSOPERATION, OperationId = nameof(GetPremiumSupportPlans))]
        public async Task<IActionResult> GetPremiumSupportPlans(CancellationToken cancellationToken)
        {
            var result = await billingService.GetPremiumSupportPlansAsync(cancellationToken);
            return this.StatusCode(result.Validation.Code, result);
        }
    }
}
