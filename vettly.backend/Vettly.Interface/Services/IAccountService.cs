// <copyright file="IAccountService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;

    /// <summary>
    /// Manages user registration and worker profile creation.
    /// </summary>
    public interface IAccountService
    {
        /// <summary>
        /// Registers a new user using the provided Google authentication token, or logs in the user if they already
        /// exist.
        /// </summary>
        /// <remarks>If the user already exists, this method logs them in instead of creating a new
        /// account. The method uses Google authentication to verify the user's identity. The response's validation
        /// status indicates whether the operation was successful, resulted in a new user, or encountered an
        /// error.</remarks>
        /// <param name="model">The user registration request containing the Google ID token and related user information.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>A response containing the registered or logged-in user data, or an error when registration fails.</returns>
        Task<ResponseDto<ResponseUserDto>> RegisterUser(RequestUserDto model, CancellationToken cancellationToken = default);

        /// <summary>
        /// Creates the worker profile record for an authenticated Google user.
        /// </summary>
        /// <param name="model">Profile setup details including the Google ID token and nationality.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The created profile, or an error when the user or nationality record does not exist.</returns>
        Task<ResponseDto<ResponseProfileDto>> CreateProfile(RequestProfileDto model, CancellationToken cancellationToken = default);
    }
}
