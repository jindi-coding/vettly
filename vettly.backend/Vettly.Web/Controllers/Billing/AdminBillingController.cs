// <copyright file="AdminBillingController.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Web.Controllers.Billing
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Swashbuckle.AspNetCore.Annotations;
    using Vettly.Dto;
    using Vettly.Dto.Requests.Billing;
    using Vettly.Dto.Response.Billing;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Admin-only endpoints for managing billing plans, viewing all employer subscriptions and worker access records,
    /// and accessing the aggregated billing health dashboard.
    /// </summary>
    [ApiController]
    [Route(RouteConstants.AdminBillingControllerBase)]
    [Authorize(Policy = AuthPolicyConstants.AdminOnly)]
    public class AdminBillingController(IAdminBillingService adminBillingService) : ControllerBase
    {
        /// <summary>Returns the aggregated billing health dashboard.</summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The billing health dashboard data.</returns>
        [HttpGet(RouteConstants.AdminBillingDashboard)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<AdminBillingDashboardResponseDto>))]
        [SwaggerOperation(SwaggerOperationConstants.ADMINBILLINGGETDASHBOARDOPERATION, OperationId = nameof(GetDashboard))]
        public async Task<IActionResult> GetDashboard(CancellationToken cancellationToken)
        {
            var result = await adminBillingService.GetDashboardAsync(cancellationToken);
            return this.StatusCode(result.Validation.Code, result);
        }

        /// <summary>Returns all billing plans including inactive ones.</summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>All billing plans.</returns>
        [HttpGet(RouteConstants.AdminBillingPlans)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<BillingPlanResponseDto>>))]
        [SwaggerOperation(SwaggerOperationConstants.ADMINBILLINGGETALLPLANSOPERATION, OperationId = nameof(GetAllPlans))]
        public async Task<IActionResult> GetAllPlans(CancellationToken cancellationToken)
        {
            var result = await adminBillingService.GetAllPlansAsync(cancellationToken);
            return this.StatusCode(result.Validation.Code, result);
        }

        /// <summary>Creates a new billing plan.</summary>
        /// <param name="request">The billing plan details to create.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The created billing plan, or 409 if a conflicting plan already exists.</returns>
        [HttpPost(RouteConstants.AdminBillingPlans)]
        [ProducesResponseType(201, Type = typeof(ResponseDto<BillingPlanResponseDto>))]
        [ProducesResponseType(409, Type = typeof(VoidResponse))]
        [SwaggerOperation(SwaggerOperationConstants.ADMINBILLINGCREATEPLANOPERATION, OperationId = nameof(CreatePlan))]
        public async Task<IActionResult> CreatePlan(AdminCreateBillingPlanRequestDto request, CancellationToken cancellationToken)
        {
            var result = await adminBillingService.CreatePlanAsync(request, cancellationToken);
            return this.StatusCode(result.Validation.Code, result);
        }

        /// <summary>Updates editable fields on a billing plan.</summary>
        /// <param name="planId">The identifier of the billing plan to update.</param>
        /// <param name="request">The updated billing plan details.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated billing plan, or 404 if not found.</returns>
        [HttpPut(RouteConstants.AdminBillingPlanById)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<BillingPlanResponseDto>))]
        [ProducesResponseType(404, Type = typeof(VoidResponse))]
        [SwaggerOperation(SwaggerOperationConstants.ADMINBILLINGUPDATEPLANOPERATION, OperationId = nameof(UpdatePlan))]
        public async Task<IActionResult> UpdatePlan(int planId, AdminUpdateBillingPlanRequestDto request, CancellationToken cancellationToken)
        {
            var result = await adminBillingService.UpdatePlanAsync(planId, request, cancellationToken);
            return this.StatusCode(result.Validation.Code, result);
        }

        /// <summary>Marks a billing plan as active, making it available for purchase.</summary>
        /// <param name="planId">The identifier of the billing plan to activate.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated billing plan, or 404 if not found.</returns>
        [HttpPut(RouteConstants.AdminBillingPlanActivate)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<BillingPlanResponseDto>))]
        [ProducesResponseType(404, Type = typeof(VoidResponse))]
        [SwaggerOperation(SwaggerOperationConstants.ADMINBILLINGACTIVATEPLANOPERATION, OperationId = nameof(ActivatePlan))]
        public async Task<IActionResult> ActivatePlan(int planId, CancellationToken cancellationToken)
        {
            var result = await adminBillingService.SetPlanActiveStateAsync(planId, true, cancellationToken);
            return this.StatusCode(result.Validation.Code, result);
        }

        /// <summary>Marks a billing plan as inactive, preventing new purchases.</summary>
        /// <param name="planId">The identifier of the billing plan to deactivate.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated billing plan, or 404 if not found.</returns>
        [HttpPut(RouteConstants.AdminBillingPlanDeactivate)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<BillingPlanResponseDto>))]
        [ProducesResponseType(404, Type = typeof(VoidResponse))]
        [SwaggerOperation(SwaggerOperationConstants.ADMINBILLINGDEACTIVATEPLANOPERATION, OperationId = nameof(DeactivatePlan))]
        public async Task<IActionResult> DeactivatePlan(int planId, CancellationToken cancellationToken)
        {
            var result = await adminBillingService.SetPlanActiveStateAsync(planId, false, cancellationToken);
            return this.StatusCode(result.Validation.Code, result);
        }

        /// <summary>Returns all employer subscriptions across the platform.</summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>All employer subscriptions.</returns>
        [HttpGet(RouteConstants.AdminBillingEmployerSubscriptions)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<EmployerSubscriptionResponseDto>>))]
        [SwaggerOperation(SwaggerOperationConstants.ADMINBILLINGGETEMPLOYERSUBSCRIPTIONSOPERATION, OperationId = nameof(GetEmployerSubscriptions))]
        public async Task<IActionResult> GetEmployerSubscriptions(CancellationToken cancellationToken)
        {
            var result = await adminBillingService.GetAllEmployerSubscriptionsAsync(cancellationToken);
            return this.StatusCode(result.Validation.Code, result);
        }

        /// <summary>Returns all worker access records across the platform.</summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>All worker access records.</returns>
        [HttpGet(RouteConstants.AdminBillingWorkerAccess)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<WorkerAccessResponseDto>>))]
        [SwaggerOperation(SwaggerOperationConstants.ADMINBILLINGGETWORKERACCESSOPERATION, OperationId = nameof(GetWorkerAccess))]
        public async Task<IActionResult> GetWorkerAccess(CancellationToken cancellationToken)
        {
            var result = await adminBillingService.GetAllWorkerAccessAsync(cancellationToken);
            return this.StatusCode(result.Validation.Code, result);
        }
    }
}
