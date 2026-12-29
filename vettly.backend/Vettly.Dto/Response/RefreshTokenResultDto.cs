// <copyright file="RefreshTokenResultDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Internal result carrying the generated refresh token and its storage hash.
    /// </summary>
    public class RefreshTokenResultDto
    {
        /// <summary>Gets or sets the plaintext refresh token to return to the client.</summary>
        public required string Token { get; set; }

        /// <summary>Gets or sets the hashed representation of the token stored in the database.</summary>
        public required string TokenHash { get; set; }

        /// <summary>Gets or sets the UTC date and time at which the refresh token expires.</summary>
        public required DateTime ExpiresAt { get; set; }
    }
}
