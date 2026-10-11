// <copyright file="RequestRevokeRefreshTokenDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    /// <summary>
    /// Request payload for revoking an active refresh token, effectively signing the user out.
    /// </summary>
    public class RequestRevokeRefreshTokenDto
    {
        /// <summary>Gets or sets the refresh token to revoke.</summary>
        public required string RefreshToken { get; set; }
    }
}
