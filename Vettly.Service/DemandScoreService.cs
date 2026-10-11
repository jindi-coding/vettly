// <copyright file="DemandScoreService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using System.Text.Json;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using Vettly.Dto;
    using Vettly.Dto.Configuration;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Calculates, persists, and audits worker demand scores used by marketplace ranking.
    /// </summary>
    internal class DemandScoreService(
        ILogger<DemandScoreService> logger,
        IUnitOfWork unitOfWork,
        IEnumerable<IDemandScoreRule> rules,
        IOptions<AppSettings> options,
        IReputationScoreService reputationScoreService) : IDemandScoreService
    {
        private const string SystemUser = "demand-score-engine";

        /// <summary>Demand score rules ordered by their <see cref="IDemandScoreRule.Order"/> value.</summary>
        private readonly List<IDemandScoreRule> orderedRules = rules.OrderBy(rule => rule.Order).ToList();

        /// <summary>Demand scoring configuration loaded from application settings.</summary>
        private readonly DemandScoring settings = options.Value.DemandScoring;

        /// <inheritdoc/>
        public async Task<ResponseDto<AdminDemandScoreRecalculationResultDto>> RecalculateProfileOccupationAsync(int profileOccupationId, CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null || currentUser.UserType != UserType.Admin)
                {
                    return new ResponseDto<AdminDemandScoreRecalculationResultDto> { Validation = CustomValidation.Forbidden };
                }

                var result = await this.RecalculateOneAsync(profileOccupationId, currentUser.Email ?? currentUser.Id, "Admin recalculation", cancellationToken);
                if (result == null)
                {
                    return new ResponseDto<AdminDemandScoreRecalculationResultDto> { Validation = CustomValidation.NotFound };
                }

                await unitOfWork.Commit(cancellationToken);
                return new ResponseDto<AdminDemandScoreRecalculationResultDto>
                {
                    Data = MapRecalculationResult(result, "Completed", "Demand score recalculated."),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while recalculating demand score for profile occupation {ProfileOccupationId}.", profileOccupationId);
                return new ResponseDto<AdminDemandScoreRecalculationResultDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<AdminDemandScoreRecalculationResultDto>> RecalculateWorkerProfileAsync(int profileId, CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null || currentUser.UserType != UserType.Admin)
                {
                    return new ResponseDto<AdminDemandScoreRecalculationResultDto> { Validation = CustomValidation.Forbidden };
                }

                var occupations = await unitOfWork.ProfileOccupationRepository.GetAllAsync(
                    x => x.ProfileId == profileId,
                    asNoTracking: true);

                if (occupations.Count == 0)
                {
                    return new ResponseDto<AdminDemandScoreRecalculationResultDto> { Validation = CustomValidation.NotFound };
                }

                var results = new List<RecalculatedDemandScore>();
                foreach (var occupation in occupations)
                {
                    var result = await this.RecalculateOneAsync(occupation.Id, currentUser.Email ?? currentUser.Id, "Admin profile recalculation", cancellationToken);
                    if (result != null)
                    {
                        results.Add(result);
                    }
                }

                await unitOfWork.Commit(cancellationToken);
                return new ResponseDto<AdminDemandScoreRecalculationResultDto>
                {
                    Data = MapProfileRecalculationResult(profileId, results, "Completed", "Profile demand scores recalculated."),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while recalculating demand scores for profile {ProfileId}.", profileId);
                return new ResponseDto<AdminDemandScoreRecalculationResultDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<AdminDemandScoreRecalculationResultDto>> RecalculateAsync(DemandScoreRecalculationRequestDto request, CancellationToken cancellationToken = default)
        {
            if (request.ProfileOccupationId.HasValue)
            {
                return await this.RecalculateProfileOccupationAsync(request.ProfileOccupationId.Value, cancellationToken);
            }

            if (request.ProfileId.HasValue)
            {
                return await this.RecalculateWorkerProfileAsync(request.ProfileId.Value, cancellationToken);
            }

            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();
                if (currentUser == null || currentUser.UserType != UserType.Admin)
                {
                    return new ResponseDto<AdminDemandScoreRecalculationResultDto> { Validation = CustomValidation.Forbidden };
                }

                await unitOfWork.AdminAuditLogRepository.CreateAsync(
                    new AdminAuditLogEntity
                    {
                        AdminUserId = currentUser.Id,
                        Action = "GlobalDemandScoreRecalculationQueued",
                        TargetType = "DemandScore",
                        TargetId = "global",
                        Notes = "Global demand score recalculation queued.",
                        CreatedUser = currentUser.Id,
                        CreatedDate = DateTime.UtcNow,
                        IsActive = true,
                    },
                    0,
                    cancellationToken);

                await unitOfWork.Commit(cancellationToken);
                return new ResponseDto<AdminDemandScoreRecalculationResultDto>
                {
                    Data = new AdminDemandScoreRecalculationResultDto
                    {
                        Id = 1,
                        Score = 0,
                        PreviousScore = 0,
                        Status = "Queued",
                        RecalculatedAt = DateTime.UtcNow,
                        Message = "Global demand score recalculation queued.",
                    },
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while recalculating demand scores.");
                return new ResponseDto<AdminDemandScoreRecalculationResultDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<List<AdminDemandScoreHistoryDto>>> GetHistoryAsync(int profileOccupationId, CancellationToken cancellationToken = default)
        {
            try
            {
                var profileOccupation = await unitOfWork.ProfileOccupationRepository.GetAsync(x => x.Id == profileOccupationId, asNoTracking: true);
                if (profileOccupation == null)
                {
                    return new ResponseDto<List<AdminDemandScoreHistoryDto>> { Validation = CustomValidation.NotFound };
                }

                var history = await unitOfWork.DemandScoreHistoryRepository.GetAllAsync(
                    x => x.ProfileOccupationId == profileOccupationId,
                    include: x => x.Include(item => item.ProfileOccupation).ThenInclude(item => item.Occupation),
                    asNoTracking: true);

                var response = history
                    .OrderByDescending(item => item.CalculatedAt)
                    .Select(MapHistory)
                    .ToList();

                return new ResponseDto<List<AdminDemandScoreHistoryDto>> { Data = response, Validation = CustomValidation.Successful };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while reading demand score history for profile occupation {ProfileOccupationId}.", profileOccupationId);
                return new ResponseDto<List<AdminDemandScoreHistoryDto>> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public async Task<ResponseDto<DemandScoreSearchResponseDto>> SearchAsync(DemandScoreSearchRequestDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var page = Math.Max(request.Page, 1);
                var pageSize = Math.Clamp(request.PageSize, 1, 50);
                var search = request.Search.Trim().ToLowerInvariant();
                var hasNumericSearch = int.TryParse(search, out var numericSearch);

                var profileOccupations = await unitOfWork.ProfileOccupationRepository.GetAllAsync(
                    x => string.IsNullOrWhiteSpace(search) ||
                         x.Profile.FirstName.ToLower().Contains(search) ||
                         x.Profile.LastName.ToLower().Contains(search) ||
                         x.Profile.User.Email!.ToLower().Contains(search) ||
                         x.Occupation.Name.ToLower().Contains(search) ||
                         (hasNumericSearch && (x.ProfileId == numericSearch || x.Id == numericSearch)),
                    include: x => x.Include(item => item.Profile)
                        .ThenInclude(profile => profile.User)
                        .Include(item => item.Occupation)
                        .Include(item => item.DemandScores),
                    asNoTracking: true,
                    asSplitQuery: true);

                var profileOccupationIds = profileOccupations.Select(item => item.Id).ToList();
                var latestHistoryByProfileOccupationId = new Dictionary<int, DemandScoreHistoryEntity>();

                if (profileOccupationIds.Count > 0)
                {
                    var histories = await unitOfWork.DemandScoreHistoryRepository.GetAllAsync(
                        x => profileOccupationIds.Contains(x.ProfileOccupationId),
                        asNoTracking: true);

                    latestHistoryByProfileOccupationId = histories
                        .GroupBy(item => item.ProfileOccupationId)
                        .ToDictionary(
                            group => group.Key,
                            group => group.OrderByDescending(item => item.CalculatedAt).First());
                }

                var profileResults = profileOccupations
                    .GroupBy(item => item.ProfileId)
                    .Select(group => MapSearchItem(group.ToList(), latestHistoryByProfileOccupationId))
                    .ToList();

                var ordered = profileResults
                    .OrderByDescending(item => item.LastCalculatedAt.HasValue)
                    .ThenByDescending(item => item.LastCalculatedAt)
                    .ThenBy(item => item.WorkerName)
                    .ToList();

                var data = ordered
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                return new ResponseDto<DemandScoreSearchResponseDto>
                {
                    Data = new DemandScoreSearchResponseDto
                    {
                        Data = data,
                        Page = page,
                        PageSize = pageSize,
                        Total = ordered.Count,
                    },
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while searching demand scores.");
                return new ResponseDto<DemandScoreSearchResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <inheritdoc/>
        public Task<ResponseDto<AdminDemandScoreRecalculationResultDto>> RecalculateAllVisibleWorkersAsync(CancellationToken cancellationToken = default)
            => this.RecalculateAsync(new DemandScoreRecalculationRequestDto { RecalculateAllVisibleWorkers = true }, cancellationToken);

        /// <inheritdoc/>
        public async Task<int> RecalculateAllAsync(CancellationToken cancellationToken = default)
        {
            var profileOccupations = await unitOfWork.ProfileOccupationRepository.GetAllAsync(
                x => x.IsActive,
                asNoTracking: false);

            var recalculated = 0;
            foreach (var profileOccupation in profileOccupations)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    break;
                }

                try
                {
                    var result = await this.RecalculateOneAsync(profileOccupation.Id, SystemUser, "Scheduled recalculation", cancellationToken);
                    if (result != null)
                    {
                        recalculated++;
                    }
                }
                catch (Exception exception)
                {
                    logger.LogError(exception, "Scheduled demand score recalculation failed for profile occupation {ProfileOccupationId}.", profileOccupation.Id);
                }
            }

            await unitOfWork.Commit(cancellationToken);
            return recalculated;
        }

        private static decimal GetAdditive(IEnumerable<DemandScoreRuleContributionDto> contributions, string ruleName)
        {
            return contributions.FirstOrDefault(contribution => contribution.RuleName == ruleName)?.AdditiveScore ?? 0m;
        }

        private static decimal GetMultiplier(IEnumerable<DemandScoreRuleContributionDto> contributions, string ruleName)
        {
            return contributions.FirstOrDefault(contribution => contribution.RuleName == ruleName)?.Multiplier ?? 1m;
        }

        private static DemandScoreResponseDto MapScore(
            DemandScoreEntity score,
            ProfileOccupationEntity profileOccupation,
            List<DemandScoreRuleContributionDto> contributions)
        {
            return new DemandScoreResponseDto
            {
                DemandScoreId = score.Id,
                ProfileOccupationId = profileOccupation.Id,
                ProfileId = profileOccupation.ProfileId,
                OccupationId = profileOccupation.OccupationId,
                OccupationName = profileOccupation.Occupation.Name,
                BaseScore = score.BaseScore,
                ProfileCompletenessBonus = score.ProfileCompletenessBonus,
                VerificationBonus = score.VerificationBonus,
                ExperienceMultiplier = score.ExperienceMultiplier,
                ViewCountMultiplier = score.ViewCountMultiplier,
                LocationDemandMultiplier = score.LocationDemandMultiplier,
                ActiveRequestMultiplier = score.ActiveRequestMultiplier,
                FinalScore = score.FinalScore,
                SuggestedHourlyRate = score.SuggestedHourlyRate,
                CalculationVersion = score.CalculationVersion,
                LastCalculated = score.LastCalculated,
                Contributions = contributions,
            };
        }

        private static AdminDemandScoreHistoryDto MapHistory(DemandScoreHistoryEntity history)
        {
            return new AdminDemandScoreHistoryDto
            {
                Id = history.Id,
                ProfileOccupationId = history.ProfileOccupationId,
                Score = history.FinalScore,
                PreviousScore = history.PreviousScore,
                Reason = history.Reason,
                CalculatedAt = history.CalculatedAt,
                CalculatedBy = history.CalculatedBy,
            };
        }

        private static AdminDemandScoreRecalculationResultDto MapRecalculationResult(RecalculatedDemandScore result, string status, string message)
        {
            return new AdminDemandScoreRecalculationResultDto
            {
                Id = result.Score.Id,
                ProfileId = result.ProfileOccupation.ProfileId,
                ProfileOccupationId = result.ProfileOccupation.Id,
                Score = result.Score.FinalScore,
                PreviousScore = result.PreviousScore,
                Status = status,
                RecalculatedAt = result.Score.LastCalculated,
                Message = message,
            };
        }

        private static AdminDemandScoreRecalculationResultDto MapProfileRecalculationResult(
            int profileId,
            List<RecalculatedDemandScore> results,
            string status,
            string message)
        {
            return new AdminDemandScoreRecalculationResultDto
            {
                Id = profileId,
                ProfileId = profileId,
                Score = results.Count == 0 ? 0 : Math.Round(results.Average(result => result.Score.FinalScore), 2),
                PreviousScore = results.Count == 0 ? 0 : Math.Round(results.Average(result => result.PreviousScore), 2),
                Status = status,
                RecalculatedAt = results.Count == 0 ? DateTime.UtcNow : results.Max(result => result.Score.LastCalculated),
                Message = message,
            };
        }

        private static DemandScoreSearchItemDto MapSearchItem(
            List<ProfileOccupationEntity> profileOccupations,
            IReadOnlyDictionary<int, DemandScoreHistoryEntity> latestHistoryByProfileOccupationId)
        {
            var profile = profileOccupations[0].Profile;
            var occupations = profileOccupations
                .Select(item =>
                {
                    latestHistoryByProfileOccupationId.TryGetValue(item.Id, out var latestHistory);
                    return MapOccupationSearchItem(item, latestHistory);
                })
                .OrderByDescending(item => item.LastCalculatedAt.HasValue)
                .ThenByDescending(item => item.LastCalculatedAt)
                .ThenBy(item => item.OccupationName)
                .ToList();

            return new DemandScoreSearchItemDto
            {
                ProfileId = profile.Id,
                WorkerName = $"{profile.FirstName} {profile.LastName}".Trim(),
                WorkerEmail = profile.User.Email ?? string.Empty,
                ProfileDemandScore = occupations.Count == 0 ? 0 : Math.Round(occupations.Average(item => item.CurrentScore), 2),
                LastCalculatedAt = occupations
                    .Where(item => item.LastCalculatedAt.HasValue)
                    .Select(item => item.LastCalculatedAt)
                    .OrderByDescending(item => item)
                    .FirstOrDefault(),
                Occupations = occupations,
            };
        }

        private static DemandScoreOccupationSearchItemDto MapOccupationSearchItem(ProfileOccupationEntity profileOccupation, DemandScoreHistoryEntity? latestHistory)
        {
            var currentScore = profileOccupation.DemandScores
                .Where(score => score.IsCurrent)
                .OrderByDescending(score => score.LastCalculated)
                .FirstOrDefault();
            var hasScore = currentScore != null || latestHistory != null;

            return new DemandScoreOccupationSearchItemDto
            {
                ProfileOccupationId = profileOccupation.Id,
                OccupationName = profileOccupation.Occupation.Name,
                CurrentScore = currentScore?.FinalScore ?? latestHistory?.FinalScore ?? 0,
                PreviousScore = latestHistory?.PreviousScore,
                Status = hasScore ? "Current" : "NotCalculated",
                LastCalculatedAt = currentScore?.LastCalculated ?? latestHistory?.CalculatedAt,
            };
        }

        private async Task<RecalculatedDemandScore?> RecalculateOneAsync(int profileOccupationId, string calculatedBy, string reason, CancellationToken cancellationToken)
        {
            var profileOccupation = await unitOfWork.ProfileOccupationRepository.GetAsync(
                x => x.Id == profileOccupationId,
                include: x => x.Include(item => item.Profile)
                    .ThenInclude(profile => profile.Addresses)
                    .Include(item => item.Profile)
                    .ThenInclude(profile => profile.Documents)
                    .Include(item => item.Occupation)
                    .Include(item => item.DemandScores),
                asSplitQuery: true);

            if (profileOccupation == null)
            {
                return null;
            }

            var calculatedAt = DateTime.UtcNow;
            var context = new DemandScoreCalculationContext
            {
                ProfileOccupation = profileOccupation,
                Settings = this.settings,
                CalculatedAt = calculatedAt,
                RecentProfileViews = await this.CountRecentProfileViews(profileOccupation.ProfileId),
                RecentLocationUnlocks = await this.CountRecentLocationDemand(profileOccupation),
                ActiveRequestCount = await this.CountActiveRequests(profileOccupation),
                WorkerReputationScore = await reputationScoreService.GetWorkerReputationScoreAsync(profileOccupation.ProfileId, cancellationToken),
            };

            var contributions = this.orderedRules.Select(rule => rule.Calculate(context)).ToList();
            var additiveScore = this.settings.BaseScore + contributions.Sum(contribution => contribution.AdditiveScore);
            var multiplier = contributions.Aggregate(1m, (current, contribution) => current * contribution.Multiplier);
            var finalScore = Math.Round(Math.Clamp(additiveScore * multiplier, 0m, this.settings.MaxFinalScore), 2);
            var suggestedHourlyRate = Math.Round(this.settings.DefaultSuggestedHourlyRate + (finalScore * this.settings.ScoreToHourlyRateMultiplier), 2);
            var ruleJson = JsonSerializer.Serialize(contributions);
            var previousScore = profileOccupation.DemandScores
                .Where(score => score.IsCurrent)
                .OrderByDescending(score => score.LastCalculated)
                .Select(score => score.FinalScore)
                .FirstOrDefault();

            foreach (var existing in profileOccupation.DemandScores.Where(score => score.IsCurrent))
            {
                existing.IsCurrent = false;
                existing.UpdatedUser = SystemUser;
                await unitOfWork.DemandScoreRepository.CreateAsync(existing, existing.Id, cancellationToken);
            }

            var score = new DemandScoreEntity
            {
                ProfileOccupationId = profileOccupation.Id,
                ProfileOccupation = profileOccupation,
                BaseScore = this.settings.BaseScore,
                ProfileCompletenessBonus = GetAdditive(contributions, "ProfileCompleteness"),
                ExperienceMultiplier = GetMultiplier(contributions, "Experience"),
                VerificationBonus = GetAdditive(contributions, "Verification"),
                ViewCountMultiplier = GetMultiplier(contributions, "ProfileViews"),
                LocationDemandMultiplier = GetMultiplier(contributions, "LocationDemand"),
                ActiveRequestMultiplier = GetMultiplier(contributions, "ActiveRequests"),
                FinalScore = finalScore,
                SuggestedHourlyRate = suggestedHourlyRate,
                IsCurrent = true,
                CalculationVersion = this.settings.CalculationVersion,
                RuleBreakdownJson = ruleJson,
                LastCalculated = calculatedAt,
                CreatedUser = SystemUser,
                CreatedDate = calculatedAt,
            };

            await unitOfWork.DemandScoreRepository.CreateAsync(score, 0, cancellationToken);

            var history = new DemandScoreHistoryEntity
            {
                DemandScore = score,
                ProfileOccupationId = profileOccupation.Id,
                ProfileOccupation = profileOccupation,
                ProfileId = profileOccupation.ProfileId,
                BaseScore = score.BaseScore,
                ProfileCompletenessBonus = score.ProfileCompletenessBonus,
                ExperienceMultiplier = score.ExperienceMultiplier,
                VerificationBonus = score.VerificationBonus,
                ViewCountMultiplier = score.ViewCountMultiplier,
                LocationDemandMultiplier = score.LocationDemandMultiplier,
                ActiveRequestMultiplier = score.ActiveRequestMultiplier,
                FinalScore = score.FinalScore,
                PreviousScore = previousScore,
                SuggestedHourlyRate = score.SuggestedHourlyRate,
                CalculationVersion = score.CalculationVersion,
                RuleBreakdownJson = score.RuleBreakdownJson,
                CalculatedAt = calculatedAt,
                Reason = reason,
                CalculatedBy = calculatedBy,
                CreatedUser = calculatedBy,
                CreatedDate = calculatedAt,
            };

            await unitOfWork.DemandScoreHistoryRepository.CreateAsync(history, 0, cancellationToken);
            return new RecalculatedDemandScore(score, profileOccupation, contributions, previousScore);
        }

        private async Task<int> CountRecentProfileViews(int profileId)
        {
            var since = DateTime.UtcNow.AddDays(-Math.Max(1, this.settings.ProfileViewWindowDays));
            var views = await unitOfWork.ProfileViewRepository.GetAllAsync(
                x => x.ProfileId == profileId && x.ViewedAt >= since,
                asNoTracking: true);

            return views.Count;
        }

        private async Task<int> CountRecentLocationDemand(ProfileOccupationEntity profileOccupation)
        {
            var address = profileOccupation.Profile.Addresses.FirstOrDefault();
            if (address == null)
            {
                return 0;
            }

            var since = DateTime.UtcNow.AddDays(-Math.Max(1, this.settings.LocationDemandWindowDays));
            var unlocks = await unitOfWork.ProfileUnlockRepository.GetAllAsync(
                x => x.UnlockedAt >= since && x.OccupationPricing.Occupation.Id == profileOccupation.OccupationId,
                include: x => x.Include(item => item.Profile).ThenInclude(profile => profile.Addresses)
                    .Include(item => item.OccupationPricing).ThenInclude(pricing => pricing.Occupation),
                asNoTracking: true,
                asSplitQuery: true);

            return unlocks.Count(unlock =>
                unlock.Profile.Addresses.Any(unlockAddress =>
                    string.Equals(unlockAddress.Province, address.Province, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(unlockAddress.City, address.City, StringComparison.OrdinalIgnoreCase)));
        }

        private async Task<int> CountActiveRequests(ProfileOccupationEntity profileOccupation)
        {
            var requests = await unitOfWork.HireRequestRepository.GetAllAsync(
                x => x.WorkerProfileId == profileOccupation.ProfileId &&
                     (!x.ProfileOccupationId.HasValue || x.ProfileOccupationId == profileOccupation.Id) &&
                     (x.Status == HireRequestStatus.Submitted || x.Status == HireRequestStatus.Accepted),
                asNoTracking: true);

            return requests.Count;
        }

        /// <summary>Bundles the outputs of a single demand score calculation for use within this service.</summary>
        /// <param name="Score">The persisted demand score entity.</param>
        /// <param name="ProfileOccupation">The profile occupation the score belongs to.</param>
        /// <param name="Contributions">Individual rule contribution details.</param>
        /// <param name="PreviousScore">The final score from the previous calculation cycle.</param>
        private sealed record RecalculatedDemandScore(
            DemandScoreEntity Score,
            ProfileOccupationEntity ProfileOccupation,
            List<DemandScoreRuleContributionDto> Contributions,
            decimal PreviousScore);
    }
}
