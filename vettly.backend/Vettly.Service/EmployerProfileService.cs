// <copyright file="EmployerProfileService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;
    using Vettly.Entities.Account;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Handles employer company profile setup and keeps lifecycle timestamps consistent.
    /// </summary>
    internal class EmployerProfileService(
        ILogger<EmployerProfileService> logger,
        IUnitOfWork unitOfWork,
        IEmployerService employerService) : IEmployerProfileService
    {
        /// <inheritdoc/>
        public async Task<ResponseDto<EmployerProfileResponseDto>> GetProfile(CancellationToken cancellationToken = default)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null || currentUser.UserType != UserType.Employer)
            {
                return new ResponseDto<EmployerProfileResponseDto> { Validation = CustomValidation.NotFound };
            }

            var profile = await this.GetOrCreateProfile(currentUser, cancellationToken, includeSubscriptions: false);
            await unitOfWork.Commit(cancellationToken);

            return new ResponseDto<EmployerProfileResponseDto>
            {
                Data = MapProfile(profile),
                Validation = CustomValidation.Successful,
            };
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<EmployerProfileResponseDto>> SaveCompanyProfile(EmployerCompanyProfileRequestDto model, CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null || currentUser.UserType != UserType.Employer)
                {
                    return new ResponseDto<EmployerProfileResponseDto> { Validation = CustomValidation.NotFound };
                }

                EmployerProfileEntity? profile = null;
                await unitOfWork.ExecuteInTransactionAsync(
                    async () =>
                {
                    profile = await this.GetOrCreateProfile(currentUser, cancellationToken);

                    profile.CompanyName = model.CompanyName;
                    profile.RegistrationNumber = model.RegistrationNumber;
                    profile.VatNumber = model.VatNumber;
                    profile.CompanyEmail = model.CompanyEmail;
                    profile.CompanyPhone = model.CompanyPhone;
                    profile.WebsiteUrl = model.WebsiteUrl;
                    profile.AddressLine1 = model.AddressLine1;
                    profile.AddressLine2 = model.AddressLine2;
                    profile.City = model.City;
                    profile.Province = model.Province;
                    profile.PostalCode = model.PostalCode;
                    profile.CompanyDescription = model.CompanyDescription;
                    profile.DirectorFirstName = model.DirectorFirstName.Trim();
                    profile.DirectorLastName = model.DirectorLastName.Trim();
                    profile.DirectorHasSouthAfricanId = model.DirectorHasSouthAfricanId;
                    profile.DirectorIdentityNumber = model.DirectorHasSouthAfricanId ? model.DirectorIdentityNumber.Trim() : string.Empty;
                    profile.DirectorPassportNumber = model.DirectorHasSouthAfricanId ? string.Empty : model.DirectorPassportNumber.Trim();
                    profile.SubscriptionTier = model.PreferredSubscriptionTier;
                    profile.HasVehicle = model.HasVehicle;
                    profile.IsLookingForWorkers = model.IsLookingForWorkers;

                    this.ApplyLifecycle(profile);
                },
                    cancellationToken);

                return new ResponseDto<EmployerProfileResponseDto>
                {
                    Data = profile == null ? null : MapProfile(profile),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while saving employer company profile.");
                return new ResponseDto<EmployerProfileResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<EmployerOnboardingProfileResponseDto>> GetOnboardingProfile(CancellationToken cancellationToken = default)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null || currentUser.UserType != UserType.Employer)
            {
                return new ResponseDto<EmployerOnboardingProfileResponseDto> { Validation = CustomValidation.NotFound };
            }

            var profile = await unitOfWork.EmployerProfileRepository.GetAsync(x => x.UserId == currentUser.Id, asNoTracking: true);
            if (profile == null)
            {
                return new ResponseDto<EmployerOnboardingProfileResponseDto> { Validation = CustomValidation.NotFound };
            }

            return new ResponseDto<EmployerOnboardingProfileResponseDto>
            {
                Data = MapOnboardingProfile(profile),
                Validation = CustomValidation.Successful,
            };
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<EmployerOnboardingProfileResponseDto>> SaveOnboardingProfile(EmployerProfileRequestDto model, CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null || currentUser.UserType != UserType.Employer)
                {
                    return new ResponseDto<EmployerOnboardingProfileResponseDto> { Validation = CustomValidation.NotFound };
                }

                EmployerProfileEntity? profile = null;
                await unitOfWork.ExecuteInTransactionAsync(
                    async () =>
                {
                    profile = await this.GetOrCreateProfile(currentUser, cancellationToken);

                    profile.EmployerType = model.EmployerType;
                    profile.FirstName = model.FirstName;
                    profile.LastName = model.LastName;
                    profile.PhoneNumber = model.PhoneNumber;
                    profile.Email = model.Email;
                    profile.Address = model.Address;
                    profile.HasSouthAfricanId = model.HasSouthAfricanId;
                    profile.IdentityNumber = model.EmployerType == EmployerType.Individual && model.HasSouthAfricanId ? model.IdentityNumber.Trim() : string.Empty;
                    profile.PassportNumber = model.EmployerType == EmployerType.Individual && !model.HasSouthAfricanId ? model.PassportNumber.Trim() : string.Empty;
                    profile.CompanyName = model.CompanyName;
                    profile.RegistrationNumber = model.RegistrationNumber;
                    profile.TaxNumber = model.TaxNumber;
                    profile.ContactPersonName = model.ContactPersonName;
                    profile.DirectorFirstName = model.DirectorFirstName.Trim();
                    profile.DirectorLastName = model.DirectorLastName.Trim();
                    profile.DirectorHasSouthAfricanId = model.DirectorHasSouthAfricanId;
                    profile.DirectorIdentityNumber = model.DirectorHasSouthAfricanId ? model.DirectorIdentityNumber.Trim() : string.Empty;
                    profile.DirectorPassportNumber = model.DirectorHasSouthAfricanId ? string.Empty : model.DirectorPassportNumber.Trim();
                    profile.CompanyPhone = model.CompanyPhone;
                    profile.CompanyEmail = model.CompanyEmail;
                    profile.CompanyAddress = model.CompanyAddress;

                    this.ApplyLifecycle(profile);
                },
                    cancellationToken);

                return new ResponseDto<EmployerOnboardingProfileResponseDto>
                {
                    Data = profile == null ? null : MapOnboardingProfile(profile),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while saving employer onboarding profile.");
                return new ResponseDto<EmployerOnboardingProfileResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        private static EmployerProfileResponseDto MapProfile(EmployerProfileEntity profile)
        {
            return new EmployerProfileResponseDto
            {
                Id = profile.Id,
                UserId = profile.UserId,
                CompanyName = profile.CompanyName,
                RegistrationNumber = profile.RegistrationNumber,
                VatNumber = profile.VatNumber,
                CompanyEmail = profile.CompanyEmail,
                CompanyPhone = profile.CompanyPhone,
                WebsiteUrl = profile.WebsiteUrl,
                AddressLine1 = profile.AddressLine1,
                AddressLine2 = profile.AddressLine2,
                City = profile.City,
                Province = profile.Province,
                PostalCode = profile.PostalCode,
                CompanyDescription = profile.CompanyDescription,
                HasSouthAfricanId = profile.HasSouthAfricanId,
                IdentityNumber = profile.IdentityNumber,
                PassportNumber = profile.PassportNumber,
                DirectorIdentityNumber = profile.DirectorIdentityNumber,
                DirectorPassportNumber = profile.DirectorPassportNumber,
                DirectorHasSouthAfricanId = profile.DirectorHasSouthAfricanId,
                DirectorFirstName = profile.DirectorFirstName,
                DirectorLastName = profile.DirectorLastName,
                LifecycleStatus = profile.LifecycleStatus,
                SubscriptionTier = profile.SubscriptionTier,
                HasVehicle = profile.HasVehicle,
                IsLookingForWorkers = profile.IsLookingForWorkers,
                RegisteredAt = profile.RegisteredAt,
                CompanyProfileCompletedAt = profile.CompanyProfileCompletedAt,
                SubscriptionEligibleAt = profile.SubscriptionEligibleAt,
                HiringAccessGrantedAt = profile.HiringAccessGrantedAt,
            };
        }

        private static EmployerOnboardingProfileResponseDto MapOnboardingProfile(EmployerProfileEntity profile)
        {
            return new EmployerOnboardingProfileResponseDto
            {
                EmployerType = profile.EmployerType,
                FirstName = profile.FirstName,
                LastName = profile.LastName,
                PhoneNumber = profile.PhoneNumber,
                Email = profile.Email,
                Address = profile.Address,
                HasSouthAfricanId = profile.HasSouthAfricanId,
                IdentityNumber = profile.IdentityNumber,
                PassportNumber = profile.PassportNumber,
                CompanyName = profile.CompanyName,
                RegistrationNumber = profile.RegistrationNumber,
                TaxNumber = profile.TaxNumber,
                ContactPersonName = profile.ContactPersonName,
                DirectorFirstName = profile.DirectorFirstName,
                DirectorLastName = profile.DirectorLastName,
                DirectorHasSouthAfricanId = profile.DirectorHasSouthAfricanId,
                DirectorIdentityNumber = profile.DirectorIdentityNumber,
                DirectorPassportNumber = profile.DirectorPassportNumber,
                CompanyPhone = profile.CompanyPhone,
                CompanyEmail = profile.CompanyEmail,
                CompanyAddress = profile.CompanyAddress,
            };
        }

        /// <param name="includeSubscriptions">
        /// Pass true when the caller invokes ApplyLifecycle (which calls EvaluateAccess and reads subscription data).
        /// Pass false for read-only paths that only map profile fields to a DTO.
        /// </param>
        private async Task<EmployerProfileEntity> GetOrCreateProfile(ApplicationUserEntity currentUser, CancellationToken cancellationToken, bool includeSubscriptions = true)
        {
            var profile = await unitOfWork.EmployerProfileRepository.GetAsync(
                x => x.UserId == currentUser.Id,
                include: includeSubscriptions ? (x => x.Include(employer => employer.Subscriptions)) : null!);

            if (profile != null)
            {
                return profile;
            }

            profile = new EmployerProfileEntity
            {
                UserId = currentUser.Id,
                User = currentUser,
                LifecycleStatus = EmployerLifecycleStatus.Registered,
                RegisteredAt = DateTime.UtcNow,
                CreatedUser = currentUser.Id,
                CreatedDate = DateTime.UtcNow,
            };

            await unitOfWork.EmployerProfileRepository.CreateAsync(profile, 0, cancellationToken);
            return profile;
        }

        /// <summary>
        /// Evaluates the employer's current access level and updates the lifecycle status and completion timestamps accordingly.
        /// </summary>
        /// <param name="profile">The employer profile entity to update in-place.</param>
        private void ApplyLifecycle(EmployerProfileEntity profile)
        {
            var access = employerService.EvaluateAccess(profile);
            profile.LifecycleStatus = access.AccessLevel switch
            {
                "Suspended" => EmployerLifecycleStatus.Suspended,
                "Full" => EmployerLifecycleStatus.HiringAccess,
                "Browsing" => EmployerLifecycleStatus.SubscriptionEligible,
                _ => EmployerLifecycleStatus.Registered,
            };

            if (access.HasCompanyProfile)
            {
                profile.CompanyProfileCompletedAt ??= DateTime.UtcNow;
                profile.SubscriptionEligibleAt ??= DateTime.UtcNow;
            }

            if (access.HasHiringAccess)
            {
                profile.HiringAccessGrantedAt ??= DateTime.UtcNow;
            }
        }
    }
}
