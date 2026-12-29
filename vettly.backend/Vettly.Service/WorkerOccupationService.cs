// <copyright file="WorkerOccupationService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Coordinates worker occupation selection during onboarding.
    /// </summary>
    internal class WorkerOccupationService(
        ILogger<WorkerOccupationService> logger,
        IUnitOfWork unitOfWork,
        IWorkerWorkflowService workerWorkflowService) : IWorkerOccupationService
    {
        /// <summary>Returns the occupation IDs currently selected by the authenticated worker.</summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>A list of selected occupation IDs, ordered ascending.</returns>
        public async Task<ResponseDto<WorkerOccupationSelectionResponseDto>> GetOccupations(CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();

                if (currentUser == null || currentUser.UserType != UserType.Worker)
                {
                    return new ResponseDto<WorkerOccupationSelectionResponseDto> { Validation = CustomValidation.Unauthorized };
                }

                var profile = await unitOfWork.ProfileRepository.GetAsync(
                    x => x.UserId == currentUser.Id,
                    include: x => x.Include(worker => worker.Occupations),
                    asNoTracking: true);

                return new ResponseDto<WorkerOccupationSelectionResponseDto>
                {
                    Data = new WorkerOccupationSelectionResponseDto
                    {
                        OccupationIds = profile?.Occupations
                            .Select(occupation => occupation.OccupationId)
                            .Distinct()
                            .OrderBy(id => id)
                            .ToList() ?? [],
                    },
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while loading worker occupation selections.");
                return new ResponseDto<WorkerOccupationSelectionResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<WorkerOnboardingResponseDto>> SelectOccupations(WorkerOccupationSelectionRequestDto model, CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();

                if (currentUser == null || currentUser.UserType != UserType.Worker)
                {
                    return new ResponseDto<WorkerOnboardingResponseDto> { Validation = CustomValidation.Unauthorized };
                }

                var profile = await unitOfWork.ProfileRepository.GetAsync(
                    x => x.UserId == currentUser.Id,
                    include: x => x
                        .Include(worker => worker.Occupations)
                        .ThenInclude(occupation => occupation.Verifications)
                        .Include(worker => worker.Addresses)
                        .Include(worker => worker.Documents));

                if (profile == null)
                {
                    return new ResponseDto<WorkerOnboardingResponseDto> { Validation = CustomValidation.NotFound };
                }

                var selectionValidationErrors = ValidateRequestedOccupationIds(model.OccupationIds);

                if (selectionValidationErrors.Count > 0)
                {
                    return BadRequest(selectionValidationErrors);
                }

                var requestedOccupationIds = model.OccupationIds.ToArray();
                var occupations = await unitOfWork.OccupationRepository.GetAllAsync(x => requestedOccupationIds.Contains(x.Id));
                var missingOccupationIds = requestedOccupationIds
                    .Except(occupations.Select(occupation => occupation.Id))
                    .ToArray();

                if (missingOccupationIds.Length > 0)
                {
                    return BadRequest(["One or more selected occupations do not exist."]);
                }

                if (occupations.Select(occupation => occupation.OccupationCategoryId).Distinct().Count() > 1)
                {
                    return BadRequest(["Select occupations from one category only."]);
                }

                await unitOfWork.ExecuteInTransactionAsync(
                    async () =>
                {
                    unitOfWork.ProfileOccupationRepository.RemoveRange(profile.Occupations);
                    profile.Occupations.Clear();

                    var profileOccupations = occupations.Select(occupation => new ProfileOccupationEntity
                    {
                        ProfileId = profile.Id,
                        Profile = profile,
                        OccupationId = occupation.Id,
                        Occupation = occupation,
                        VerificationStatus = VerificationStatus.Pending,
                        CreatedUser = currentUser.Id,
                        CreatedDate = DateTime.UtcNow,
                    }).ToList();

                    await unitOfWork.ProfileOccupationRepository.AddRangeAsync(profileOccupations, cancellationToken);

                    foreach (var profileOccupation in profileOccupations)
                    {
                        profile.Occupations.Add(profileOccupation);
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
                logger.LogError(exception, "An error occurred while saving worker occupation selections.");
                return new ResponseDto<WorkerOnboardingResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <summary>
        /// Validates that the requested occupation IDs are non-empty, contain no more than three entries, are unique, and are all positive.
        /// </summary>
        /// <param name="occupationIds">The collection of occupation IDs to validate.</param>
        /// <returns>A list of validation error messages. Empty when all IDs are valid.</returns>
        private static List<string> ValidateRequestedOccupationIds(IReadOnlyCollection<int>? occupationIds)
        {
            var errors = new List<string>();

            if (occupationIds == null || occupationIds.Count == 0)
            {
                errors.Add("Select at least one occupation.");
                return errors;
            }

            if (occupationIds.Count > 3)
            {
                errors.Add("Select no more than three occupations.");
            }

            if (occupationIds.Count != occupationIds.Distinct().Count())
            {
                errors.Add("Occupation selections must be unique.");
            }

            if (occupationIds.Any(id => id <= 0))
            {
                errors.Add("Occupation IDs must be valid.");
            }

            return errors;
        }

        private static ResponseDto<WorkerOnboardingResponseDto> BadRequest(List<string> errors)
        {
            return new ResponseDto<WorkerOnboardingResponseDto>
            {
                Validation = new ValidationMessage
                {
                    Code = CustomValidation.BadRequest.Code,
                    Messages = errors,
                },
            };
        }
    }
}
