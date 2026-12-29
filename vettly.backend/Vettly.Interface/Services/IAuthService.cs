// <copyright file="IAuthService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;

    /// <summary>
    /// Manages authentication operations including Google login and JWT refresh token lifecycle.
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Authenticates a user via a Google ID token and returns access and refresh tokens.
        /// </summary>
        /// <param name="model">The Google authentication request containing the ID token.</param>
        /// <param name="ipAddress">The IP address of the requesting client, used for refresh token auditing.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Access and refresh token response, or an error if the token is invalid or the user is inactive.</returns>
        Task<ResponseDto<ResponseAuthDto>> GoogleLogin(RequestGoogleAuthDto model, string ipAddress, CancellationToken cancellationToken = default);

        /// <summary>
        /// Registers a worker using email/password credentials and returns access and refresh tokens.
        /// </summary>
        /// <param name="model">The worker registration request.</param>
        /// <param name="ipAddress">The IP address of the requesting client.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Access and refresh token response, or an error if registration fails.</returns>
        Task<ResponseDto<ResponseAuthDto>> RegisterWorker(RegisterWorkerWithPasswordRequest model, string ipAddress, CancellationToken cancellationToken = default);

        /// <summary>
        /// Registers an individual employer using email/password credentials and returns access and refresh tokens.
        /// </summary>
        /// <param name="model">The individual employer registration request.</param>
        /// <param name="ipAddress">The IP address of the requesting client.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Access and refresh token response, or an error if registration fails.</returns>
        Task<ResponseDto<ResponseAuthDto>> RegisterIndividualEmployer(RegisterIndividualEmployerWithPasswordRequest model, string ipAddress, CancellationToken cancellationToken = default);

        /// <summary>
        /// Authenticates a user using email/password credentials and returns access and refresh tokens.
        /// </summary>
        /// <param name="model">The login request.</param>
        /// <param name="ipAddress">The IP address of the requesting client.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Access and refresh token response, or a generic error if authentication fails.</returns>
        Task<ResponseDto<ResponseAuthDto>> LoginWithPassword(LoginWithPasswordRequest model, string ipAddress, CancellationToken cancellationToken = default);

        /// <summary>
        /// Issues a new access token and rotates the refresh token.
        /// </summary>
        /// <param name="model">The refresh token request containing the expired access token and current refresh token.</param>
        /// <param name="ipAddress">The IP address of the requesting client.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>New access and refresh tokens, or an error if the refresh token is invalid or expired.</returns>
        Task<ResponseDto<ResponseAuthDto>> RefreshToken(RequestRefreshTokenDto model, string ipAddress, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns the currently authenticated user without issuing or rotating tokens.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Current user details, or unauthorized when no authenticated user is available.</returns>
        Task<ResponseDto<CurrentUserResponseDto>> GetCurrentUser(CancellationToken cancellationToken = default);

        /// <summary>
        /// Revokes the specified refresh token, preventing its future use.
        /// </summary>
        /// <param name="model">The revoke request containing the refresh token to invalidate.</param>
        /// <param name="ipAddress">The IP address of the requesting client.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>True if the token was successfully revoked, or an error if the token is not found.</returns>
        Task<ResponseDto<bool>> RevokeRefreshToken(RequestRevokeRefreshTokenDto model, string ipAddress, CancellationToken cancellationToken = default);
    }
}
