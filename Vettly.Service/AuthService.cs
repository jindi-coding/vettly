// <copyright file="AuthService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using System.IdentityModel.Tokens.Jwt;
    using System.Security.Claims;
    using Google.Apis.Auth;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.Extensions.Logging;
    using Microsoft.IdentityModel.Tokens;
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;
    using Vettly.Entities.Account;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Handles Google-based authentication, token issuance, refresh, and revocation for all user types.
    /// </summary>
    internal class AuthService(
        ILogger<AuthService> logger,
        IUnitOfWork unitOfWork,
        UserManager<ApplicationUserEntity> userManager,
        IGoogleAuthenticationService googleAuthenticationService,
        ITokenService tokenService,
        IUserService userService,
        IAdminAccessService adminAccessService,
        ITransactionalEmailService transactionalEmailService) : IAuthService
    {
        /// <summary>
        /// Authenticates a user via a Google ID token, creating a new account if needed, and returns a JWT access/refresh token pair.
        /// </summary>
        /// <param name="model">The Google ID token and target user type.</param>
        /// <param name="ipAddress">The caller's IP address, stored on the refresh token.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Auth tokens and user metadata, or an error response for invalid or suspended accounts.</returns>
        public async Task<ResponseDto<ResponseAuthDto>> GoogleLogin(RequestGoogleAuthDto model, string ipAddress, CancellationToken cancellationToken = default)
        {
            try
            {
                var googleUser = await googleAuthenticationService.VerifyGoogleToken(model.IdToken);

                if (model.UserType == UserType.Admin)
                {
                    var adminUser = await adminAccessService.ResolveAdminGoogleLogin(
                        googleUser.Email,
                        googleUser.Subject,
                        googleUser.EmailVerified,
                        cancellationToken);

                    if (adminUser == null)
                    {
                        return new ResponseDto<ResponseAuthDto> { Validation = CustomValidation.Forbidden };
                    }

                    var adminResponse = await this.IssueTokens(adminUser, googleUser.FamilyName, ipAddress, cancellationToken);
                    return new ResponseDto<ResponseAuthDto>
                    {
                        Data = adminResponse,
                        Validation = CustomValidation.Successful,
                    };
                }

                var user = await unitOfWork.ApplicationUserRepository.GetByGoogleId(googleUser.Subject)
                    ?? await userManager.FindByEmailAsync(googleUser.Email);

                if (user == null)
                {
                    user = await this.CreateGoogleUser(googleUser, model.UserType);
                    await transactionalEmailService.SendWelcomeEmailAsync(
                        user.Email,
                        string.IsNullOrWhiteSpace(googleUser.Name) ? googleUser.Email : googleUser.Name,
                        model.UserType,
                        $"welcome-{user.Id}",
                        cancellationToken);
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(user.GoogleId) &&
                        !string.Equals(user.GoogleId, googleUser.Subject, StringComparison.Ordinal))
                    {
                        logger.LogWarning("Google subject mismatch for email {Email}.", googleUser.Email);
                        return new ResponseDto<ResponseAuthDto> { Validation = CustomValidation.Unauthorized };
                    }

                    var statusValidation = await this.ValidateAccountStatus(user);
                    if (statusValidation != null)
                    {
                        return statusValidation;
                    }

                    user.GoogleId = googleUser.Subject;
                    user.EmailConfirmed = googleUser.EmailVerified;
                    user.LastLoginAt = DateTime.UtcNow;
                    await userManager.UpdateAsync(user);
                }

                await userService.EnsureUserRole(user, user.UserType);
                var authResponse = await this.IssueTokens(user, googleUser.FamilyName, ipAddress, cancellationToken);

                return new ResponseDto<ResponseAuthDto>
                {
                    Data = authResponse,
                    Validation = CustomValidation.Successful,
                };
            }
            catch (InvalidJwtException exception)
            {
                logger.LogWarning(exception, "Google token validation failed.");
                return new ResponseDto<ResponseAuthDto> { Validation = CustomValidation.Unauthorized };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while processing Google login.");
                return new ResponseDto<ResponseAuthDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <summary>
        /// Rotates a refresh token: validates the existing pair, issues a new access/refresh token pair, and revokes the old refresh token.
        /// </summary>
        /// <param name="model">The expired access token and the current refresh token.</param>
        /// <param name="ipAddress">The caller's IP address recorded for audit purposes.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>New auth tokens, or an unauthorized response if the token pair is invalid or the account is inactive.</returns>
        public async Task<ResponseDto<ResponseAuthDto>> RefreshToken(RequestRefreshTokenDto model, string ipAddress, CancellationToken cancellationToken = default)
        {
            try
            {
                var principal = tokenService.GetPrincipalFromExpiredToken(model.AccessToken);
                var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
                var jwtId = principal.FindFirstValue(JwtRegisteredClaimNames.Jti);

                if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(jwtId))
                {
                    return new ResponseDto<ResponseAuthDto> { Validation = CustomValidation.Unauthorized };
                }

                var refreshTokenHash = tokenService.HashToken(model.RefreshToken);
                var storedRefreshToken = await unitOfWork.RefreshTokenRepository.GetAsync(x => x.TokenHash == refreshTokenHash);

                if (storedRefreshToken == null ||
                    storedRefreshToken.UserId != userId ||
                    storedRefreshToken.JwtId != jwtId ||
                    !storedRefreshToken.IsUsable)
                {
                    return new ResponseDto<ResponseAuthDto> { Validation = CustomValidation.Unauthorized };
                }

                var user = await userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    return new ResponseDto<ResponseAuthDto> { Validation = CustomValidation.Unauthorized };
                }

                var statusValidation = await this.ValidateAccountStatus(user);
                if (statusValidation != null)
                {
                    return statusValidation;
                }

                var roles = await userManager.GetRolesAsync(user);
                var accessToken = tokenService.GenerateAccessToken(user, roles);
                var refreshToken = tokenService.GenerateRefreshToken();

                storedRefreshToken.RevokedAt = DateTime.UtcNow;
                storedRefreshToken.RevokedByIp = ipAddress;
                storedRefreshToken.RevocationReason = "Rotated";
                storedRefreshToken.ReplacedByTokenHash = refreshToken.TokenHash;

                await unitOfWork.RefreshTokenRepository.CreateAsync(CreateRefreshTokenEntity(user.Id, accessToken.JwtId, refreshToken, ipAddress), 0, cancellationToken);
                await unitOfWork.Commit(cancellationToken);

                return new ResponseDto<ResponseAuthDto>
                {
                    Data = CreateAuthResponse(user, accessToken, refreshToken, user.UserName ?? string.Empty),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (SecurityTokenException exception)
            {
                logger.LogWarning(exception, "Refresh token request contained an invalid access token.");
                return new ResponseDto<ResponseAuthDto> { Validation = CustomValidation.Unauthorized };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while refreshing a token.");
                return new ResponseDto<ResponseAuthDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <summary>
        /// Registers a worker account using Identity password storage and issues JWT tokens.
        /// </summary>
        /// <param name="model">The worker registration request.</param>
        /// <param name="ipAddress">The caller's IP address, stored on the refresh token.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Auth tokens and user metadata, or an error response if registration fails.</returns>
        public async Task<ResponseDto<ResponseAuthDto>> RegisterWorker(RegisterWorkerWithPasswordRequest model, string ipAddress, CancellationToken cancellationToken = default)
        {
            return await this.RegisterPasswordUser(
                model.Email,
                model.Password,
                model.FirstName,
                model.LastName,
                model.PhoneNumber,
                UserType.Worker,
                ipAddress,
                cancellationToken);
        }

        /// <summary>
        /// Registers an individual employer account using Identity password storage and issues JWT tokens.
        /// </summary>
        /// <param name="model">The individual employer registration request.</param>
        /// <param name="ipAddress">The caller's IP address, stored on the refresh token.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Auth tokens and user metadata, or an error response if registration fails.</returns>
        public async Task<ResponseDto<ResponseAuthDto>> RegisterIndividualEmployer(RegisterIndividualEmployerWithPasswordRequest model, string ipAddress, CancellationToken cancellationToken = default)
        {
            return await this.RegisterPasswordUser(
                model.Email,
                model.Password,
                model.FirstName,
                model.LastName,
                model.PhoneNumber,
                UserType.Employer,
                ipAddress,
                cancellationToken);
        }

        /// <summary>
        /// Authenticates a user using email/password credentials and issues JWT tokens.
        /// </summary>
        /// <param name="model">The email/password login request.</param>
        /// <param name="ipAddress">The caller's IP address, stored on the refresh token.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Auth tokens and user metadata, or a generic unauthorized response.</returns>
        public async Task<ResponseDto<ResponseAuthDto>> LoginWithPassword(LoginWithPasswordRequest model, string ipAddress, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await userManager.FindByEmailAsync(model.Email);
                if (user == null)
                {
                    return GenericLoginFailure();
                }

                var statusValidation = await this.ValidateAccountStatus(user);
                if (statusValidation != null)
                {
                    return statusValidation;
                }

                if (await userManager.IsLockedOutAsync(user))
                {
                    return GenericLoginFailure();
                }

                if (!await userManager.CheckPasswordAsync(user, model.Password))
                {
                    await userManager.AccessFailedAsync(user);
                    return GenericLoginFailure();
                }

                await userManager.ResetAccessFailedCountAsync(user);
                user.LastLoginAt = DateTime.UtcNow;
                await userManager.UpdateAsync(user);

                var authResponse = await this.IssueTokens(user, GetDisplayName(user), ipAddress, cancellationToken);
                return new ResponseDto<ResponseAuthDto>
                {
                    Data = authResponse,
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while processing password login.");
                return new ResponseDto<ResponseAuthDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <summary>
        /// Returns the authenticated user represented by the current access token.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Current user details, or unauthorized if the user cannot be resolved.</returns>
        public async Task<ResponseDto<CurrentUserResponseDto>> GetCurrentUser(CancellationToken cancellationToken = default)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();

            if (currentUser == null)
            {
                return new ResponseDto<CurrentUserResponseDto> { Validation = CustomValidation.Unauthorized };
            }

            var statusValidation = await this.ValidateCurrentUserAccountStatus(currentUser);
            if (statusValidation != null)
            {
                return statusValidation;
            }

            var role = currentUser.UserType.ToString().ToLowerInvariant();
            var name = GetDisplayName(currentUser);

            return new ResponseDto<CurrentUserResponseDto>
            {
                Data = new CurrentUserResponseDto
                {
                    Id = currentUser.Id,
                    Email = currentUser.Email ?? string.Empty,
                    Name = string.IsNullOrWhiteSpace(name) ? currentUser.Email ?? "Signed-in user" : name,
                    Roles = [role],
                },
                Validation = CustomValidation.Successful,
            };
        }

        /// <summary>
        /// Explicitly revokes an active refresh token so it can no longer be used to issue new access tokens.
        /// </summary>
        /// <param name="model">The refresh token to revoke.</param>
        /// <param name="ipAddress">The caller's IP address recorded for audit purposes.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns><c>true</c> on success, or not-found if the token does not exist.</returns>
        public async Task<ResponseDto<bool>> RevokeRefreshToken(RequestRevokeRefreshTokenDto model, string ipAddress, CancellationToken cancellationToken = default)
        {
            var refreshTokenHash = tokenService.HashToken(model.RefreshToken);
            var storedRefreshToken = await unitOfWork.RefreshTokenRepository.GetAsync(x => x.TokenHash == refreshTokenHash);

            if (storedRefreshToken == null)
            {
                return new ResponseDto<bool> { Validation = CustomValidation.NotFound };
            }

            if (storedRefreshToken.IsUsable)
            {
                storedRefreshToken.RevokedAt = DateTime.UtcNow;
                storedRefreshToken.RevokedByIp = ipAddress;
                storedRefreshToken.RevocationReason = "Revoked by user";
                await unitOfWork.Commit(cancellationToken);
            }

            return new ResponseDto<bool>
            {
                Data = true,
                Validation = CustomValidation.Successful,
            };
        }

        private static ResponseDto<ResponseAuthDto> GenericLoginFailure()
        {
            return new ResponseDto<ResponseAuthDto>
            {
                Validation = new ValidationMessage
                {
                    Code = 401,
                    Messages = ["Invalid email or password."],
                },
            };
        }

        private static string GetDisplayName(ApplicationUserEntity user)
        {
            if (user.Profile != null)
            {
                return $"{user.Profile.FirstName} {user.Profile.LastName}".Trim();
            }

            if (user.EmployerProfile != null)
            {
                var companyName = user.EmployerProfile.CompanyName;
                if (!string.IsNullOrWhiteSpace(companyName))
                {
                    return companyName;
                }

                return $"{user.EmployerProfile.FirstName} {user.EmployerProfile.LastName}".Trim();
            }

            return user.UserName ?? user.Email ?? string.Empty;
        }

        private static RefreshTokenEntity CreateRefreshTokenEntity(string userId, string jwtId, RefreshTokenResultDto refreshToken, string ipAddress)
        {
            return new RefreshTokenEntity
            {
                UserId = userId,
                JwtId = jwtId,
                TokenHash = refreshToken.TokenHash,
                ExpiresAt = refreshToken.ExpiresAt,
                CreatedByIp = ipAddress,
                CreatedUser = userId,
                CreatedDate = DateTime.UtcNow,
            };
        }

        private static ResponseAuthDto CreateAuthResponse(ApplicationUserEntity user, TokenResultDto accessToken, RefreshTokenResultDto refreshToken, string displayName)
        {
            return new ResponseAuthDto
            {
                UserId = user.Id,
                UserType = user.UserType,
                AccountStatus = user.AccountStatus,
                Token = accessToken.Token,
                RefreshToken = refreshToken.Token,
                TokenExpiresAt = accessToken.ExpiresAt,
                RefreshTokenExpiresAt = refreshToken.ExpiresAt,
                DisplayName = displayName,
            };
        }

        private async Task<ApplicationUserEntity> CreateGoogleUser(GoogleJsonWebSignature.Payload googleUser, UserType userType)
        {
            var user = new ApplicationUserEntity
            {
                Email = googleUser.Email,
                EmailConfirmed = googleUser.EmailVerified,
                UserName = googleUser.Email,
                SecurityStamp = Guid.NewGuid().ToString(),
                GoogleId = googleUser.Subject,
                UserType = userType,
                AccountStatus = googleUser.EmailVerified ? AccountLifecycleStatus.Active : AccountLifecycleStatus.Pending,
                LastLoginAt = DateTime.UtcNow,
            };

            var result = await userManager.CreateAsync(user);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException("Unable to create user account.");
            }

            return user;
        }

        private async Task<ResponseDto<ResponseAuthDto>> RegisterPasswordUser(
            string email,
            string password,
            string firstName,
            string lastName,
            string? phoneNumber,
            UserType userType,
            string ipAddress,
            CancellationToken cancellationToken)
        {
            try
            {
                var normalizedEmail = email.Trim();
                var existingUser = await userManager.FindByEmailAsync(normalizedEmail);
                if (existingUser != null)
                {
                    return new ResponseDto<ResponseAuthDto> { Validation = CustomValidation.Conflict };
                }

                var user = new ApplicationUserEntity
                {
                    Email = normalizedEmail,
                    EmailConfirmed = false,
                    UserName = normalizedEmail,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    PhoneNumber = phoneNumber,
                    UserType = userType,
                    AccountStatus = AccountLifecycleStatus.Active,
                    LockoutEnabled = true,
                    LastLoginAt = DateTime.UtcNow,
                };

                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                {
                    return new ResponseDto<ResponseAuthDto>
                    {
                        Validation = result.Errors.Any(error => error.Code.Contains("Duplicate", StringComparison.OrdinalIgnoreCase))
                            ? CustomValidation.Conflict
                            : CustomValidation.BadRequest,
                    };
                }

                await userService.EnsureUserRole(user, userType);
                if (userType == UserType.Employer)
                {
                    await this.CreateIndividualEmployerProfile(user, firstName, lastName, phoneNumber, cancellationToken);
                }

                await transactionalEmailService.SendWelcomeEmailAsync(
                    user.Email,
                    $"{firstName} {lastName}".Trim(),
                    userType,
                    $"welcome-{user.Id}",
                    cancellationToken);

                var authResponse = await this.IssueTokens(user, $"{firstName} {lastName}".Trim(), ipAddress, cancellationToken);
                return new ResponseDto<ResponseAuthDto>
                {
                    Data = authResponse,
                    Validation = CustomValidation.Created,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while registering a password user.");
                return new ResponseDto<ResponseAuthDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        private async Task CreateIndividualEmployerProfile(
            ApplicationUserEntity user,
            string firstName,
            string lastName,
            string? phoneNumber,
            CancellationToken cancellationToken)
        {
            await unitOfWork.EmployerProfileRepository.CreateAsync(
                new EmployerProfileEntity
                {
                    UserId = user.Id,
                    User = user,
                    EmployerType = EmployerType.Individual,
                    FirstName = firstName,
                    LastName = lastName,
                    PhoneNumber = phoneNumber ?? string.Empty,
                    Email = user.Email ?? string.Empty,
                    LifecycleStatus = EmployerLifecycleStatus.Registered,
                    RegisteredAt = DateTime.UtcNow,
                    CreatedUser = user.Id,
                    CreatedDate = DateTime.UtcNow,
                },
                0,
                cancellationToken);

            await unitOfWork.Commit(cancellationToken);
        }

        private async Task<ResponseDto<ResponseAuthDto>?> ValidateAccountStatus(ApplicationUserEntity user)
        {
            if (await userService.IsActive(user))
            {
                return null;
            }

            return user.AccountStatus == AccountLifecycleStatus.Suspended
                ? new ResponseDto<ResponseAuthDto> { Validation = CustomValidation.Forbidden }
                : new ResponseDto<ResponseAuthDto> { Validation = CustomValidation.Unauthorized };
        }

        private async Task<ResponseDto<CurrentUserResponseDto>?> ValidateCurrentUserAccountStatus(ApplicationUserEntity user)
        {
            if (await userService.IsActive(user))
            {
                return null;
            }

            return user.AccountStatus == AccountLifecycleStatus.Suspended
                ? new ResponseDto<CurrentUserResponseDto> { Validation = CustomValidation.Forbidden }
                : new ResponseDto<CurrentUserResponseDto> { Validation = CustomValidation.Unauthorized };
        }

        private async Task<ResponseAuthDto> IssueTokens(ApplicationUserEntity user, string displayName, string ipAddress, CancellationToken cancellationToken)
        {
            var roles = await userManager.GetRolesAsync(user);
            var accessToken = tokenService.GenerateAccessToken(user, roles);
            var refreshToken = tokenService.GenerateRefreshToken();

            await unitOfWork.RefreshTokenRepository.CreateAsync(CreateRefreshTokenEntity(user.Id, accessToken.JwtId, refreshToken, ipAddress), 0, cancellationToken);
            await unitOfWork.Commit(cancellationToken);

            return CreateAuthResponse(user, accessToken, refreshToken, displayName);
        }
    }
}
