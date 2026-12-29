// <copyright file="WorkerProfileService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;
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
    /// Coordinates worker profile onboarding operations while keeping controllers thin.
    /// </summary>
    internal class WorkerProfileService(
        ILogger<WorkerProfileService> logger,
        IUnitOfWork unitOfWork,
        UserManager<ApplicationUserEntity> userManager,
        IWorkerWorkflowService workerWorkflowService,
        IWorkerReadinessService workerReadinessService) : IWorkerProfileService
    {
        /// <summary>Returns the authenticated worker's core onboarding profile fields.</summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The worker profile DTO, or an empty response if no profile exists yet.</returns>
        public async Task<ResponseDto<WorkerProfileResponseDto>> GetProfile(CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();

                if (currentUser == null || currentUser.UserType != UserType.Worker)
                {
                    return new ResponseDto<WorkerProfileResponseDto> { Validation = CustomValidation.Unauthorized };
                }

                var profile = await this.GetProfileForRead(currentUser.Id);

                return new ResponseDto<WorkerProfileResponseDto>
                {
                    Data = new WorkerProfileResponseDto
                    {
                        NationalityId = profile?.NationalityId ?? 0,
                        CurrentCountryId = profile?.CurrentCountryId ?? 0,
                        WorkCountryId = profile?.WorkCountryId ?? 0,
                        HasSouthAfricanId = profile?.HasSouthAfricanId ?? false,
                        FirstName = profile?.FirstName ?? string.Empty,
                        LastName = profile?.LastName ?? string.Empty,
                        PhoneNumber = currentUser.PhoneNumber!,
                        IdentityNumber = profile?.IdentityNumber ?? string.Empty,
                        PassportNumber = profile?.PassportNumber ?? string.Empty,
                        YearsExperience = profile?.YearsExperience ?? 0,
                        IsAvailable = profile?.IsAvailable ?? false,
                    },
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while loading worker profile onboarding data.");
                return new ResponseDto<WorkerProfileResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<WorkerOnboardingResponseDto>> SaveProfile(WorkerProfileSetupRequestDto model, CancellationToken cancellationToken = default)
        {
            try
            {
                var loggedInUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();

                if (loggedInUser == null || loggedInUser.UserType != UserType.Worker)
                {
                    return new ResponseDto<WorkerOnboardingResponseDto> { Validation = CustomValidation.Unauthorized };
                }

                var currentUser = await userManager.FindByIdAsync(loggedInUser.Id);
                var nationality = await unitOfWork.CountryRepository.GetAsync(x => x.Id == model.NationalityId);
                var currentCountry = await unitOfWork.CountryRepository.GetAsync(x => x.Id == model.CurrentCountryId);
                var workCountry = await unitOfWork.CountryRepository.GetAsync(x => x.Id == model.WorkCountryId);

                if (currentUser == null || nationality == null || currentCountry == null || workCountry == null)
                {
                    return new ResponseDto<WorkerOnboardingResponseDto> { Validation = CustomValidation.NotFound };
                }

                var identityNumber = model.HasSouthAfricanId ? model.IdentityNumber.Trim() : string.Empty;
                var passportNumber = model.HasSouthAfricanId ? string.Empty : model.PassportNumber.Trim();

                currentUser.PhoneNumber = model.PhoneNumber.Trim();
                var userUpdateResult = await userManager.UpdateAsync(currentUser);

                if (!userUpdateResult.Succeeded)
                {
                    return new ResponseDto<WorkerOnboardingResponseDto> { Validation = CustomValidation.InternalServerError };
                }

                WorkerProfileEntity? savedProfile = null;

                await unitOfWork.ExecuteInTransactionAsync(
                    async () =>
                {
                    var profile = await this.GetProfileForUpdate(currentUser.Id);

                    if (profile == null)
                    {
                        profile = new WorkerProfileEntity
                        {
                            FirstName = model.FirstName,
                            LastName = model.LastName,
                            IdentityNumber = identityNumber,
                            PassportNumber = passportNumber,
                            YearsExperience = model.YearsExperience,
                            IsAvailable = model.IsAvailable,
                            NationalityId = model.NationalityId,
                            Nationality = nationality,
                            CurrentCountryId = model.CurrentCountryId,
                            WorkCountryId = model.WorkCountryId,
                            HasSouthAfricanId = model.HasSouthAfricanId,
                            UserId = currentUser.Id,
                            User = currentUser,
                            CreatedUser = currentUser.Id,
                            CreatedDate = DateTime.UtcNow,
                            Status = ProfileStatus.Draft,
                            WorkerStatus = WorkerStatus.Draft,
                        };

                        await unitOfWork.ProfileRepository.CreateAsync(profile, 0, cancellationToken);
                    }
                    else
                    {
                        profile.FirstName = model.FirstName;
                        profile.LastName = model.LastName;
                        profile.IdentityNumber = identityNumber;
                        profile.PassportNumber = passportNumber;
                        profile.YearsExperience = model.YearsExperience;
                        profile.IsAvailable = model.IsAvailable;
                        profile.NationalityId = model.NationalityId;
                        profile.Nationality = nationality;
                        profile.CurrentCountryId = model.CurrentCountryId;
                        profile.WorkCountryId = model.WorkCountryId;
                        profile.HasSouthAfricanId = model.HasSouthAfricanId;
                    }

                    workerWorkflowService.Transition(profile, workerWorkflowService.DetermineNextDraftStatus(profile));
                    savedProfile = profile;
                },
                    cancellationToken);

                return new ResponseDto<WorkerOnboardingResponseDto>
                {
                    Data = savedProfile == null ? null : workerWorkflowService.CreateResponse(savedProfile),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while saving worker profile onboarding data.");
                return new ResponseDto<WorkerOnboardingResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<WorkerAddressResponseDto>> GetAddress(CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();

                if (currentUser == null || currentUser.UserType != UserType.Worker)
                {
                    return new ResponseDto<WorkerAddressResponseDto> { Validation = CustomValidation.Unauthorized };
                }

                var profile = await this.GetProfileForRead(currentUser.Id);
                var address = profile?.Addresses
                    .OrderBy(address => address.AddressType)
                    .FirstOrDefault();

                return new ResponseDto<WorkerAddressResponseDto>
                {
                    Data = new WorkerAddressResponseDto
                    {
                        Latitude = address?.Latitude ?? 0,
                        Longitude = address?.Longitude ?? 0,
                        Location = address?.Location ?? string.Empty,
                        City = address?.City ?? string.Empty,
                        Province = address?.Province ?? string.Empty,
                        AddressType = address?.AddressType ?? AddressType.Home,
                    },
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while loading worker address onboarding data.");
                return new ResponseDto<WorkerAddressResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<WorkerOnboardingResponseDto>> AddOrUpdateAddress(WorkerAddressSetupRequestDto model, CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await this.GetCurrentWorker();
                var profile = currentUser == null ? null : await this.GetProfileForUpdate(currentUser.Id);

                if (currentUser == null || profile == null)
                {
                    return new ResponseDto<WorkerOnboardingResponseDto> { Validation = CustomValidation.NotFound };
                }

                await unitOfWork.ExecuteInTransactionAsync(
                    async () =>
                {
                    var address = profile.Addresses.FirstOrDefault(x => x.AddressType == model.AddressType);

                    if (address == null)
                    {
                        address = new AddressEntity
                        {
                            ProfileId = profile.Id,
                            Profile = profile,
                            Latitude = model.Latitude,
                            Longitude = model.Longitude,
                            Location = model.Location,
                            City = model.City,
                            Province = model.Province,
                            AddressType = model.AddressType,
                            CreatedUser = currentUser.Id,
                            CreatedDate = DateTime.UtcNow,
                        };

                        await unitOfWork.AddressRepository.CreateAsync(address, 0, cancellationToken);
                        profile.Addresses.Add(address);
                    }
                    else
                    {
                        address.Latitude = model.Latitude;
                        address.Longitude = model.Longitude;
                        address.Location = model.Location;
                        address.City = model.City;
                        address.Province = model.Province;
                    }

                    workerWorkflowService.Transition(profile, workerWorkflowService.DetermineNextDraftStatus(profile));
                },
                    cancellationToken);

                return new ResponseDto<WorkerOnboardingResponseDto>
                {
                    Data = workerWorkflowService.CreateResponse(profile),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while saving worker address onboarding data.");
                return new ResponseDto<WorkerOnboardingResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<WorkerRequiredInformationResponseDto>> GetRequiredInformation(CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();

                if (currentUser == null || currentUser.UserType != UserType.Worker)
                {
                    return new ResponseDto<WorkerRequiredInformationResponseDto> { Validation = CustomValidation.Unauthorized };
                }

                var profile = await this.GetProfileForRead(currentUser.Id);

                return new ResponseDto<WorkerRequiredInformationResponseDto>
                {
                    Data = new WorkerRequiredInformationResponseDto
                    {
                        HasSouthAfricanId = profile?.HasSouthAfricanId ?? false,
                        IdentityNumber = profile?.IdentityNumber ?? string.Empty,
                        PassportNumber = profile?.PassportNumber ?? string.Empty,
                    },
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while loading worker required onboarding information.");
                return new ResponseDto<WorkerRequiredInformationResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<WorkerOnboardingResponseDto>> SaveRequiredInformation(WorkerRequiredInformationRequestDto model, CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await this.GetCurrentWorker();
                var profile = currentUser == null ? null : await this.GetProfileForUpdate(currentUser.Id);

                if (currentUser == null || profile == null)
                {
                    return new ResponseDto<WorkerOnboardingResponseDto> { Validation = CustomValidation.NotFound };
                }

                profile.HasSouthAfricanId = model.HasSouthAfricanId;
                profile.IdentityNumber = model.HasSouthAfricanId ? model.IdentityNumber.Trim() : string.Empty;
                profile.PassportNumber = model.HasSouthAfricanId ? string.Empty : model.PassportNumber.Trim();
                workerWorkflowService.Transition(profile, workerWorkflowService.DetermineNextDraftStatus(profile));

                await unitOfWork.Commit(cancellationToken);

                return new ResponseDto<WorkerOnboardingResponseDto>
                {
                    Data = workerWorkflowService.CreateResponse(profile),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while saving worker required onboarding information.");
                return new ResponseDto<WorkerOnboardingResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<WorkerOnboardingResponseDto>> SubmitForOnboarding(CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await this.GetCurrentWorker();
                var profile = currentUser == null ? null : await this.GetProfileForUpdate(currentUser.Id);

                if (currentUser == null || profile == null)
                {
                    return new ResponseDto<WorkerOnboardingResponseDto> { Validation = CustomValidation.NotFound };
                }

                var nextStatus = workerWorkflowService.DetermineNextDraftStatus(profile);

                if (nextStatus != WorkerStatus.PendingVerification)
                {
                    workerWorkflowService.Transition(profile, nextStatus);
                    await unitOfWork.Commit(cancellationToken);

                    return new ResponseDto<WorkerOnboardingResponseDto>
                    {
                        Data = workerWorkflowService.CreateResponse(profile),
                        Validation = CustomValidation.BadRequest,
                    };
                }

                var readiness = await workerReadinessService.EvaluateAsync(profile.Id);
                if (!readiness.CanSubmitForVerification)
                {
                    return new ResponseDto<WorkerOnboardingResponseDto>
                    {
                        Data = workerWorkflowService.CreateResponse(profile),
                        Validation = new ValidationMessage
                        {
                            Code = 400,
                            Messages = readiness.MissingMandatoryRequirements,
                        },
                    };
                }

                var payments = await unitOfWork.PaymentRepository.GetAllAsync(
                    payment => payment.WorkerProfileId == profile.Id && payment.PaymentType == PaymentType.WorkerActivation,
                    asNoTracking: true);
                var hasCompletedPayment = payments.Any(payment => payment.Status == PaymentStatus.Completed);

                if (hasCompletedPayment)
                {
                    profile.Status = ProfileStatus.Submitted;
                    workerWorkflowService.Transition(profile, WorkerStatus.PendingVerification);
                }
                else
                {
                    profile.Status = ProfileStatus.PaymentPending;
                    workerWorkflowService.Transition(profile, WorkerStatus.Draft);
                }

                await unitOfWork.Commit(cancellationToken);

                return new ResponseDto<WorkerOnboardingResponseDto>
                {
                    Data = workerWorkflowService.CreateResponse(profile),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while submitting worker onboarding progress.");
                return new ResponseDto<WorkerOnboardingResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<WorkerOnboardingProgressDto>> GetOnboardingProgress(CancellationToken cancellationToken = default)
        {
            var currentUser = await this.GetCurrentWorker();
            var profile = currentUser == null ? null : await this.GetProfileForRead(currentUser.Id);

            if (currentUser == null || profile == null)
            {
                return new ResponseDto<WorkerOnboardingProgressDto> { Validation = CustomValidation.NotFound };
            }

            var progress = workerWorkflowService.CalculateProgress(profile);
            var verificationPayment = await unitOfWork.PaymentRepository.GetAllAsync(
                payment => payment.WorkerProfileId == profile.Id && payment.PaymentType == PaymentType.WorkerActivation,
                asNoTracking: true);
            var latestPayment = verificationPayment
                .OrderByDescending(payment => payment.CreatedDate)
                .FirstOrDefault();

            progress.PaymentRequired = true;
            progress.PaymentStatus = latestPayment?.Status;
            progress.VerificationStatus = GetVerificationStatus(profile);
            ApplyPaymentProgress(progress, latestPayment);

            return new ResponseDto<WorkerOnboardingProgressDto>
            {
                Data = progress,
                Validation = CustomValidation.Successful,
            };
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<WorkerDemandScoreResponseDto>> GetDemandScore(CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await this.GetCurrentWorker();

                if (currentUser == null)
                {
                    return new ResponseDto<WorkerDemandScoreResponseDto> { Validation = CustomValidation.NotFound };
                }

                var profile = await unitOfWork.ProfileRepository.GetAsync(
                    profile => profile.UserId == currentUser.Id,
                    include: query => query
                        .Include(profile => profile.Occupations)
                        .ThenInclude(occupation => occupation.Occupation)
                        .Include(profile => profile.Occupations)
                        .ThenInclude(occupation => occupation.DemandScores),
                    asNoTracking: true);

                if (profile == null)
                {
                    return new ResponseDto<WorkerDemandScoreResponseDto> { Validation = CustomValidation.NotFound };
                }

                var bestOccupationScore = profile.Occupations
                    .Select(occupation => new
                    {
                        ProfileOccupation = occupation,
                        Score = occupation.DemandScores
                            .Where(score => score.IsCurrent)
                            .OrderByDescending(score => score.FinalScore)
                            .FirstOrDefault(),
                    })
                    .Where(item => item.Score != null)
                    .OrderByDescending(item => item.Score!.FinalScore)
                    .FirstOrDefault();

                return new ResponseDto<WorkerDemandScoreResponseDto>
                {
                    Data = new WorkerDemandScoreResponseDto
                    {
                        WorkerProfileId = profile.Id,
                        ProfileOccupationId = bestOccupationScore?.ProfileOccupation.Id,
                        OccupationName = bestOccupationScore?.ProfileOccupation.Occupation.Name ?? string.Empty,
                        DemandScore = Math.Round(bestOccupationScore?.Score?.FinalScore ?? 0, 2),
                        SuggestedHourlyRate = bestOccupationScore?.Score?.SuggestedHourlyRate ?? 0,
                        LastCalculated = bestOccupationScore?.Score?.LastCalculated,
                    },
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while loading worker demand score.");
                return new ResponseDto<WorkerDemandScoreResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <summary>
        /// Derives the most relevant verification status from the worker's documents or occupation verifications.
        /// </summary>
        /// <param name="profile">The worker profile entity with documents and occupations loaded.</param>
        /// <returns>The most recent verification status, or <c>null</c> if none exists.</returns>
        private static VerificationStatus? GetVerificationStatus(WorkerProfileEntity profile)
        {
            var documentStatus = profile.Documents
                .OrderByDescending(document => document.CreatedDate)
                .Select(document => (VerificationStatus?)document.Status)
                .FirstOrDefault();

            if (documentStatus.HasValue)
            {
                return documentStatus;
            }

            return profile.Occupations
                .SelectMany(occupation => occupation.Verifications)
                .OrderByDescending(verification => verification.CreatedDate)
                .Select(verification => (VerificationStatus?)verification.Status)
                .FirstOrDefault();
        }

        /// <summary>
        /// Updates the verification payment step in the onboarding progress DTO based on the latest payment status.
        /// </summary>
        /// <param name="progress">The onboarding progress DTO to update.</param>
        /// <param name="latestPayment">The most recent verification payment, or <c>null</c> if none exists.</param>
        private static void ApplyPaymentProgress(WorkerOnboardingProgressDto progress, PaymentEntity? latestPayment)
        {
            var paymentStep = progress.Steps.FirstOrDefault(step => step.Step == WorkerOnboardingStep.VerificationPayment);

            if (paymentStep == null)
            {
                return;
            }

            if (latestPayment?.Status == PaymentStatus.Completed)
            {
                paymentStep.IsCompleted = true;
                paymentStep.MissingReason = string.Empty;
                paymentStep.StatusLabel = "Completed";
                RefreshProgressSummary(progress);
                return;
            }

            if (latestPayment != null)
            {
                paymentStep.StatusLabel = latestPayment.Status.ToString();
            }
        }

        /// <summary>
        /// Recomputes the completion percentage and missing step lists on the progress DTO after a step status change.
        /// </summary>
        /// <param name="progress">The onboarding progress DTO to refresh.</param>
        private static void RefreshProgressSummary(WorkerOnboardingProgressDto progress)
        {
            var missingSteps = progress.Steps.Where(step => !step.IsCompleted).ToList();

            progress.CompletionPercentage = progress.Steps.Count == 0
                ? 0
                : progress.Steps.Count(step => step.IsCompleted) * 100 / progress.Steps.Count;
            progress.MissingSteps = missingSteps.Select(step => step.Step).ToList();
            progress.MissingStepLabels = missingSteps.Select(step => step.Label).ToList();
        }

        private async Task<ApplicationUserEntity?> GetCurrentWorker()
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();

            if (currentUser == null || currentUser.UserType != UserType.Worker)
            {
                return null;
            }

            return await userManager.FindByIdAsync(currentUser.Id);
        }

        private async Task<WorkerProfileEntity?> GetProfileForUpdate(string userId)
        {
            return await unitOfWork.ProfileRepository.GetAsync(
                x => x.UserId == userId,
                include: x => x
                    .Include(profile => profile.Occupations)
                    .ThenInclude(occupation => occupation.Verifications)
                    .Include(profile => profile.Addresses)
                    .Include(profile => profile.Documents));
        }

        private async Task<WorkerProfileEntity?> GetProfileForRead(string userId)
        {
            return await unitOfWork.ProfileRepository.GetAsync(
                x => x.UserId == userId,
                include: x => x
                    .Include(profile => profile.Occupations)
                    .ThenInclude(occupation => occupation.Verifications)
                    .Include(profile => profile.Addresses)
                    .Include(profile => profile.Documents),
                asNoTracking: true);
        }
    }
}
