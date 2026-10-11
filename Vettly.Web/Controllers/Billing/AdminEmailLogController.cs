// <copyright file="AdminEmailLogController.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Web.Controllers.Billing
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Swashbuckle.AspNetCore.Annotations;
    using Vettly.Dto;
    using Vettly.Dto.Response;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Admin-only endpoint for reviewing the transactional email send history.
    /// </summary>
    [ApiController]
    [Route(RouteConstants.AdminEmailLogControllerBase)]
    [Authorize(Policy = AuthPolicyConstants.AdminOnly)]
    public class AdminEmailLogController(IAdminEmailLogService adminEmailLogService) : ControllerBase
    {
        /// <summary>Returns the most recently sent transactional email log entries.</summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Recent email log entries, newest first.</returns>
        [HttpGet]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<EmailLogResponseDto>>))]
        [SwaggerOperation(SwaggerOperationConstants.ADMINEMAILLOGGETRECENTOPERATION, OperationId = nameof(GetRecent))]
        public async Task<IActionResult> GetRecent(CancellationToken cancellationToken)
        {
            var result = await adminEmailLogService.GetRecentAsync(cancellationToken);
            return this.StatusCode(result.Validation.Code, result);
        }
    }
}
