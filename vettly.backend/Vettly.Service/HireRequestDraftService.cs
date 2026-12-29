// <copyright file="HireRequestDraftService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service;

using System.Text.Json;
using Mapster;
using Microsoft.Extensions.Logging;
using Vettly.Dto;
using Vettly.Dto.Requests;
using Vettly.Dto.Response;
using Vettly.Entities;
using Vettly.Interface.Common;
using Vettly.Interface.Services;
using Vettly.Utilities;

/// <summary>
/// Manages employer hire request wizard drafts, enforcing ownership and 7-day expiry.
/// </summary>
internal class HireRequestDraftService(
    ILogger<HireRequestDraftService> logger,
    IUnitOfWork unitOfWork) : IHireRequestDraftService
{
    /// <summary>Number of days before a saved draft automatically expires.</summary>
    private const int DraftExpiryDays = 7;

    /// <inheritdoc/>
    public async Task<ResponseDto<HireRequestDraftResponseDto>> SaveDraftAsync(
        SaveHireRequestDraftDto request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null)
            {
                return new ResponseDto<HireRequestDraftResponseDto> { Validation = CustomValidation.Unauthorized };
            }

            var employer = await this.ResolveEmployerAsync(currentUser.Id);
            if (employer == null)
            {
                return new ResponseDto<HireRequestDraftResponseDto> { Validation = CustomValidation.Forbidden };
            }

            if (!int.TryParse(request.WorkerProfileId, out var workerProfileId) || workerProfileId <= 0)
            {
                return new ResponseDto<HireRequestDraftResponseDto> { Validation = CustomValidation.BadRequest };
            }

            var now = DateTime.UtcNow;
            var draftJson = JsonSerializer.Serialize(request.DraftData);

            var draft = new HireRequestDraftEntity
            {
                EmployerProfileId = employer.Id,
                WorkerProfileId = workerProfileId,
                ProfileOccupationId = request.ProfileOccupationId,
                OccupationCategoryId = request.OccupationCategoryId,
                OccupationSlug = request.OccupationSlug,
                DraftJson = draftJson,
                CurrentStep = request.CurrentStep,
                ExpiresAt = now.AddDays(DraftExpiryDays),
                CreatedUser = currentUser.Id,
                CreatedDate = now,
                UpdatedUser = currentUser.Id,
                UpdatedDate = now,
                IsActive = true,
            };

            await unitOfWork.ExecuteInTransactionAsync(
                async () =>
            {
                await unitOfWork.HireRequestDraftRepository.UpsertAsync(draft, cancellationToken);
            },
                cancellationToken);

            var saved = await unitOfWork.HireRequestDraftRepository.GetByEmployerAndWorkerAsync(employer.Id, workerProfileId);
            return new ResponseDto<HireRequestDraftResponseDto>
            {
                Data = saved!.Adapt<HireRequestDraftResponseDto>(),
                Validation = CustomValidation.Created,
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error saving hire request draft.");
            return new ResponseDto<HireRequestDraftResponseDto> { Validation = CustomValidation.InternalServerError };
        }
    }

    /// <inheritdoc/>
    public async Task<ResponseDto<HireRequestDraftResponseDto>> GetDraftAsync(
        string workerProfileId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null)
            {
                return new ResponseDto<HireRequestDraftResponseDto> { Validation = CustomValidation.Unauthorized };
            }

            var employer = await this.ResolveEmployerAsync(currentUser.Id);
            if (employer == null)
            {
                return new ResponseDto<HireRequestDraftResponseDto> { Validation = CustomValidation.Forbidden };
            }

            if (!int.TryParse(workerProfileId, out var workerId) || workerId <= 0)
            {
                return new ResponseDto<HireRequestDraftResponseDto> { Validation = CustomValidation.BadRequest };
            }

            var draft = await unitOfWork.HireRequestDraftRepository.GetByEmployerAndWorkerAsync(employer.Id, workerId);
            if (draft == null || draft.ExpiresAt <= DateTime.UtcNow)
            {
                return new ResponseDto<HireRequestDraftResponseDto> { Validation = CustomValidation.NotFound };
            }

            return new ResponseDto<HireRequestDraftResponseDto>
            {
                Data = draft.Adapt<HireRequestDraftResponseDto>(),
                Validation = CustomValidation.Successful,
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving hire request draft for worker {WorkerProfileId}.", workerProfileId);
            return new ResponseDto<HireRequestDraftResponseDto> { Validation = CustomValidation.InternalServerError };
        }
    }

    /// <inheritdoc/>
    public async Task<ResponseDto<bool>> DeleteDraftAsync(
        string draftId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser == null)
            {
                return new ResponseDto<bool> { Validation = CustomValidation.Unauthorized };
            }

            var employer = await this.ResolveEmployerAsync(currentUser.Id);
            if (employer == null)
            {
                return new ResponseDto<bool> { Validation = CustomValidation.Forbidden };
            }

            if (!int.TryParse(draftId, out var id) || id <= 0)
            {
                return new ResponseDto<bool> { Validation = CustomValidation.BadRequest };
            }

            var draft = await unitOfWork.HireRequestDraftRepository.GetAsync(x => x.Id == id);
            if (draft == null)
            {
                return new ResponseDto<bool> { Validation = CustomValidation.NotFound };
            }

            if (draft.EmployerProfileId != employer.Id)
            {
                return new ResponseDto<bool> { Validation = CustomValidation.Forbidden };
            }

            await unitOfWork.ExecuteInTransactionAsync(
                async () =>
            {
                unitOfWork.HireRequestDraftRepository.DeleteDraft(draft);
                await Task.CompletedTask;
            },
                cancellationToken);

            return new ResponseDto<bool> { Data = true, Validation = CustomValidation.NoContent };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting hire request draft {DraftId}.", draftId);
            return new ResponseDto<bool> { Validation = CustomValidation.InternalServerError };
        }
    }

    // employerUserId is the NameIdentifier claim value (Identity user ID string).
    private async Task<Vettly.Entities.Account.EmployerProfileEntity?> ResolveEmployerAsync(string employerUserId)
    {
        if (string.IsNullOrWhiteSpace(employerUserId))
        {
            return null;
        }

        return await unitOfWork.EmployerProfileRepository.GetAsync(x => x.UserId == employerUserId, asNoTracking: false);
    }
}
