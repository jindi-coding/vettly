// <copyright file="ResponseAuthDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    using Vettly.Enums;

    /// <summary>
    /// Authentication response returned after a successful login or token refresh.
    /// </summary>
    public class ResponseAuthDto
    {
        /// <summary>Gets or sets the unique identifier of the authenticated user.</summary>
        public required string UserId { get; set; }

        /// <summary>Gets or sets the type of the authenticated user (Worker or Employer).</summary>
        public required UserType UserType { get; set; }

        /// <summary>Gets or sets the current lifecycle status of the user's account.</summary>
        public required AccountLifecycleStatus AccountStatus { get; set; }

        /// <summary>Gets or sets the JWT access token.</summary>
        public required string Token { get; set; }

        /// <summary>Gets or sets the refresh token for obtaining new access tokens.</summary>
        public required string RefreshToken { get; set; }

        /// <summary>Gets or sets the UTC expiry date and time of the access token.</summary>
        public required DateTime TokenExpiresAt { get; set; }

        /// <summary>Gets or sets the UTC expiry date and time of the refresh token.</summary>
        public required DateTime RefreshTokenExpiresAt { get; set; }

        /// <summary>Gets or sets the display name shown in the UI for this user.</summary>
        public required string DisplayName { get; set; }
    }
}
