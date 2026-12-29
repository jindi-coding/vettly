// <copyright file="ITokenService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using System.Security.Claims;
    using Vettly.Dto.Response;
    using Vettly.Entities.Account;

    /// <summary>
    /// Provides JWT access token and refresh token generation and validation operations.
    /// </summary>
    public interface ITokenService
    {
        /// <summary>
        /// Generates a signed JWT access token for the specified user and their roles.
        /// </summary>
        /// <param name="user">The application user for whom the token is generated.</param>
        /// <param name="roles">The roles to include as claims in the token.</param>
        /// <returns>A token result containing the signed JWT string and its expiry.</returns>
        TokenResultDto GenerateAccessToken(ApplicationUserEntity user, IEnumerable<string> roles);

        /// <summary>
        /// Generates a new cryptographically random refresh token.
        /// </summary>
        /// <returns>A refresh token result containing the token string and its expiry.</returns>
        RefreshTokenResultDto GenerateRefreshToken();

        /// <summary>
        /// Extracts the claims principal from an expired access token without validating its lifetime.
        /// </summary>
        /// <param name="accessToken">The expired JWT access token string.</param>
        /// <returns>The claims principal extracted from the token.</returns>
        ClaimsPrincipal GetPrincipalFromExpiredToken(string accessToken);

        /// <summary>
        /// Computes a secure hash of the given token for safe storage.
        /// </summary>
        /// <param name="token">The plain-text token to hash.</param>
        /// <returns>A hashed representation of the token.</returns>
        string HashToken(string token);
    }
}
