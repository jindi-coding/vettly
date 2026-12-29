// <copyright file="GoogleAuthenticationService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Google.Apis.Auth;
    using Microsoft.Extensions.Options;
    using Vettly.Dto.Configuration;
    using Vettly.Interface.Services;

    /// <summary>
    /// Wraps the Google JWT validation library to verify Google Sign-In ID tokens against the configured client ID.
    /// </summary>
    internal class GoogleAuthenticationService(IOptions<AppSettings> appSettings) : IGoogleAuthenticationService
    {
        /// <summary>
        /// Validates a Google ID token and returns the verified payload.
        /// </summary>
        /// <param name="idToken">The raw Google ID token string from the client.</param>
        /// <returns>The verified Google JWT payload containing user identity claims.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the Google client ID is not configured.</exception>
        public async Task<GoogleJsonWebSignature.Payload> VerifyGoogleToken(string idToken)
        {
            if (string.IsNullOrWhiteSpace(appSettings.Value.Google.ClientId))
            {
                throw new InvalidOperationException("Google client id is not configured. Set Values:Google:ClientId through user-secrets, environment variables, or a secure secret store.");
            }

            var settings = new GoogleJsonWebSignature.ValidationSettings()
            {
                Audience = [appSettings.Value.Google.ClientId],
            };

            var payload = await GoogleJsonWebSignature.ValidateAsync(idToken, settings);
            return payload;
        }
    }
}
