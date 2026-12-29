// <copyright file="ResponseUserDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    using Vettly.Enums;

    /// <summary>
    /// Simplified user response returned after registration or sign-in.
    /// </summary>
    public class ResponseUserDto
    {
        /// <summary>Gets or sets the type of the user (Worker or Employer).</summary>
        public required UserType UserType { get; set; }

        /// <summary>Gets or sets the JWT access token.</summary>
        public required string Token { get; set; }

        /// <summary>Gets or sets the refresh token; empty when not applicable.</summary>
        public string RefreshToken { get; set; } = string.Empty;

        /// <summary>Gets or sets the UTC expiry date and time of the access token.</summary>
        public DateTime? TokenExpiresAt { get; set; }

        /// <summary>Gets or sets the UTC expiry date and time of the refresh token.</summary>
        public DateTime? RefreshTokenExpiresAt { get; set; }

        /// <summary>Gets or sets the display name shown in the UI for this user.</summary>
        public required string DisplayName { get; set; }
    }
}
