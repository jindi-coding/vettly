// <copyright file="HiringService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Mapster;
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
    /// Coordinates employer hire requests, worker decisions, hiring contracts, notifications, and audit history.
    /// </summary>
    internal class HiringService(
        ILogger<HiringService> logger,
        IUnitOfWork unitOfWork,
        IHireWorkflowService hireWorkflowService,
        ITransactionalEmailService transactionalEmailService) : IHiringService
    {
        /// <summary>Number of days until a submitted hire request automatically expires if not acted upon.</summary>
        private const int DefaultRequestExpiryDays = 7;

        /// <inheritdoc/>
        public async Task<ResponseDto<HireRequestResponseDto>> CreateHireRequest(CreateHireRequestDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser?.EmployerProfile == null || currentUser.UserType != UserType.Employer)
                {
                    return new ResponseDto<HireRequestResponseDto> { Validation = CustomValidation.Forbidden };
                }

                var employerProfile = await unitOfWork.EmployerProfileRepository.GetAsync(
                    profile => profile.UserId == currentUser.Id,
                    include: query => query.Include(profile => profile.Subscriptions)
                                           .Include(profile => profile.EmployerSubscriptions),
                    asNoTracking: true);

                if (employerProfile == null)
                {
                    return new ResponseDto<HireRequestResponseDto> { Validation = CustomValidation.NotFound };
                }

                var individualAccess = await this.ValidateIndividualEmployerWorkerAccess(employerProfile);
                if (individualAccess != null)
                {
                    return new ResponseDto<HireRequestResponseDto> { Validation = individualAccess };
                }

                if (!int.TryParse(request.WorkerProfileId, out var workerProfileId) || workerProfileId <= 0)
                {
                    return new ResponseDto<HireRequestResponseDto> { Validation = CustomValidation.BadRequest };
                }

                var worker = await unitOfWork.ProfileRepository.GetAsync(
                    x => x.Id == workerProfileId && x.IsVisible && x.WorkerStatus == WorkerStatus.Verified && x.IsAvailable,
                    include: x => x.Include(profile => profile.User).Include(profile => profile.Occupations),
                    asNoTracking: true,
                    asSplitQuery: true);

                if (worker == null)
                {
                    return new ResponseDto<HireRequestResponseDto> { Validation = CustomValidation.NotFound };
                }

                if (request.ProfileOccupationId.HasValue && worker.Occupations.All(x => x.Id != request.ProfileOccupationId.Value))
                {
                    return new ResponseDto<HireRequestResponseDto> { Validation = CustomValidation.BadRequest };
                }

                var unlock = await this.GetActiveUnlock(currentUser.Id, workerProfileId);
                if (unlock == null)
                {
                    return new ResponseDto<HireRequestResponseDto> { Validation = CustomValidation.Forbidden };
                }

                var hireCreditPool = await unitOfWork.HireCreditPoolRepository.GetActiveByEmployerIdAsync(employerProfile.Id, cancellationToken);
                if (hireCreditPool == null)
                {
                    return new ResponseDto<HireRequestResponseDto> { Validation = CustomValidation.NoHireCredits };
                }

                var activeHireCreditPools = await unitOfWork.HireCreditPoolRepository.GetByEmployerIdAsync(employerProfile.Id, cancellationToken);
                var availableHireCredits = activeHireCreditPools
                    .Where(c => !c.IsExpired && c.RemainingCredits > 0)
                    .Sum(c => c.RemainingCredits);
                var remainingHireCredits = Math.Max(0, availableHireCredits - 1);

                var existing = await unitOfWork.HireRequestRepository.GetAsync(
                    x => x.EmployerProfileId == employerProfile.Id &&
                         x.WorkerProfileId == workerProfileId &&
                         (x.Status == HireRequestStatus.Submitted || x.Status == HireRequestStatus.Accepted || x.Status == HireRequestStatus.HiringStarted),
                    asNoTracking: true);

                if (existing != null)
                {
                    return new ResponseDto<HireRequestResponseDto> { Validation = CustomValidation.Conflict };
                }

                if (request.EmployerVehicleId.HasValue)
                {
                    var vehicle = await unitOfWork.VehicleRepository.GetAsync(
                        x => x.Id == request.EmployerVehicleId.Value && x.EmployerProfileId == employerProfile.Id && x.IsActive,
                        asNoTracking: true);

                    if (vehicle == null)
                    {
                        return new ResponseDto<HireRequestResponseDto> { Validation = CustomValidation.BadRequest };
                    }
                }

                string? budgetTypeName = null;
                if (request.BudgetTypeId.HasValue)
                {
                    var budgetType = await unitOfWork.BudgetTypeLookupRepository.GetAsync(
                        x => x.Id == request.BudgetTypeId.Value && x.IsActive,
                        asNoTracking: true);
                    if (budgetType == null)
                    {
                        return new ResponseDto<HireRequestResponseDto> { Validation = CustomValidation.BadRequest };
                    }

                    budgetTypeName = budgetType.Name;
                }

                var now = DateTime.UtcNow;
                var expiresAt = request.ExpiresAt.HasValue && request.ExpiresAt.Value > now
                    ? request.ExpiresAt.Value
                    : now.AddDays(DefaultRequestExpiryDays);
                var startDate = request.ProposedStartDate ?? request.StartDate;
                var endDate = request.ProposedEndDate ?? request.EndDate;
                var budgetRate = request.BudgetRate ?? request.OfferedHourlyRate;
                HireRequestEntity? hireRequest = null;
                await unitOfWork.ExecuteInTransactionAsync(
                    async () =>
                {
                    hireRequest = new HireRequestEntity
                    {
                        EmployerProfileId = employerProfile.Id,
                        WorkerProfileId = worker.Id,
                        ProfileOccupationId = request.ProfileOccupationId,
                        ProfileUnlockId = unlock?.Id,
                        EmployerVehicleId = request.EmployerVehicleId,
                        Status = HireRequestStatus.Submitted,
                        Role = request.Role.Trim(),
                        OfferedHourlyRate = budgetRate,
                        BudgetRate = budgetRate,
                        BudgetTypeId = request.BudgetTypeId,
                        BudgetTypeName = budgetTypeName,
                        ProposedStartDate = startDate,
                        ProposedEndDate = endDate,
                        Duration = request.Duration.Trim(),
                        WorkLocation = request.WorkLocation.Trim(),
                        RequestedAt = now,
                        ExpiresAt = expiresAt,
                        Message = request.Message.Trim(),
                        RequirementDetails = request.RequirementDetails.HasValue
                            ? request.RequirementDetails.Value.GetRawText()
                            : null,
                        CreatedUser = currentUser.Id,
                        CreatedDate = now,
                    };

                    await unitOfWork.HireRequestRepository.CreateAsync(hireRequest, 0, cancellationToken);
                    await unitOfWork.HireStatusHistoryRepository.CreateAsync(CreateSubmittedHistory(hireRequest, currentUser.Id), 0, cancellationToken);
                    await unitOfWork.HireCreditTransactionRepository.CreateAsync(
                        new HireCreditTransactionEntity
                        {
                            HireCreditPoolId = hireCreditPool.Id,
                            EmployerProfileId = employerProfile.Id,
                            WorkerProfileId = worker.Id,
                            HireRequest = hireRequest,
                            CreditsConsumed = 1,
                            ConsumedAt = now,
                            Notes = "Hire request submitted.",
                            IsActive = true,
                            CreatedUser = currentUser.Id,
                            CreatedDate = now,
                        },
                        0,
                        cancellationToken);

                    hireCreditPool.ConsumedCredits++;
                    hireCreditPool.RemainingCredits--;
                    hireCreditPool.UpdatedUser = currentUser.Id;
                    hireCreditPool.UpdatedDate = now;

                    if (hireCreditPool.EmployerSubscription != null && hireCreditPool.EmployerSubscription.RemainingHireCredits > 0)
                    {
                        hireCreditPool.EmployerSubscription.RemainingHireCredits--;
                        hireCreditPool.EmployerSubscription.UpdatedUser = currentUser.Id;
                        hireCreditPool.EmployerSubscription.UpdatedDate = now;
                    }

                    if (request.OccupationRequirements.HasValue &&
                        request.OccupationCategoryId.HasValue &&
                        !string.IsNullOrWhiteSpace(request.OccupationSlug))
                    {
                        var requirements = new HireOccupationRequirementsEntity
                        {
                            HireRequest = hireRequest,
                            HireRequestId = hireRequest.Id,
                            OccupationCategoryId = request.OccupationCategoryId.Value,
                            OccupationSlug = request.OccupationSlug.Trim(),
                            RequirementsJson = request.OccupationRequirements.Value.GetRawText(),
                            CreatedUser = currentUser.Id,
                            CreatedDate = now,
                        };
                        await unitOfWork.HireOccupationRequirementsRepository.CreateAsync(requirements, 0, cancellationToken);
                    }

                    if (!string.IsNullOrWhiteSpace(request.DraftId) &&
                        int.TryParse(request.DraftId, out var draftId) &&
                        draftId > 0)
                    {
                        var draft = await unitOfWork.HireRequestDraftRepository.GetAsync(
                            x => x.Id == draftId && x.EmployerProfileId == employerProfile.Id);
                        if (draft != null)
                        {
                            unitOfWork.HireRequestDraftRepository.DeleteDraft(draft);
                        }
                    }

                    await unitOfWork.Commit(cancellationToken);
                    await this.AddNotification(
                        worker.UserId,
                        "New hire request",
                        $"{currentUser.EmployerProfile.CompanyName} sent you a hire request.",
                        NotificationType.HireRequestSubmitted,
                        hireRequest,
                        cancellationToken);
                    await transactionalEmailService.SendHireRequestSubmittedEmailAsync(
                        worker.User.Email,
                        GetEmployerDisplayName(currentUser.EmployerProfile),
                        $"{worker.FirstName} {worker.LastName}".Trim(),
                        $"hire-request-submitted-{hireRequest.Id}",
                        cancellationToken);
                },
                    cancellationToken);

                var loaded = await this.GetHireRequestForResponse(hireRequest!.Id, asNoTracking: true);
                var response = loaded!.Adapt<HireRequestResponseDto>();
                response.RemainingHireCredits = remainingHireCredits;
                return new ResponseDto<HireRequestResponseDto> { Data = response, Validation = CustomValidation.Created };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while creating a hire request.");
                return new ResponseDto<HireRequestResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<HireRequestResponseDto>> AcceptHireRequest(int hireRequestId, HireRequestDecisionDto request, CancellationToken cancellationToken = default)
        {
            return await this.WorkerDecision(hireRequestId, HireRequestStatus.Accepted, request, cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<HireRequestResponseDto>> RejectHireRequest(int hireRequestId, HireRequestDecisionDto request, CancellationToken cancellationToken = default)
        {
            return await this.WorkerDecision(hireRequestId, HireRequestStatus.Rejected, request, cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<HireRequestResponseDto>> StartHiring(int hireRequestId, StartHiringRequestDto? request, CancellationToken cancellationToken = default)
        {
            try
            {
                request ??= new StartHiringRequestDto();
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                var hireRequest = await this.GetHireRequestForUpdate(hireRequestId);
                if (currentUser?.EmployerProfile == null || hireRequest == null)
                {
                    return new ResponseDto<HireRequestResponseDto> { Validation = CustomValidation.NotFound };
                }

                if (hireRequest.EmployerProfileId != currentUser.EmployerProfile.Id)
                {
                    return new ResponseDto<HireRequestResponseDto> { Validation = CustomValidation.Forbidden };
                }

                if (hireRequest.Status == HireRequestStatus.HiringStarted)
                {
                    return new ResponseDto<HireRequestResponseDto> { Validation = CustomValidation.Conflict };
                }

                if (hireRequest.Status != HireRequestStatus.Accepted)
                {
                    return new ResponseDto<HireRequestResponseDto> { Validation = CustomValidation.BadRequest };
                }

                if (hireRequest.ExpiresAt <= DateTime.UtcNow)
                {
                    return await this.ExpireSingle(hireRequest, currentUser.Id, "Employer", cancellationToken);
                }

                await unitOfWork.ExecuteInTransactionAsync(
                    async () =>
                {
                    await hireWorkflowService.TransitionAsync(
                        hireRequest,
                        HireRequestStatus.HiringStarted,
                        currentUser.Id,
                        "Employer",
                        "Hiring started",
                        request.TermsSummary,
                        cancellationToken);

                    var contract = new HireContractEntity
                    {
                        HireRequest = hireRequest,
                        HireRequestId = hireRequest.Id,
                        EmployerProfileId = hireRequest.EmployerProfileId,
                        WorkerProfileId = hireRequest.WorkerProfileId,
                        Status = HireContractStatus.Active,
                        StartedAt = request.StartedAt ?? DateTime.UtcNow,
                        HourlyRate = hireRequest.OfferedHourlyRate,
                        TermsSummary = request.TermsSummary.Trim(),
                        CreatedUser = currentUser.Id,
                        CreatedDate = DateTime.UtcNow,
                    };

                    await unitOfWork.HireContractRepository.CreateAsync(contract, 0, cancellationToken);
                    await this.AddNotification(
                        hireRequest.WorkerProfile.UserId,
                        "Hiring started",
                        $"{hireRequest.EmployerProfile.CompanyName} started your hiring contract.",
                        NotificationType.HiringStarted,
                        hireRequest,
                        cancellationToken);
                },
                    cancellationToken);

                var loaded = await this.GetHireRequestForResponse(hireRequestId, asNoTracking: true);
                return new ResponseDto<HireRequestResponseDto> { Data = loaded!.Adapt<HireRequestResponseDto>(), Validation = CustomValidation.Successful };
            }
            catch (InvalidOperationException)
            {
                return new ResponseDto<HireRequestResponseDto> { Validation = CustomValidation.BadRequest };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while starting hiring for request {HireRequestId}.", hireRequestId);
                return new ResponseDto<HireRequestResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<EmployerHireRequestDashboardResponseDto>> GetEmployerHireRequests(EmployerHireRequestQueryDto request, CancellationToken cancellationToken = default)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser?.EmployerProfile == null)
            {
                return new ResponseDto<EmployerHireRequestDashboardResponseDto> { Validation = CustomValidation.Forbidden };
            }

            var page = Math.Max(request.Page, 1);
            var pageSize = Math.Clamp(request.PageSize, 1, 50);
            var statusFilter = ResolveDashboardStatus(request.Status);
            if (!string.IsNullOrWhiteSpace(request.Status) && statusFilter == null)
            {
                return new ResponseDto<EmployerHireRequestDashboardResponseDto> { Validation = CustomValidation.BadRequest };
            }

            var requests = await this.GetHireRequestsForDashboard(currentUser.EmployerProfile.Id);
            if (statusFilter.HasValue)
            {
                requests = requests.Where(x => x.Status == statusFilter.Value).ToList();
            }

            var total = requests.Count;
            var items = requests
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(MapDashboardItem)
                .ToList();

            return new ResponseDto<EmployerHireRequestDashboardResponseDto>
            {
                Data = new EmployerHireRequestDashboardResponseDto
                {
                    Data = items,
                    Page = page,
                    PageSize = pageSize,
                    Total = total,
                },
                Validation = CustomValidation.Successful,
            };
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<WorkerHireRequestInboxResponseDto>> GetWorkerHireRequests(WorkerHireRequestQueryDto request, CancellationToken cancellationToken = default)
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
            if (currentUser?.Profile == null)
            {
                return new ResponseDto<WorkerHireRequestInboxResponseDto> { Validation = CustomValidation.Forbidden };
            }

            var page = Math.Max(request.Page, 1);
            var pageSize = Math.Clamp(request.PageSize, 1, 50);
            var statusFilter = ResolveDashboardStatus(request.Status);
            if (!string.IsNullOrWhiteSpace(request.Status) && statusFilter == null)
            {
                return new ResponseDto<WorkerHireRequestInboxResponseDto> { Validation = CustomValidation.BadRequest };
            }

            var requests = await this.GetHireRequestsForWorkerInbox(currentUser.Profile.Id);
            if (statusFilter.HasValue)
            {
                requests = requests.Where(x => x.Status == statusFilter.Value).ToList();
            }

            var total = requests.Count;
            var items = requests
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(MapWorkerInboxItem)
                .ToList();

            return new ResponseDto<WorkerHireRequestInboxResponseDto>
            {
                Data = new WorkerHireRequestInboxResponseDto
                {
                    Data = items,
                    Page = page,
                    PageSize = pageSize,
                    Total = total,
                },
                Validation = CustomValidation.Successful,
            };
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<List<HireRequestResponseDto>>> ExpireHireRequests(CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null || currentUser.UserType != UserType.Admin)
                {
                    return new ResponseDto<List<HireRequestResponseDto>> { Validation = CustomValidation.Forbidden };
                }

                var expired = await unitOfWork.HireRequestRepository.GetAllAsync(
                    x => x.ExpiresAt <= DateTime.UtcNow && (x.Status == HireRequestStatus.Submitted || x.Status == HireRequestStatus.Accepted),
                    include: HireRequestIncludes,
                    asSplitQuery: true);

                await unitOfWork.ExecuteInTransactionAsync(
                    async () =>
                {
                    foreach (var hireRequest in expired)
                    {
                        await hireWorkflowService.TransitionAsync(hireRequest, HireRequestStatus.Expired, currentUser.Id, "Admin", "Request expired", cancellationToken: cancellationToken);
                        await this.AddNotification(
                            hireRequest.EmployerProfile.UserId,
                            "Hire request expired",
                            "A hire request expired before hiring started.",
                            NotificationType.HireRequestExpired,
                            hireRequest,
                            cancellationToken);
                    }
                },
                    cancellationToken);

                return new ResponseDto<List<HireRequestResponseDto>>
                {
                    Data = expired.Adapt<List<HireRequestResponseDto>>(),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while expiring hire requests.");
                return new ResponseDto<List<HireRequestResponseDto>> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<HireRequestResponseDto>> CompleteHireRequest(int hireRequestId, CompleteHireRequestDto? request, CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser?.EmployerProfile == null || currentUser.UserType != UserType.Employer)
                {
                    return new ResponseDto<HireRequestResponseDto> { Validation = CustomValidation.Forbidden };
                }

                var hireRequest = await this.GetHireRequestForUpdate(hireRequestId);
                if (hireRequest == null)
                {
                    return new ResponseDto<HireRequestResponseDto> { Validation = CustomValidation.NotFound };
                }

                if (hireRequest.EmployerProfileId != currentUser.EmployerProfile.Id)
                {
                    return new ResponseDto<HireRequestResponseDto> { Validation = CustomValidation.Forbidden };
                }

                if (hireRequest.Status != HireRequestStatus.HiringStarted)
                {
                    return new ResponseDto<HireRequestResponseDto> { Validation = CustomValidation.Conflict };
                }

                if (!CanCompleteHireRequest(hireRequest, DateTime.UtcNow))
                {
                    return new ResponseDto<HireRequestResponseDto> { Validation = CustomValidation.Conflict };
                }

                await unitOfWork.ExecuteInTransactionAsync(
                    async () =>
                {
                    var notes = request?.CompletionNotes?.Trim() ?? string.Empty;
                    await hireWorkflowService.TransitionAsync(hireRequest, HireRequestStatus.Completed, currentUser.Id, "Employer", "Engagement completed", notes, cancellationToken);

                    if (hireRequest.Contract != null)
                    {
                        hireRequest.Contract.Status = HireContractStatus.Completed;
                        hireRequest.Contract.EndedAt = DateTime.UtcNow;
                        hireRequest.Contract.UpdatedUser = currentUser.Id;
                    }

                    await this.AddNotification(
                        hireRequest.WorkerProfile.UserId,
                        "Engagement completed",
                        "Your hire engagement has been marked as completed. You can now leave a review.",
                        NotificationType.HireRequestCompleted,
                        hireRequest,
                        cancellationToken);
                    await transactionalEmailService.SendHireRequestCompletedEmailAsync(
                        currentUser.Email,
                        GetEmployerDisplayName(currentUser.EmployerProfile),
                        $"{hireRequest.WorkerProfile.FirstName} {hireRequest.WorkerProfile.LastName}".Trim(),
                        $"/employer/hire-requests/{hireRequest.Id}/rate",
                        $"hire-request-completed-{hireRequest.Id}",
                        cancellationToken);
                },
                    cancellationToken);

                var loaded = await this.GetHireRequestForResponse(hireRequestId, asNoTracking: true);
                return new ResponseDto<HireRequestResponseDto> { Data = loaded!.Adapt<HireRequestResponseDto>(), Validation = CustomValidation.Successful };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred completing hire request {HireRequestId}.", hireRequestId);
                return new ResponseDto<HireRequestResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public Task<ResponseDto<HireRequestResponseDto>> SendHireRequest(int workerProfileId, SendHireRequestRequestDto request, CancellationToken cancellationToken = default)
        {
            var hasJobTitle = !string.IsNullOrWhiteSpace(request.JobTitle);
            var message = hasJobTitle
                ? $"{request.JobTitle}: {request.Message}".Trim()
                : request.Message;

            return this.CreateHireRequest(
                new CreateHireRequestDto
                {
                    WorkerProfileId = workerProfileId.ToString(),
                    Role = hasJobTitle ? request.JobTitle : HireRequestConstants.DefaultRole,
                    WorkLocation = HireRequestConstants.DefaultWorkLocation,
                    Duration = HireRequestConstants.DefaultDuration,
                    Message = message,
                    ProposedStartDate = request.StartDate,
                },
                cancellationToken);
        }

        private static bool HasApprovedCheck(IEnumerable<VerificationRequestEntity> requests, VerificationCheckType checkType)
        {
            return requests.Any(request =>
                request.CheckType == checkType &&
                request.Status is VerificationStatus.Approved or VerificationStatus.Verified &&
                (!request.ExpiresAt.HasValue || request.ExpiresAt.Value > DateTime.UtcNow));
        }

        private static ValidationMessage Forbidden(string reason, string nextAction)
        {
            return new ValidationMessage
            {
                Code = 403,
                Messages = [reason, $"nextAction:{nextAction}"],
            };
        }

        private static Microsoft.EntityFrameworkCore.Query.IIncludableQueryable<HireRequestEntity, object> HireRequestIncludes(IQueryable<HireRequestEntity> query)
        {
            return query
                .Include(x => x.EmployerProfile)
                    .ThenInclude(x => x.User)
                .Include(x => x.WorkerProfile)
                    .ThenInclude(x => x.User)
                .Include(x => x.ProfileOccupation!)
                    .ThenInclude(x => x.Occupation)
                .Include(x => x.EmployerVehicle!)
                    .ThenInclude(x => x.VehicleManufacturer)
                .Include(x => x.EmployerVehicle!)
                    .ThenInclude(x => x.VehicleModel)
                .Include(x => x.Contract)
                .Include(x => x.History);
        }

        private static Microsoft.EntityFrameworkCore.Query.IIncludableQueryable<HireRequestEntity, object> DashboardHireRequestIncludes(IQueryable<HireRequestEntity> query)
        {
            return query
                .Include(x => x.WorkerProfile)
                    .ThenInclude(x => x.Addresses)
                .Include(x => x.ProfileOccupation!)
                    .ThenInclude(x => x.Occupation);
        }

        private static Microsoft.EntityFrameworkCore.Query.IIncludableQueryable<HireRequestEntity, object> WorkerInboxHireRequestIncludes(IQueryable<HireRequestEntity> query)
        {
            return query
                .Include(x => x.EmployerProfile)
                    .ThenInclude(x => x.User)
                .Include(x => x.ProfileOccupation!)
                    .ThenInclude(x => x.Occupation)
                .Include(x => x.EmployerVehicle!)
                    .ThenInclude(x => x.VehicleManufacturer)
                .Include(x => x.EmployerVehicle!)
                    .ThenInclude(x => x.VehicleModel);
        }

        private static HireStatusHistoryEntity CreateSubmittedHistory(HireRequestEntity request, string actorUserId)
        {
            return new HireStatusHistoryEntity
            {
                HireRequest = request,
                HireRequestId = request.Id,
                FromStatus = null,
                ToStatus = HireRequestStatus.Submitted,
                ActorUserId = actorUserId,
                ActorRole = "Employer",
                Reason = "Hire request submitted",
                ChangedAt = DateTime.UtcNow,
                CreatedUser = actorUserId,
                CreatedDate = DateTime.UtcNow,
            };
        }

        private static EmployerHireRequestDashboardItemDto MapDashboardItem(HireRequestEntity request)
        {
            var workerName = $"{request.WorkerProfile.FirstName} {request.WorkerProfile.LastName}".Trim();
            var address = request.WorkerProfile.Addresses.FirstOrDefault();
            var locationParts = new[] { address?.City ?? string.Empty, address?.Province ?? string.Empty }
                .Where(value => !string.IsNullOrWhiteSpace(value));

            return new EmployerHireRequestDashboardItemDto
            {
                Id = request.Id,
                WorkerProfileId = request.WorkerProfileId.ToString(),
                WorkerName = workerName,
                MaskedWorkerName = MaskName(request.WorkerProfile.FirstName, request.WorkerProfile.LastName),
                PrimaryOccupation = request.ProfileOccupation?.Occupation.Name ?? request.Role,
                Location = string.Join(", ", locationParts),
                Role = request.Role,
                Status = ToDashboardStatus(request.Status),
                StartDate = request.ProposedStartDate,
                EndDate = request.ProposedEndDate,
                Duration = request.Duration,
                BudgetRate = request.BudgetRate ?? request.OfferedHourlyRate,
                BudgetTypeId = request.BudgetTypeId,
                BudgetTypeName = request.BudgetTypeName,
                WorkLocation = request.WorkLocation,
                Message = request.Message,
                CreatedAt = request.RequestedAt,
                RespondedAt = request.RespondedAt,
                CanStart = request.Status == HireRequestStatus.Accepted,
                CanComplete = CanCompleteHireRequest(request, DateTime.UtcNow),
                EmployerVehicleId = request.EmployerVehicleId,
            };
        }

        private static bool CanCompleteHireRequest(HireRequestEntity request, DateTime now)
        {
            if (request.Status != HireRequestStatus.HiringStarted || !request.ProposedEndDate.HasValue)
            {
                return false;
            }

            var startsOnOrBeforeToday = !request.ProposedStartDate.HasValue || request.ProposedStartDate.Value.Date <= now.Date;
            return startsOnOrBeforeToday && request.ProposedEndDate.Value.Date <= now.Date;
        }

        private static WorkerHireRequestInboxItemDto MapWorkerInboxItem(HireRequestEntity request)
        {
            var employer = request.EmployerProfile;
            var employerUser = employer.User;
            var employerName = string.IsNullOrWhiteSpace(employerUser.UserName)
                ? employerUser.Email ?? employer.CompanyName
                : employerUser.UserName;

            return new WorkerHireRequestInboxItemDto
            {
                Id = request.Id,
                EmployerId = employer.UserId,
                EmployerName = employerName,
                CompanyName = employer.CompanyName,
                CompanyIndustry = employer.CompanyDescription,
                CompanyEmail = employer.CompanyEmail,
                CompanyPhone = employer.CompanyPhone,
                Role = request.Role,
                Status = ToDashboardStatus(request.Status),
                StartDate = request.ProposedStartDate,
                EndDate = request.ProposedEndDate,
                Duration = request.Duration,
                BudgetRate = request.BudgetRate ?? request.OfferedHourlyRate,
                BudgetTypeId = request.BudgetTypeId,
                BudgetTypeName = request.BudgetTypeName,
                WorkLocation = request.WorkLocation,
                Message = request.Message,
                RejectionReason = string.IsNullOrWhiteSpace(request.RejectionReason) ? null : request.RejectionReason,
                CreatedAt = request.RequestedAt,
                RespondedAt = request.RespondedAt,
                CanAccept = request.Status == HireRequestStatus.Submitted,
                CanReject = request.Status == HireRequestStatus.Submitted,
                EmployerVehicle = request.EmployerVehicle?.Adapt<HireRequestVehicleSummaryDto>(),
            };
        }

        /// <summary>
        /// Maps a client-supplied status string to the corresponding <see cref="HireRequestStatus"/> enum value.
        /// </summary>
        /// <param name="status">The string status from the query filter.</param>
        /// <returns>The matching status, or <c>null</c> for an empty input (returns all statuses).</returns>
        private static HireRequestStatus? ResolveDashboardStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                return null;
            }

            return status.Trim().ToLowerInvariant() switch
            {
                "pending" => HireRequestStatus.Submitted,
                "accepted" => HireRequestStatus.Accepted,
                "rejected" => HireRequestStatus.Rejected,
                "started" => HireRequestStatus.HiringStarted,
                "cancelled" => HireRequestStatus.Cancelled,
                _ => null,
            };
        }

        private static string ToDashboardStatus(HireRequestStatus status)
        {
            return status switch
            {
                HireRequestStatus.Submitted => "Pending",
                HireRequestStatus.HiringStarted => "Started",
                _ => status.ToString(),
            };
        }

        private static string GetEmployerDisplayName(EmployerProfileEntity employerProfile)
        {
            if (!string.IsNullOrWhiteSpace(employerProfile.CompanyName))
            {
                return employerProfile.CompanyName;
            }

            var name = $"{employerProfile.FirstName} {employerProfile.LastName}".Trim();
            return string.IsNullOrWhiteSpace(name) ? "there" : name;
        }

        private static string MaskName(string firstName, string lastName)
        {
            static string MaskPart(string value)
            {
                return string.IsNullOrWhiteSpace(value) ? string.Empty : $"{value[0]}***";
            }

            return string.Join(" ", new[] { MaskPart(firstName), MaskPart(lastName) }.Where(value => value.Length > 0));
        }

        /// <summary>
        /// Applies a worker accept or reject decision to a submitted hire request, including expiry handling and notifications.
        /// </summary>
        /// <param name="hireRequestId">The hire request to decide on.</param>
        /// <param name="status">The target status (Accepted or Rejected).</param>
        /// <param name="request">The decision details including reason and notes.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated hire request DTO.</returns>
        private async Task<ResponseDto<HireRequestResponseDto>> WorkerDecision(int hireRequestId, HireRequestStatus status, HireRequestDecisionDto request, CancellationToken cancellationToken)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                var hireRequest = await this.GetHireRequestForUpdate(hireRequestId);
                if (currentUser?.Profile == null || hireRequest == null)
                {
                    return new ResponseDto<HireRequestResponseDto> { Validation = CustomValidation.NotFound };
                }

                if (hireRequest.WorkerProfileId != currentUser.Profile.Id)
                {
                    return new ResponseDto<HireRequestResponseDto> { Validation = CustomValidation.Forbidden };
                }

                if (hireRequest.Status != HireRequestStatus.Submitted)
                {
                    return new ResponseDto<HireRequestResponseDto> { Validation = CustomValidation.Conflict };
                }

                if (status == HireRequestStatus.Rejected && string.IsNullOrWhiteSpace(request.Reason))
                {
                    return new ResponseDto<HireRequestResponseDto> { Validation = CustomValidation.BadRequest };
                }

                if (hireRequest.ExpiresAt <= DateTime.UtcNow)
                {
                    return await this.ExpireSingle(hireRequest, currentUser.Id, "Worker", cancellationToken);
                }

                await unitOfWork.ExecuteInTransactionAsync(
                    async () =>
                {
                    var reason = status == HireRequestStatus.Accepted ? "Worker accepted" : request.Reason.Trim();
                    await hireWorkflowService.TransitionAsync(hireRequest, status, currentUser.Id, "Worker", reason, request.Notes.Trim(), cancellationToken);
                    var notificationMessage = status == HireRequestStatus.Accepted
                        ? $"{hireRequest.WorkerProfile.FirstName} accepted your hire request."
                        : $"{hireRequest.WorkerProfile.FirstName} rejected your hire request.";
                    await this.AddNotification(
                        hireRequest.EmployerProfile.UserId,
                        status == HireRequestStatus.Accepted ? "Hire request accepted" : "Hire request rejected",
                        notificationMessage,
                        status == HireRequestStatus.Accepted ? NotificationType.HireRequestAccepted : NotificationType.HireRequestRejected,
                        hireRequest,
                        cancellationToken);
                    if (status == HireRequestStatus.Accepted)
                    {
                        await transactionalEmailService.SendHireRequestAcceptedEmailAsync(
                            hireRequest.EmployerProfile.User.Email,
                            GetEmployerDisplayName(hireRequest.EmployerProfile),
                            $"{hireRequest.WorkerProfile.FirstName} {hireRequest.WorkerProfile.LastName}".Trim(),
                            $"hire-request-accepted-{hireRequest.Id}",
                            cancellationToken);
                    }
                },
                    cancellationToken);

                var loaded = await this.GetHireRequestForResponse(hireRequestId, asNoTracking: true);
                return new ResponseDto<HireRequestResponseDto> { Data = loaded!.Adapt<HireRequestResponseDto>(), Validation = CustomValidation.Successful };
            }
            catch (InvalidOperationException)
            {
                return new ResponseDto<HireRequestResponseDto> { Validation = CustomValidation.BadRequest };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while applying worker decision for hire request {HireRequestId}.", hireRequestId);
                return new ResponseDto<HireRequestResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <summary>
        /// Transitions a single hire request to <see cref="HireRequestStatus.Expired"/> and returns a bad-request response.
        /// </summary>
        /// <param name="hireRequest">The hire request to expire.</param>
        /// <param name="actorUserId">The ID of the user triggering the expiry.</param>
        /// <param name="actorRole">The role label of the actor.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>A bad-request response with the expired hire request DTO.</returns>
        private async Task<ResponseDto<HireRequestResponseDto>> ExpireSingle(HireRequestEntity hireRequest, string actorUserId, string actorRole, CancellationToken cancellationToken)
        {
            await unitOfWork.ExecuteInTransactionAsync(
                async () =>
            {
                await hireWorkflowService.TransitionAsync(hireRequest, HireRequestStatus.Expired, actorUserId, actorRole, "Request expired", cancellationToken: cancellationToken);
            },
                cancellationToken);

            return new ResponseDto<HireRequestResponseDto> { Data = hireRequest.Adapt<HireRequestResponseDto>(), Validation = CustomValidation.BadRequest };
        }

        private async Task<ProfileUnlockEntity?> GetActiveUnlock(string employerUserId, int workerProfileId)
        {
            var unlocks = await unitOfWork.ProfileUnlockRepository.GetAllAsync(
                x => x.CreatedUser == employerUserId && x.ProfileId == workerProfileId && x.IsActive && x.ExpiresAt > DateTime.UtcNow,
                asNoTracking: true);

            return unlocks.OrderByDescending(x => x.ExpiresAt).FirstOrDefault();
        }

        private async Task<ValidationMessage?> ValidateIndividualEmployerWorkerAccess(EmployerProfileEntity employerProfile)
        {
            if (employerProfile.EmployerType != EmployerType.Individual)
            {
                return null;
            }

            var hasActiveSubscription = employerProfile.Subscriptions.Any(subscription => subscription.IsCurrentlyActive) ||
                employerProfile.EmployerSubscriptions.Any(subscription => subscription.IsCurrentlyActive);
            if (!hasActiveSubscription)
            {
                return Forbidden("Complete payment or activate your subscription before hiring workers.", "setup_subscription");
            }

            var requests = await unitOfWork.VerificationRequestRepository.GetAllAsync(
                request => request.SubjectType == VerificationSubjectType.EmployerIndividual &&
                    request.SubjectId == employerProfile.Id &&
                    request.VerificationType == VerificationType.Identity &&
                    (request.CheckType == VerificationCheckType.SAID ||
                        request.CheckType == VerificationCheckType.FaceMatch),
                asNoTracking: true);

            return HasApprovedCheck(requests, VerificationCheckType.SAID) &&
                HasApprovedCheck(requests, VerificationCheckType.FaceMatch)
                    ? null
                    : Forbidden("Complete individual identity verification before hiring workers.", "complete_individual_identity_verification");
        }

        private async Task<HireRequestEntity?> GetHireRequestForUpdate(int hireRequestId)
        {
            return await unitOfWork.HireRequestRepository.GetAsync(
                x => x.Id == hireRequestId,
                include: HireRequestIncludes,
                asSplitQuery: true);
        }

        private async Task<HireRequestEntity?> GetHireRequestForResponse(int hireRequestId, bool asNoTracking)
        {
            return await unitOfWork.HireRequestRepository.GetAsync(
                x => x.Id == hireRequestId,
                include: HireRequestIncludes,
                asNoTracking: asNoTracking,
                asSplitQuery: true);
        }

        private async Task<List<HireRequestEntity>> GetHireRequests(System.Linq.Expressions.Expression<Func<HireRequestEntity, bool>> predicate)
        {
            var requests = await unitOfWork.HireRequestRepository.GetAllAsync(
                predicate,
                include: HireRequestIncludes,
                asNoTracking: true,
                asSplitQuery: true);

            return requests.OrderByDescending(x => x.RequestedAt).ToList();
        }

        private async Task<List<HireRequestEntity>> GetHireRequestsForDashboard(int employerProfileId)
        {
            var requests = await unitOfWork.HireRequestRepository.GetAllAsync(
                x => x.EmployerProfileId == employerProfileId,
                include: DashboardHireRequestIncludes,
                asNoTracking: true,
                asSplitQuery: true);

            return requests.OrderByDescending(x => x.RequestedAt).ToList();
        }

        private async Task<List<HireRequestEntity>> GetHireRequestsForWorkerInbox(int workerProfileId)
        {
            var requests = await unitOfWork.HireRequestRepository.GetAllAsync(
                x => x.WorkerProfileId == workerProfileId,
                include: WorkerInboxHireRequestIncludes,
                asNoTracking: true,
                asSplitQuery: true);

            return requests.OrderByDescending(x => x.RequestedAt).ToList();
        }

        private async Task AddNotification(
            string userId,
            string title,
            string message,
            NotificationType type,
            HireRequestEntity request,
            CancellationToken cancellationToken)
        {
            await unitOfWork.NotificationRepository.CreateAsync(
                new NotificationEntity
                {
                    UserId = userId,
                    Title = title,
                    Message = message,
                    Type = type,
                    ActionUrl = $"/hiring/requests/{request.Id}",
                    RelatedEntityId = request.Id,
                    CreatedUser = request.CreatedUser,
                    CreatedDate = DateTime.UtcNow,
                },
                0,
                cancellationToken);
        }
    }
}
