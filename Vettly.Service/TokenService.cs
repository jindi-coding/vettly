// <copyright file="TokenService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using System.IdentityModel.Tokens.Jwt;
    using System.Security.Claims;
    using System.Security.Cryptography;
    using System.Text;
    using Microsoft.Extensions.Options;
    using Microsoft.IdentityModel.Tokens;
    using Vettly.Dto.Configuration;
    using Vettly.Dto.Response;
    using Vettly.Entities.Account;
    using Vettly.Interface.Services;

    /// <summary>
    /// Generates and validates JWT access tokens and cryptographic refresh tokens used for stateless authentication.
    /// </summary>
    internal class TokenService(IOptions<AppSettings> appSettings) : ITokenService
    {
        /// <summary>
        /// Generates a signed JWT access token containing user identity and role claims.
        /// </summary>
        /// <param name="user">The application user to generate the token for.</param>
        /// <param name="roles">The roles to include as claims in the token.</param>
        /// <returns>The generated token string, its JWT ID, and the UTC expiry time.</returns>
        public TokenResultDto GenerateAccessToken(ApplicationUserEntity user, IEnumerable<string> roles)
        {
            var jwtId = Guid.NewGuid().ToString("N");
            var expiresAt = DateTime.UtcNow.AddMinutes(appSettings.Value.JWT.AccessTokenMinutes);
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(appSettings.Value.JWT.Secret));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Jti, jwtId),
                new(ClaimTypes.NameIdentifier, user.Id),
                new(ClaimTypes.Email, user.Email ?? string.Empty),
                new(ClaimTypes.Name, user.UserName ?? string.Empty),
                new("userType", user.UserType.ToString()),
                new("accountStatus", user.AccountStatus.ToString()),
            };

            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

            var token = new JwtSecurityToken(
                issuer: appSettings.Value.JWT.Issuer,
                audience: appSettings.Value.JWT.Audience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials);

            return new TokenResultDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                JwtId = jwtId,
                ExpiresAt = expiresAt,
            };
        }

        /// <summary>
        /// Generates a cryptographically random refresh token and its SHA-256 hash for secure storage.
        /// </summary>
        /// <returns>The raw refresh token, its hash for persistence, and the UTC expiry time.</returns>
        public RefreshTokenResultDto GenerateRefreshToken()
        {
            var randomBytes = RandomNumberGenerator.GetBytes(64);
            var token = Convert.ToBase64String(randomBytes);

            return new RefreshTokenResultDto
            {
                Token = token,
                TokenHash = this.HashToken(token),
                ExpiresAt = DateTime.UtcNow.AddDays(appSettings.Value.JWT.RefreshTokenDays),
            };
        }

        /// <summary>
        /// Validates and extracts the claims principal from an expired JWT, ignoring the token lifetime during validation.
        /// </summary>
        /// <param name="accessToken">The expired (but otherwise valid) JWT access token string.</param>
        /// <returns>The <see cref="ClaimsPrincipal"/> extracted from the token.</returns>
        /// <exception cref="SecurityTokenException">Thrown when the token signature or algorithm is invalid.</exception>
        public ClaimsPrincipal GetPrincipalFromExpiredToken(string accessToken)
        {
            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = appSettings.Value.JWT.Issuer,
                ValidateAudience = true,
                ValidAudience = appSettings.Value.JWT.Audience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(appSettings.Value.JWT.Secret)),
                ValidateLifetime = false,
                RequireExpirationTime = true,
                RequireSignedTokens = true,
            };

            var principal = new JwtSecurityTokenHandler().ValidateToken(accessToken, validationParameters, out var securityToken);

            if (securityToken is not JwtSecurityToken jwtSecurityToken ||
                !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.Ordinal))
            {
                throw new SecurityTokenException("Invalid token.");
            }

            return principal;
        }

        /// <summary>
        /// Computes the SHA-256 hash of a token string for safe database storage.
        /// </summary>
        /// <param name="token">The raw token string to hash.</param>
        /// <returns>A Base64-encoded SHA-256 hash of the token.</returns>
        public string HashToken(string token)
        {
            var tokenBytes = Encoding.UTF8.GetBytes(token);
            var hashBytes = SHA256.HashData(tokenBytes);
            return Convert.ToBase64String(hashBytes);
        }
    }
}
