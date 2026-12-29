// <copyright file="TokenServiceTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.Auth
{
    using System.IdentityModel.Tokens.Jwt;
    using System.Security.Claims;
    using Microsoft.Extensions.Options;
    using Vettly.Dto.Configuration;
    using Vettly.Entities.Account;
    using Vettly.Enums;
    using Vettly.Service;

    /// <summary>Covers the token service's JWT access token claim contents and refresh token generation/hashing.</summary>
    public class TokenServiceTests
    {
        /// <summary>Verifies that a generated access token's JWT includes the user identifier, role, user type, and account status claims.</summary>
        [Fact]
        public void GenerateAccessToken_IncludesRoleAndAccountClaims()
        {
            var service = CreateTokenService();
            var user = new ApplicationUserEntity
            {
                Id = "user-123",
                Email = "worker@example.com",
                UserName = "worker@example.com",
                UserType = UserType.Worker,
                AccountStatus = AccountLifecycleStatus.Active,
            };

            var token = service.GenerateAccessToken(user, [UserType.Worker.ToString()]);
            var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token.Token);

            Assert.Equal("user-123", jwt.Claims.First(claim => claim.Type == ClaimTypes.NameIdentifier).Value);
            Assert.Contains(jwt.Claims, claim => claim.Type == ClaimTypes.Role && claim.Value == UserType.Worker.ToString());
            Assert.Contains(jwt.Claims, claim => claim.Type == "userType" && claim.Value == UserType.Worker.ToString());
            Assert.Contains(jwt.Claims, claim => claim.Type == "accountStatus" && claim.Value == AccountLifecycleStatus.Active.ToString());
        }

        /// <summary>Verifies that a generated refresh token returns a distinct raw token and hash, that the hash matches re-hashing the raw token, and that it has a future expiry.</summary>
        [Fact]
        public void GenerateRefreshToken_ReturnsRawTokenAndHash()
        {
            var service = CreateTokenService();

            var refreshToken = service.GenerateRefreshToken();

            Assert.False(string.IsNullOrWhiteSpace(refreshToken.Token));
            Assert.False(string.IsNullOrWhiteSpace(refreshToken.TokenHash));
            Assert.NotEqual(refreshToken.Token, refreshToken.TokenHash);
            Assert.Equal(refreshToken.TokenHash, service.HashToken(refreshToken.Token));
            Assert.True(refreshToken.ExpiresAt > DateTime.UtcNow);
        }

        private static TokenService CreateTokenService()
        {
            return new TokenService(Options.Create(new AppSettings
            {
                JWT = new JWT
                {
                    Secret = "01234567890123456789012345678901",
                    Issuer = "vettly-test",
                    Audience = "vettly-test",
                    AccessTokenMinutes = 15,
                    RefreshTokenDays = 7,
                },
            }));
        }
    }
}
