// <copyright file="WorkerSearchService.cs" company="Vettly Powered by Jindi Holdings">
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
    using Vettly.Entities.Account;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Provides marketplace worker discovery while keeping ranking, paging, and masking rules in one place.
    /// </summary>
    internal class WorkerSearchService(
        ILogger<WorkerSearchService> logger,
        IUnitOfWork unitOfWork,
        IEmployerService employerService) : IWorkerSearchService
    {
        /// <inheritdoc/>
        public async Task<ResponseDto<WorkerSearchResultDto>> SearchAsync(WorkerSearchRequestDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null || currentUser.UserType != UserType.Employer)
                {
                    return new ResponseDto<WorkerSearchResultDto> { Validation = CustomValidation.Unauthorized };
                }

                var employerProfile = await this.GetCurrentEmployerProfile(currentUser.Id);
                if (employerProfile == null)
                {
                    return new ResponseDto<WorkerSearchResultDto> { Validation = CustomValidation.NotFound };
                }

                var access = employerService.EvaluateAccess(employerProfile);
                if (!access.CanBrowseWorkers)
                {
                    return new ResponseDto<WorkerSearchResultDto> { Validation = CustomValidation.Forbidden };
                }

                var individualAccess = await this.ValidateIndividualEmployerWorkerAccess(employerProfile);
                if (individualAccess != null)
                {
                    return new ResponseDto<WorkerSearchResultDto> { Validation = individualAccess };
                }

                var normalization = await this.NormalizeRequest(request);
                if (normalization != null)
                {
                    return new ResponseDto<WorkerSearchResultDto> { Validation = normalization };
                }

                var pageNumber = Math.Max(1, request.Page > 0 ? request.Page : request.PageNumber);
                var pageSize = Math.Clamp(request.PageSize, 1, 50);
                request.Page = pageNumber;
                request.PageNumber = pageNumber;
                request.PageSize = pageSize;

                var (workers, totalCount) = await unitOfWork.ProfileRepository.SearchMarketplaceAsync(request, cancellationToken);
                var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);
                var workerProfileIds = workers.Select(worker => worker.Id).ToList();
                var unlocks = await this.GetActiveUnlocks(currentUser.Id, workerProfileIds);
                var reputationByProfileId = await this.GetWorkerReputationByProfileId(workerProfileIds);
                var summaries = workers
                    .Select(worker => MapWorker(
                        worker,
                        unlocks.Contains(worker.Id),
                        reputationByProfileId.GetValueOrDefault(worker.Id)))
                    .ToList();

                return new ResponseDto<WorkerSearchResultDto>
                {
                    Data = new WorkerSearchResultDto
                    {
                        Data = summaries,
                        Workers = summaries,
                        Page = pageNumber,
                        PageNumber = pageNumber,
                        PageSize = pageSize,
                        Total = totalCount,
                        TotalCount = totalCount,
                        TotalPages = totalPages,
                        HasNextPage = pageNumber < totalPages,
                        HasPreviousPage = pageNumber > 1,
                    },
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while searching marketplace workers.");
                return new ResponseDto<WorkerSearchResultDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <summary>
        /// Returns a detailed preview of a single verified worker profile, including unlock status and pricing for the authenticated employer.
        /// </summary>
        /// <param name="workerProfileId">The ID of the worker profile to preview.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The employer-facing worker profile preview DTO.</returns>
        public async Task<ResponseDto<EmployerWorkerProfilePreviewDto>> GetPreview(int workerProfileId, CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null || currentUser.UserType != UserType.Employer)
                {
                    return new ResponseDto<EmployerWorkerProfilePreviewDto> { Validation = CustomValidation.Unauthorized };
                }

                var employerProfile = await this.GetCurrentEmployerProfile(currentUser.Id);
                if (employerProfile == null)
                {
                    return new ResponseDto<EmployerWorkerProfilePreviewDto> { Validation = CustomValidation.NotFound };
                }

                var access = employerService.EvaluateAccess(employerProfile);
                if (!access.CanBrowseWorkers)
                {
                    return new ResponseDto<EmployerWorkerProfilePreviewDto> { Validation = CustomValidation.Forbidden };
                }

                var individualAccess = await this.ValidateIndividualEmployerWorkerAccess(employerProfile);
                if (individualAccess != null)
                {
                    return new ResponseDto<EmployerWorkerProfilePreviewDto> { Validation = individualAccess };
                }

                var worker = await this.GetDiscoverableWorker(workerProfileId, asNoTracking: true);
                if (worker == null)
                {
                    return new ResponseDto<EmployerWorkerProfilePreviewDto> { Validation = CustomValidation.NotFound };
                }

                var unlock = await this.GetActiveUnlock(currentUser.Id, workerProfileId);
                var isUnlocked = unlock != null;
                var pricing = await this.GetUnlockPricing(worker);

                var activeEngagement = await unitOfWork.HireRequestRepository.GetAsync(
                    x => x.WorkerProfileId == workerProfileId && x.Status == HireRequestStatus.HiringStarted,
                    asNoTracking: true);

                var pendingHireRequest = await unitOfWork.HireRequestRepository.GetAsync(
                    x => x.WorkerProfileId == workerProfileId
                        && x.EmployerProfileId == employerProfile.Id
                        && (x.Status == HireRequestStatus.Submitted
                            || x.Status == HireRequestStatus.Accepted
                            || x.Status == HireRequestStatus.HiringStarted),
                    asNoTracking: true);
                var hasPendingHireRequest = pendingHireRequest != null;

                var hireCreditPool = await unitOfWork.HireCreditPoolRepository.GetActiveByEmployerIdAsync(employerProfile.Id, cancellationToken);
                var hasHireCredits = hireCreditPool != null;

                var preview = MapPreview(worker, isUnlocked, access, pricing, activeEngagement, hasHireCredits, reputation: null, hasPendingHireRequest: hasPendingHireRequest);
                preview.TrustScore = (await this.GetWorkerReputation(worker.Id))?.TrustScore ?? 0;

                return new ResponseDto<EmployerWorkerProfilePreviewDto>
                {
                    Data = preview,
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while loading worker profile preview {WorkerProfileId}.", workerProfileId);
                return new ResponseDto<EmployerWorkerProfilePreviewDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <summary>
        /// Unlocks a worker profile for the authenticated employer via the subscription-based access path (no credit deduction).
        /// </summary>
        /// <param name="workerProfileId">The ID of the worker profile to unlock.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The unlock result including the unlock timestamp.</returns>
        public async Task<ResponseDto<UnlockWorkerProfileResponseDto>> UnlockWorkerProfile(int workerProfileId, CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null || currentUser.UserType != UserType.Employer)
                {
                    return new ResponseDto<UnlockWorkerProfileResponseDto> { Validation = CustomValidation.Unauthorized };
                }

                var employerProfile = await this.GetCurrentEmployerProfile(currentUser.Id);
                if (employerProfile == null)
                {
                    return new ResponseDto<UnlockWorkerProfileResponseDto> { Validation = CustomValidation.NotFound };
                }

                var access = employerService.EvaluateAccess(employerProfile);
                if (!access.CanViewWorkerContactDetails)
                {
                    return new ResponseDto<UnlockWorkerProfileResponseDto> { Validation = CustomValidation.Forbidden };
                }

                var individualAccess = await this.ValidateIndividualEmployerWorkerAccess(employerProfile);
                if (individualAccess != null)
                {
                    return new ResponseDto<UnlockWorkerProfileResponseDto> { Validation = individualAccess };
                }

                var worker = await this.GetDiscoverableWorker(workerProfileId, asNoTracking: true);
                if (worker == null)
                {
                    return new ResponseDto<UnlockWorkerProfileResponseDto> { Validation = CustomValidation.NotFound };
                }

                var existing = await this.GetActiveUnlock(currentUser.Id, workerProfileId);
                if (existing != null)
                {
                    return new ResponseDto<UnlockWorkerProfileResponseDto>
                    {
                        Data = new UnlockWorkerProfileResponseDto
                        {
                            WorkerProfileId = workerProfileId.ToString(),
                            IsUnlocked = true,
                            UnlockedAt = existing.UnlockedAt,
                        },
                        Validation = CustomValidation.Successful,
                    };
                }

                var pricing = await this.GetUnlockPricing(worker);
                if (pricing == null)
                {
                    return new ResponseDto<UnlockWorkerProfileResponseDto> { Validation = CustomValidation.NotFound };
                }

                var now = DateTime.UtcNow;
                var unlock = new ProfileUnlockEntity
                {
                    ProfileId = worker.Id,
                    Profile = worker,
                    OccupationPricingId = pricing.Id,
                    OccupationPricing = pricing,
                    AmountPaid = 0,
                    UnlockedAt = now,
                    ExpiresAt = now.AddDays(30),
                    IsActive = true,
                    CreatedUser = currentUser.Id,
                    CreatedDate = now,
                };

                await unitOfWork.ProfileUnlockRepository.CreateAsync(unlock, 0, cancellationToken);
                await unitOfWork.Commit(cancellationToken);

                return new ResponseDto<UnlockWorkerProfileResponseDto>
                {
                    Data = new UnlockWorkerProfileResponseDto
                    {
                        WorkerProfileId = workerProfileId.ToString(),
                        IsUnlocked = true,
                        UnlockedAt = unlock.UnlockedAt,
                    },
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while unlocking worker profile {WorkerProfileId}.", workerProfileId);
                return new ResponseDto<UnlockWorkerProfileResponseDto> { Validation = CustomValidation.InternalServerError };
            }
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

        private static WorkerSummaryDto MapWorker(WorkerProfileEntity worker, bool isUnlocked, ReputationProfileEntity? reputation)
        {
            var primaryAddress = worker.Addresses.FirstOrDefault();
            var demandScores = worker.Occupations.SelectMany(occupation => occupation.DemandScores).Where(score => score.IsCurrent).ToList();
            var bestScore = demandScores.Count == 0 ? null : demandScores.MaxBy(score => score.FinalScore);
            var bestVerificationStatus = worker.Occupations
                .Select(occupation => occupation.VerificationStatus)
                .OrderByDescending(status => status == VerificationStatus.Approved)
                .ThenByDescending(status => status == VerificationStatus.UnderReview)
                .FirstOrDefault();
            var occupations = worker.Occupations.Select(occupation => occupation.Occupation.Name).Distinct().ToList();
            var fullName = $"{worker.FirstName} {worker.LastName}".Trim();

            return new WorkerSummaryDto
            {
                Id = worker.Id.ToString(),
                ProfileId = worker.Id,
                DisplayName = isUnlocked ? fullName : string.Empty,
                MaskedName = MaskName(worker.FirstName, worker.LastName),
                PrimaryOccupation = occupations.FirstOrDefault() ?? string.Empty,
                FirstName = isUnlocked ? worker.FirstName : string.Empty,
                LastName = isUnlocked ? worker.LastName : string.Empty,
                Email = string.Empty,
                PhoneNumber = string.Empty,
                City = primaryAddress?.City ?? string.Empty,
                Province = primaryAddress?.Province ?? string.Empty,
                YearsExperience = worker.YearsExperience,
                IsAvailable = worker.IsAvailable,
                WorkerStatus = worker.WorkerStatus,
                BestVerificationStatus = bestVerificationStatus,
                VerificationStatus = bestVerificationStatus == VerificationStatus.Approved ? "Verified" : bestVerificationStatus.ToString(),
                DemandScore = bestScore?.FinalScore ?? 0,
                TrustScore = reputation?.TrustScore ?? 0,
                SuggestedHourlyRate = bestScore?.SuggestedHourlyRate ?? 0,
                Occupations = occupations,
                CanViewPrivateData = isUnlocked,
                IsUnlocked = isUnlocked,
            };
        }

        private static EmployerWorkerProfilePreviewDto MapPreview(
            WorkerProfileEntity worker,
            bool isUnlocked,
            EmployerAccessResponseDto access,
            OccupationPricingEntity? pricing,
            HireRequestEntity? activeEngagement = null,
            bool hasHireCredits = true,
            ReputationProfileEntity? reputation = null,
            bool hasPendingHireRequest = false)
        {
            var summary = MapWorker(worker, isUnlocked, reputation);
            var email = worker.User.Email ?? string.Empty;
            var phone = worker.User.PhoneNumber ?? string.Empty;
            var location = string.Join(", ", new[] { summary.City, summary.Province }.Where(value => !string.IsNullOrWhiteSpace(value)));

            WorkerCurrentEngagementDto? currentEngagement = null;
            if (activeEngagement != null)
            {
                currentEngagement = new WorkerCurrentEngagementDto
                {
                    Role = activeEngagement.Role,
                    BudgetRate = activeEngagement.BudgetRate ?? activeEngagement.OfferedHourlyRate,
                    BudgetTypeName = activeEngagement.BudgetTypeName,
                    EndDate = activeEngagement.ProposedEndDate,
                };
            }

            return new EmployerWorkerProfilePreviewDto
            {
                Id = summary.Id,
                DisplayName = summary.DisplayName,
                MaskedName = summary.MaskedName,
                PrimaryOccupation = summary.PrimaryOccupation,
                Occupations = summary.Occupations,
                City = summary.City,
                Province = summary.Province,
                Location = location,
                VerificationStatus = summary.VerificationStatus,
                YearsExperience = summary.YearsExperience,
                IsAvailable = summary.IsAvailable,
                AvailabilityLabel = summary.IsAvailable ? "Available for work" : "Not currently available",
                DemandScore = summary.DemandScore,
                TrustScore = summary.TrustScore,
                IsUnlocked = isUnlocked,
                Email = isUnlocked ? email : null,
                Phone = isUnlocked ? phone : null,
                MaskedEmail = isUnlocked ? MaskEmail(email) : "Hidden until unlock",
                MaskedPhone = isUnlocked ? MaskPhone(phone) : "Hidden until unlock",
                CanUnlock = !isUnlocked && access.CanBrowseWorkers && pricing != null,
                UnlockReason = ResolveUnlockReason(isUnlocked, access),
                UnlockPrice = pricing?.ProfileUnlockFee ?? 0,
                UnlockCurrency = "ZAR",
                CanSendHireRequest = isUnlocked && access.CanBrowseWorkers && summary.IsAvailable && hasHireCredits && !hasPendingHireRequest,
                HasHireCredits = hasHireCredits,
                HasPendingHireRequest = hasPendingHireRequest,
                Summary = CreatePreviewSummary(summary),
                IsCurrentlyEmployed = activeEngagement != null,
                CurrentEngagement = currentEngagement,
            };
        }

        private static string MaskName(string firstName, string lastName)
        {
            return $"{MaskPart(firstName)} {MaskPart(lastName)}".Trim();
        }

        private static string MaskPart(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? string.Empty : $"{value.Trim()[0]}***";
        }

        private static string MaskEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            {
                return "Hidden until unlock";
            }

            var parts = email.Split('@', 2);
            return $"{parts[0][0]}***@{parts[1]}";
        }

        private static string MaskPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone) || phone.Length < 6)
            {
                return "Hidden until unlock";
            }

            var prefixLength = phone.StartsWith("+") && phone.Length >= 3 ? 3 : Math.Min(2, phone.Length);
            var suffixLength = Math.Min(4, phone.Length - prefixLength);
            return $"{phone[..prefixLength]}******{phone[^suffixLength..]}";
        }

        private static string? ResolveUnlockReason(bool isUnlocked, EmployerAccessResponseDto access)
        {
            if (isUnlocked)
            {
                return null;
            }

            return access.CanBrowseWorkers
                ? "Unlock this profile to view private contact details."
                : "Complete your profile to access worker details.";
        }

        private static string CreatePreviewSummary(WorkerSummaryDto worker)
        {
            var verification = worker.VerificationStatus == "Verified" ? "Verified" : worker.VerificationStatus;
            var occupation = string.IsNullOrWhiteSpace(worker.PrimaryOccupation) ? "worker" : worker.PrimaryOccupation.ToLowerInvariant();
            return $"{verification} {occupation} with {worker.YearsExperience} years of experience.";
        }

        private static bool TryResolveVerificationStatus(string value, out VerificationStatus status)
        {
            if (Enum.TryParse(value, ignoreCase: true, out status))
            {
                return true;
            }

            if (string.Equals(value, "verified", StringComparison.OrdinalIgnoreCase))
            {
                status = VerificationStatus.Approved;
                return true;
            }

            return false;
        }

        private async Task<EmployerProfileEntity?> GetCurrentEmployerProfile(string userId)
        {
            return await unitOfWork.EmployerProfileRepository.GetAsync(
                x => x.UserId == userId,
                include: x => x.Include(profile => profile.Subscriptions)
                               .Include(profile => profile.EmployerSubscriptions),
                asNoTracking: true);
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
                return Forbidden("Complete payment or activate your subscription before viewing workers.", "setup_subscription");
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
                    : Forbidden("Complete individual identity verification before viewing workers.", "complete_individual_identity_verification");
        }

        private async Task<WorkerProfileEntity?> GetDiscoverableWorker(int workerProfileId, bool asNoTracking)
        {
            return await unitOfWork.ProfileRepository.GetAsync(
                profile => profile.Id == workerProfileId && profile.IsVisible && profile.WorkerStatus == WorkerStatus.Verified,
                include: query => query
                    .Include(profile => profile.User)
                    .Include(profile => profile.Addresses)
                    .Include(profile => profile.Occupations)
                        .ThenInclude(profileOccupation => profileOccupation.Occupation)
                    .Include(profile => profile.Occupations)
                        .ThenInclude(profileOccupation => profileOccupation.DemandScores),
                asNoTracking: asNoTracking,
                asSplitQuery: true);
        }

        private async Task<ValidationMessage?> NormalizeRequest(WorkerSearchRequestDto request)
        {
            if (request.ProvinceId.HasValue)
            {
                var province = await unitOfWork.ProvinceRepository.GetAsync(x => x.Id == request.ProvinceId.Value && x.IsActive, asNoTracking: true);
                if (province == null)
                {
                    return CustomValidation.BadRequest;
                }

                request.Province = province.Name;
            }

            VerificationStatus? resolvedStatus = null;
            if (!string.IsNullOrWhiteSpace(request.VerificationStatus) && TryResolveVerificationStatus(request.VerificationStatus, out var status))
            {
                resolvedStatus = status;
            }
            else if (!string.IsNullOrWhiteSpace(request.VerificationStatus))
            {
                return CustomValidation.BadRequest;
            }

            if (!request.VerificationStatusFilter.HasValue && resolvedStatus.HasValue)
            {
                request.VerificationStatusFilter = resolvedStatus;
            }

            if (request.MinExperience.HasValue && !request.MinYearsExperience.HasValue)
            {
                request.MinYearsExperience = request.MinExperience;
            }

            if (request.MaxExperience.HasValue && !request.MaxYearsExperience.HasValue)
            {
                request.MaxYearsExperience = request.MaxExperience;
            }

            return null;
        }

        private async Task<HashSet<int>> GetActiveUnlocks(string employerUserId, IReadOnlyCollection<int> workerProfileIds)
        {
            if (workerProfileIds.Count == 0)
            {
                return [];
            }

            var now = DateTime.UtcNow;
            var unlocks = await unitOfWork.ProfileUnlockRepository.GetAllAsync(
                unlock => unlock.CreatedUser == employerUserId && unlock.IsActive && unlock.ExpiresAt > now && workerProfileIds.Contains(unlock.ProfileId),
                asNoTracking: true);

            return unlocks.Select(unlock => unlock.ProfileId).ToHashSet();
        }

        private async Task<ProfileUnlockEntity?> GetActiveUnlock(string employerUserId, int workerProfileId)
        {
            var unlocks = await unitOfWork.ProfileUnlockRepository.GetAllAsync(
                unlock => unlock.CreatedUser == employerUserId && unlock.IsActive && unlock.ProfileId == workerProfileId && unlock.ExpiresAt > DateTime.UtcNow,
                asNoTracking: true);

            return unlocks.OrderByDescending(unlock => unlock.ExpiresAt).FirstOrDefault();
        }

        private async Task<OccupationPricingEntity?> GetUnlockPricing(WorkerProfileEntity worker)
        {
            var occupationId = worker.Occupations
                .OrderByDescending(occupation => occupation.DemandScores.Where(score => score.IsCurrent).Max(score => (decimal?)score.FinalScore) ?? 0)
                .Select(occupation => occupation.OccupationId)
                .FirstOrDefault();

            return occupationId == 0
                ? null
                : await unitOfWork.OccupationPricingRequirementRepository.GetAsync(
                    pricing => pricing.Occupation.Id == occupationId,
                    include: query => query.Include(pricing => pricing.Occupation));
        }

        private async Task<Dictionary<int, ReputationProfileEntity>> GetWorkerReputationByProfileId(IReadOnlyCollection<int> workerProfileIds)
        {
            if (workerProfileIds.Count == 0)
            {
                return [];
            }

            var reputations = await unitOfWork.ReputationProfileRepository.GetAllAsync(
                reputation => reputation.ProfileId.HasValue &&
                    workerProfileIds.Contains(reputation.ProfileId.Value) &&
                    reputation.ProfileType == ReputationProfileType.Worker,
                asNoTracking: true);

            return reputations
                .GroupBy(reputation => reputation.ProfileId!.Value)
                .ToDictionary(group => group.Key, group => group.OrderByDescending(reputation => reputation.LastCalculatedDate).First());
        }

        private async Task<ReputationProfileEntity?> GetWorkerReputation(int workerProfileId)
        {
            return await unitOfWork.ReputationProfileRepository.GetAsync(
                reputation => reputation.ProfileId == workerProfileId && reputation.ProfileType == ReputationProfileType.Worker,
                asNoTracking: true);
        }
    }
}
