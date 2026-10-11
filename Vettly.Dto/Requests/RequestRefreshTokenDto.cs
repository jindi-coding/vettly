// <copyright file="RequestRefreshTokenDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    /// <summary>
    /// Request payload for obtaining a new access token using an existing refresh token.
    /// </summary>
    public class RequestRefreshTokenDto
    {
        /// <summary>Gets or sets the expired or soon-to-expire JWT access token.</summary>
        public required string AccessToken { get; set; }

        /// <summary>Gets or sets the refresh token issued alongside the original access token.</summary>
        public required string RefreshToken { get; set; }
    }
}
