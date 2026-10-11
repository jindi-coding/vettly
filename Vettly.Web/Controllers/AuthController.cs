// <copyright file="AuthController.cs" company="Vettly Powered by Jindi Holdings">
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
    /// Provides endpoints for user authentication, token refresh, and token revocation.
    /// </summary>
    [ApiController]
    [Route(RouteConstants.AuthControlerBase)]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        /// <summary>
        /// Authenticates a user via a Google ID token and returns JWT tokens.
        /// </summary>
        /// <param name="model">The Google ID token and intended user type.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Authentication tokens and account details, or 401 if the token is invalid.</returns>
        [AllowAnonymous]
        [HttpPost(RouteConstants.GoogleLogin)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<ResponseAuthDto>))]
        [ProducesResponseType(401, Type = typeof(ResponseDto<ResponseAuthDto>))]
        public async Task<IActionResult> GoogleLogin(RequestGoogleAuthDto model, CancellationToken cancellationToken)
        {
            var response = await authService.GoogleLogin(model, this.GetIpAddress(), cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Registers a worker using email and password credentials.
        /// </summary>
        /// <param name="model">The worker registration request.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Authentication tokens and account details.</returns>
        [AllowAnonymous]
        [HttpPost(RouteConstants.RegisterWorker)]
        [ProducesResponseType(201, Type = typeof(ResponseDto<ResponseAuthDto>))]
        [ProducesResponseType(400, Type = typeof(ResponseDto<ResponseAuthDto>))]
        [ProducesResponseType(409, Type = typeof(ResponseDto<ResponseAuthDto>))]
        public async Task<IActionResult> RegisterWorker(RegisterWorkerWithPasswordRequest model, CancellationToken cancellationToken)
        {
            var response = await authService.RegisterWorker(model, this.GetIpAddress(), cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Registers an individual employer using email and password credentials.
        /// </summary>
        /// <param name="model">The individual employer registration request.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Authentication tokens and account details.</returns>
        [AllowAnonymous]
        [HttpPost(RouteConstants.RegisterIndividualEmployer)]
        [ProducesResponseType(201, Type = typeof(ResponseDto<ResponseAuthDto>))]
        [ProducesResponseType(400, Type = typeof(ResponseDto<ResponseAuthDto>))]
        [ProducesResponseType(409, Type = typeof(ResponseDto<ResponseAuthDto>))]
        public async Task<IActionResult> RegisterIndividualEmployer(RegisterIndividualEmployerWithPasswordRequest model, CancellationToken cancellationToken)
        {
            var response = await authService.RegisterIndividualEmployer(model, this.GetIpAddress(), cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Authenticates a user via email and password and returns JWT tokens.
        /// </summary>
        /// <param name="model">The login request.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Authentication tokens and account details, or 401 if credentials are invalid.</returns>
        [AllowAnonymous]
        [HttpPost(RouteConstants.PasswordLogin)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<ResponseAuthDto>))]
        [ProducesResponseType(401, Type = typeof(ResponseDto<ResponseAuthDto>))]
        public async Task<IActionResult> Login(LoginWithPasswordRequest model, CancellationToken cancellationToken)
        {
            var response = await authService.LoginWithPassword(model, this.GetIpAddress(), cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Issues a new access token from a valid refresh token.
        /// </summary>
        /// <param name="model">The expired access token and the refresh token.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>New JWT tokens, or 401 if the refresh token is invalid or expired.</returns>
        [AllowAnonymous]
        [HttpPost(RouteConstants.RefreshToken)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<ResponseAuthDto>))]
        [ProducesResponseType(401, Type = typeof(ResponseDto<ResponseAuthDto>))]
        public async Task<IActionResult> RefreshToken(RequestRefreshTokenDto model, CancellationToken cancellationToken)
        {
            var response = await authService.RefreshToken(model, this.GetIpAddress(), cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns the authenticated user's current session identity without rotating tokens.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The current user, or 401 if the access token is invalid.</returns>
        [Authorize]
        [HttpGet(RouteConstants.CurrentUser)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<CurrentUserResponseDto>))]
        [ProducesResponseType(401, Type = typeof(ResponseDto<CurrentUserResponseDto>))]
        public async Task<IActionResult> GetCurrentUser(CancellationToken cancellationToken)
        {
            var response = await authService.GetCurrentUser(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Revokes an active refresh token, effectively signing the authenticated user out.
        /// </summary>
        /// <param name="model">The refresh token to revoke.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>True on success, or 404 if the token was not found.</returns>
        [Authorize]
        [HttpPost(RouteConstants.RevokeRefreshToken)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<bool>))]
        [ProducesResponseType(404, Type = typeof(ResponseDto<bool>))]
        public async Task<IActionResult> RevokeRefreshToken(RequestRevokeRefreshTokenDto model, CancellationToken cancellationToken)
        {
            var response = await authService.RevokeRefreshToken(model, this.GetIpAddress(), cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Resolves the remote IP address of the current HTTP connection.
        /// </summary>
        /// <returns>The IP address string, or an empty string when unavailable.</returns>
        private string GetIpAddress()
        {
            return this.HttpContext.Connection.RemoteIpAddress?.ToString() ?? string.Empty;
        }
    }
}
