// <copyright file="IGoogleAuthenticationService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Google.Apis.Auth;

    /// <summary>
    /// Validates Google ID tokens and returns the decoded token payload.
    /// </summary>
    public interface IGoogleAuthenticationService
    {
        /// <summary>
        /// Validates the given Google ID token and returns the decoded payload if valid.
        /// </summary>
        /// <param name="idToken">The Google ID token to verify.</param>
        /// <returns>The decoded token payload containing user identity claims.</returns>
        /// <exception cref="InvalidJwtException">Thrown when the token is invalid or cannot be verified.</exception>
        Task<GoogleJsonWebSignature.Payload> VerifyGoogleToken(string idToken);
    }
}
