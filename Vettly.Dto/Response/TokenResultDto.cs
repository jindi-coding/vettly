// <copyright file="TokenResultDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Internal result carrying the generated JWT access token and its metadata.
    /// </summary>
    public class TokenResultDto
    {
        /// <summary>Gets or sets the signed JWT access token string.</summary>
        public required string Token { get; set; }

        /// <summary>Gets or sets the unique identifier embedded in the JWT (the "jti" claim).</summary>
        public required string JwtId { get; set; }

        /// <summary>Gets or sets the UTC date and time at which the token expires.</summary>
        public required DateTime ExpiresAt { get; set; }
    }
}
