// <copyright file="AccountService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Google.Apis.Auth;
    using MapsterMapper;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.Extensions.Logging;
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;
    using Vettly.Entities;
    using Vettly.Entities.Account;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Handles Google-authenticated user registration and worker profile creation.
    /// </summary>
    internal class AccountService(ILogger<AccountService> logger, IUnitOfWork unitOfWork, UserManager<ApplicationUserEntity> userManager,
        IGoogleAuthenticationService googleAuthentication, RoleManager<IdentityRole> roleManager, ITokenService tokenService,
        IMapper mapper) : IAccountService
    {
        /// <inheritdoc/>
        /// <param name="model">Profile details including Google ID token and nationality.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The created profile, or a not-found response if the user or nationality cannot be resolved.</returns>
        public async Task<ResponseDto<ResponseProfileDto>> CreateProfile(RequestProfileDto model, CancellationToken cancellationToken = default)
        {
            try
            {
                var googleUser = await googleAuthentication.VerifyGoogleToken(model.IdToken);
                var user = await userManager.FindByEmailAsync(googleUser.Email);
                var nationality = await unitOfWork.CountryRepository.GetAsync(s => s.Id == model.NationalityId);

                if (user == null || nationality == null)
                {
                    return new ResponseDto<ResponseProfileDto> { Validation = CustomValidation.NotFound };
                }

                var profileEntity = mapper.Map<WorkerProfileEntity>(model);
                profileEntity.CreatedUser = user.Id;
                profileEntity.Nationality = nationality;
                profileEntity.User = user;

                await unitOfWork.ProfileRepository.CreateAsync(profileEntity, 0, cancellationToken);
                await unitOfWork.Commit(cancellationToken);

                var response = mapper.Map<ResponseProfileDto>(profileEntity);
                response.Nationality = nationality.Name;

                return new ResponseDto<ResponseProfileDto>
                {
                    Data = response,
                    Validation = CustomValidation.Created,
                };
            }
            catch (Exception e)
            {
                logger.LogError(e, "An error occurred while creating a profile.");
                return new ResponseDto<ResponseProfileDto>
                {
                    Validation = CustomValidation.InternalServerError,
                };
            }
        }

        /// <inheritdoc/>
        /// <param name="model">Registration request including Google ID token and user type.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The authenticated user with tokens. Returns existing credentials if the user is already registered.</returns>
        public async Task<ResponseDto<ResponseUserDto>> RegisterUser(RequestUserDto model, CancellationToken cancellationToken = default)
        {
            try
            {
                var googleUser = await googleAuthentication.VerifyGoogleToken(model.IdToken);
                var hasUser = await userManager.FindByEmailAsync(googleUser.Email);

                if (hasUser != null)
                {
                    return new ResponseDto<ResponseUserDto>
                    {
                        Data = await this.Login(googleUser, hasUser),
                        Validation = CustomValidation.Successful,
                    };
                }

                var userModel = new ApplicationUserEntity
                {
                    Email = googleUser.Email,
                    EmailConfirmed = googleUser.EmailVerified,
                    UserName = googleUser.Email,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    GoogleId = googleUser.Subject,
                    UserType = model.UserType,
                };

                var result = await userManager.CreateAsync(userModel);

                if (result.Succeeded)
                {
                    string role = model.UserType.ToString();
                    if (!await roleManager.RoleExistsAsync(role))
                    {
                        await roleManager.CreateAsync(new IdentityRole { Name = role });
                    }

                    await userManager.AddToRoleAsync(userModel, role);

                    if (model.UserType == UserType.Employer)
                    {
                        await unitOfWork.EmployerProfileRepository.CreateAsync(
                            new EmployerProfileEntity
                            {
                                UserId = userModel.Id,
                                User = userModel,
                                LifecycleStatus = EmployerLifecycleStatus.Registered,
                                RegisteredAt = DateTime.UtcNow,
                                CreatedUser = userModel.Id,
                                CreatedDate = DateTime.UtcNow,
                            },
                            0,
                            cancellationToken);

                        await unitOfWork.Commit(cancellationToken);
                    }

                    return new ResponseDto<ResponseUserDto>
                    {
                        Data = await this.Login(googleUser, userModel),
                        Validation = CustomValidation.Created,
                    };
                }

                return new ResponseDto<ResponseUserDto>
                {
                    Validation = CustomValidation.InternalServerError,
                };
            }
            catch (Exception e)
            {
                logger.LogError(e, "An error occurred while registering a user.");
                return new ResponseDto<ResponseUserDto>
                {
                    Validation = CustomValidation.InternalServerError,
                };
            }
        }

        private async Task<ResponseUserDto> Login(GoogleJsonWebSignature.Payload googleUser, ApplicationUserEntity user)
        {
            var accessToken = tokenService.GenerateAccessToken(user, [user.UserType.ToString()]);

            return new ResponseUserDto
            {
                UserType = user.UserType,
                Token = accessToken.Token,
                TokenExpiresAt = accessToken.ExpiresAt,
                DisplayName = googleUser.FamilyName,
            };
        }
    }
}
