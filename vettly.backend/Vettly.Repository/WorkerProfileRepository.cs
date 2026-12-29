// <copyright file="WorkerProfileRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository
{
    using Microsoft.EntityFrameworkCore;
    using Vettly.Data.Context;
    using Vettly.Dto.Requests;
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Repositories;
    using Vettly.Repository.Common;

    /// <summary>
    /// EF Core repository implementation for worker profiles, providing marketplace search
    /// with filtering and sorting capabilities.
    /// </summary>
    internal class WorkerProfileRepository(VettlyContext context) : RepositoryBase<WorkerProfileEntity>(context), IWorkerProfileRepository
    {
        /// <summary>
        /// Searches the worker marketplace by applying filters and sort order defined in
        /// <paramref name="request"/>, and returns a paged result together with the total
        /// matched count.
        /// </summary>
        /// <param name="request">The search parameters including filters, sort, and paging options.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>
        /// A tuple containing the paged list of matching worker profiles and the total number of
        /// records that satisfy the filter criteria.
        /// </returns>
        public async Task<(List<WorkerProfileEntity> Workers, int TotalCount)> SearchMarketplaceAsync(WorkerSearchRequestDto request, CancellationToken cancellationToken = default)
        {
            var pageNumber = Math.Max(1, request.Page > 0 ? request.Page : request.PageNumber);
            var pageSize = Math.Clamp(request.PageSize, 1, 50);
            var query = ApplyFilters(this.TableSet.AsNoTracking(), request);
            var totalCount = await query.CountAsync(cancellationToken);

            query = this.ApplySort(query, request);

            var workers = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Include(profile => profile.User)
                .Include(profile => profile.Addresses)
                .Include(profile => profile.Occupations)
                    .ThenInclude(profileOccupation => profileOccupation.Occupation)
                .Include(profile => profile.Occupations)
                    .ThenInclude(profileOccupation => profileOccupation.DemandScores)
                .AsSplitQuery()
                .ToListAsync(cancellationToken);

            return (workers, totalCount);
        }

        /// <summary>
        /// Applies all filter criteria from <paramref name="request"/> to the provided
        /// <paramref name="query"/> and returns the filtered queryable.
        /// </summary>
        /// <param name="query">The base queryable to filter.</param>
        /// <param name="request">The search request containing filter values.</param>
        /// <returns>The filtered queryable.</returns>
        private static IQueryable<WorkerProfileEntity> ApplyFilters(IQueryable<WorkerProfileEntity> query, WorkerSearchRequestDto request)
        {
            query = query.Where(profile => profile.IsVisible && profile.WorkerStatus == WorkerStatus.Verified);

            if (request.OccupationId.HasValue)
            {
                query = query.Where(profile => profile.Occupations.Any(occupation => occupation.OccupationId == request.OccupationId.Value));
            }

            if (!string.IsNullOrWhiteSpace(request.OccupationCode))
            {
                var occupationCode = request.OccupationCode.Trim();
                query = query.Where(profile => profile.Occupations.Any(occupation => occupation.Occupation.Code == occupationCode));
            }

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                query = query.Where(profile =>
                    profile.Occupations.Any(occupation => occupation.Occupation.Name.Contains(search) || occupation.Occupation.Code.Contains(search)) ||
                    profile.Addresses.Any(address => address.City.Contains(search) || address.Province.Contains(search)) ||
                    profile.FirstName.Contains(search) ||
                    profile.LastName.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(request.Province))
            {
                var province = request.Province.Trim();
                query = query.Where(profile => profile.Addresses.Any(address => address.Province.Contains(province)));
            }

            if (!string.IsNullOrWhiteSpace(request.City))
            {
                var city = request.City.Trim();
                query = query.Where(profile => profile.Addresses.Any(address => address.City.Contains(city)));
            }

            if (request.VerificationStatusFilter.HasValue)
            {
                query = query.Where(profile => profile.Occupations.Any(occupation => occupation.VerificationStatus == request.VerificationStatusFilter.Value));
            }

            var minExperience = request.MinExperience ?? request.MinYearsExperience;
            var maxExperience = request.MaxExperience ?? request.MaxYearsExperience;

            if (minExperience.HasValue)
            {
                query = query.Where(profile => profile.YearsExperience >= minExperience.Value);
            }

            if (maxExperience.HasValue)
            {
                query = query.Where(profile => profile.YearsExperience <= maxExperience.Value);
            }

            if (request.IsAvailable.HasValue)
            {
                query = query.Where(profile => profile.IsAvailable == request.IsAvailable.Value);
            }

            if (request.MinDemandScore.HasValue)
            {
                query = query.Where(profile => profile.Occupations.SelectMany(occupation => occupation.DemandScores).Any(score => score.IsCurrent && score.FinalScore >= request.MinDemandScore.Value));
            }

            if (request.MaxDemandScore.HasValue)
            {
                query = query.Where(profile => profile.Occupations.SelectMany(occupation => occupation.DemandScores).Any(score => score.IsCurrent && score.FinalScore <= request.MaxDemandScore.Value));
            }

            return query;
        }

        /// <summary>
        /// Applies the sort order specified in <paramref name="request"/> to the provided
        /// <paramref name="query"/> and returns the sorted queryable.
        /// </summary>
        /// <param name="query">The queryable to sort.</param>
        /// <param name="request">The search request containing sort field and direction.</param>
        /// <returns>The sorted queryable.</returns>
        private IQueryable<WorkerProfileEntity> ApplySort(IQueryable<WorkerProfileEntity> query, WorkerSearchRequestDto request)
        {
            var sortBy = string.IsNullOrWhiteSpace(request.SortBy) ? "demandScore" : request.SortBy.Trim();
            var descending = string.Equals(request.SortDirection, "asc", StringComparison.OrdinalIgnoreCase)
                ? false
                : request.SortDescending;

            return sortBy.ToLowerInvariant() switch
            {
                "experience" => descending
                    ? query.OrderByDescending(profile => profile.YearsExperience).ThenByDescending(profile => profile.CreatedDate)
                    : query.OrderBy(profile => profile.YearsExperience).ThenByDescending(profile => profile.CreatedDate),
                "newest" => descending
                    ? query.OrderByDescending(profile => profile.CreatedDate)
                    : query.OrderBy(profile => profile.CreatedDate),
                "trustscore" => descending
                    ? query.OrderByDescending(profile => this.Context.Set<ReputationProfileEntity>()
                            .Where(reputation => reputation.ProfileId == profile.Id && reputation.ProfileType == ReputationProfileType.Worker)
                            .Select(reputation => (decimal?)reputation.TrustScore)
                            .FirstOrDefault() ?? 0)
                        .ThenByDescending(profile => profile.IsAvailable)
                        .ThenByDescending(profile => profile.YearsExperience)
                    : query.OrderBy(profile => this.Context.Set<ReputationProfileEntity>()
                            .Where(reputation => reputation.ProfileId == profile.Id && reputation.ProfileType == ReputationProfileType.Worker)
                            .Select(reputation => (decimal?)reputation.TrustScore)
                            .FirstOrDefault() ?? 0)
                        .ThenByDescending(profile => profile.IsAvailable)
                        .ThenByDescending(profile => profile.YearsExperience),
                "demandscore" or "rank" => descending
                    ? query.OrderByDescending(profile => profile.Occupations.SelectMany(occupation => occupation.DemandScores).Where(score => score.IsCurrent).Max(score => (decimal?)score.FinalScore) ?? 0)
                        .ThenByDescending(profile => profile.IsAvailable)
                        .ThenByDescending(profile => profile.YearsExperience)
                    : query.OrderBy(profile => profile.Occupations.SelectMany(occupation => occupation.DemandScores).Where(score => score.IsCurrent).Max(score => (decimal?)score.FinalScore) ?? 0)
                        .ThenByDescending(profile => profile.IsAvailable)
                        .ThenByDescending(profile => profile.YearsExperience),
                _ => query.OrderByDescending(profile => profile.Occupations.SelectMany(occupation => occupation.DemandScores).Where(score => score.IsCurrent).Max(score => (decimal?)score.FinalScore) ?? 0),
            };
        }
    }
}
