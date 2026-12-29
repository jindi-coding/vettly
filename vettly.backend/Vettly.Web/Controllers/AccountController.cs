// <copyright file="AccountController.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Web.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using Swashbuckle.AspNetCore.Annotations;
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Provides endpoints for account operations, including user registration and profile creation.
    /// </summary>
    /// <remarks>Base route is defined by RouteConstants.AccountControlerBase. Endpoints return ResponseDto
    /// responses and use validation-derived status codes.</remarks>
    /// <param name="accountService">Service handling account-related operations such as user registration and profile management.</param>
    [ApiController]
    [Route(RouteConstants.AccountControlerBase)]
    public class AccountController(IAccountService accountService) : ControllerBase
    {
        /// <summary>
        /// Registers a new user account.
        /// </summary>
        /// <param name="model">Registration details for the new user including email, password, and role.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The registered user summary, or a validation error when the request is invalid.</returns>
        /// <response code="200">Account created successfully.</response>
        /// <response code="400">Validation failed or account already exists.</response>
        [HttpPost(RouteConstants.AddAccount)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<ResponseUserDto>))]
        [ProducesResponseType(400, Type = typeof(ResponseDto<ResponseUserDto>))]
        [SwaggerOperation(SwaggerOperationConstants.ADDACCOUNTOPERATION, OperationId = nameof(CreateAccount))]
        public async Task<IActionResult> CreateAccount(RequestUserDto model, CancellationToken cancellationToken)
        {
            var res = await accountService.RegisterUser(model, cancellationToken);
            return this.StatusCode(res.Validation.Code, res);
        }

        /// <summary>
        /// Creates the profile record associated with the authenticated user.
        /// </summary>
        /// <param name="model">Profile setup details including name and contact information.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The created profile, or a validation error when the request is invalid.</returns>
        /// <response code="200">Profile created successfully.</response>
        /// <response code="400">Validation failed or profile already exists.</response>
        [HttpPost(RouteConstants.CreateProfile)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<ResponseProfileDto>))]
        [ProducesResponseType(400, Type = typeof(ResponseDto<ResponseProfileDto>))]
        [SwaggerOperation(SwaggerOperationConstants.CREATEPROFILEOPERATION, OperationId = nameof(CreateProfile))]
        public async Task<IActionResult> CreateProfile(RequestProfileDto model, CancellationToken cancellationToken)
        {
            var res = await accountService.CreateProfile(model, cancellationToken);
            return this.StatusCode(res.Validation.Code, res);
        }
    }
}
