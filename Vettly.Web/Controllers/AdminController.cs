// <copyright file="AdminController.cs" company="Vettly Powered by Jindi Holdings">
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
    /// Provides admin user management endpoints for listing, creating, updating, and revoking admin access.
    /// </summary>
    [ApiController]
    [Authorize(Policy = AuthPolicyConstants.AdminOnly)]
    [Route(RouteConstants.AdminControlerBase)]
    public class AdminController(IAdminAccessService adminAccessService) : ControllerBase
    {
        /// <summary>Returns the list of all admin users.</summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The list of admin users.</returns>
        [HttpGet(RouteConstants.AdminUsers)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<AdminAccessListResponseDto>))]
        public async Task<IActionResult> GetAdmins(CancellationToken cancellationToken)
        {
            var response = await adminAccessService.GetAdmins(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Returns the list of all platform users.</summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The list of platform users.</returns>
        [HttpGet(RouteConstants.AdminPlatformUsers)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<AdminPlatformUserListResponseDto>))]
        public async Task<IActionResult> GetPlatformUsers(CancellationToken cancellationToken)
        {
            var response = await adminAccessService.GetPlatformUsers(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Creates a new admin user invitation.</summary>
        /// <param name="request">Email and role for the new admin.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The created admin access record.</returns>
        [HttpPost(RouteConstants.AdminUsers)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<AdminAccessDto>))]
        public async Task<IActionResult> CreateAdmin(CreateAdminAccessRequestDto request, CancellationToken cancellationToken)
        {
            var response = await adminAccessService.CreateAdmin(request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Updates the role of an existing admin user.</summary>
        /// <param name="adminAccessId">The admin access record identifier.</param>
        /// <param name="request">The new role to assign.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated admin access record.</returns>
        [HttpPut(RouteConstants.AdminUserById)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<AdminAccessDto>))]
        public async Task<IActionResult> UpdateAdmin(int adminAccessId, UpdateAdminAccessRequestDto request, CancellationToken cancellationToken)
        {
            var response = await adminAccessService.UpdateAdmin(adminAccessId, request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>Revokes admin access from the specified admin user.</summary>
        /// <param name="adminAccessId">The admin access record identifier.</param>
        /// <param name="request">The reason for revocation.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The revoked admin access record.</returns>
        [HttpPost(RouteConstants.AdminUserRevoke)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<AdminAccessDto>))]
        public async Task<IActionResult> RevokeAdmin(int adminAccessId, RevokeAdminAccessRequestDto request, CancellationToken cancellationToken)
        {
            var response = await adminAccessService.RevokeAdmin(adminAccessId, request, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }
    }
}
