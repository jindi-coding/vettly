// <copyright file="OccupationLookupMapper.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Vettly.Dto.Response;
    using Vettly.Entities;

    /// <summary>
    /// Maps occupation entities to lookup DTOs for the client-facing occupation selection endpoint.
    /// </summary>
    internal static class OccupationLookupMapper
    {
        /// <summary>
        /// Projects active occupation entities to <see cref="OccupationLookupDto"/> records, ordered by category name then occupation name.
        /// </summary>
        /// <param name="occupations">The occupation entities to map.</param>
        /// <returns>A sorted list of occupation lookup DTOs.</returns>
        public static List<OccupationLookupDto> CreateOccupationLookups(IEnumerable<OccupationEntity> occupations)
        {
            return occupations
                .Where(occupation => occupation.IsActive)
                .OrderBy(occupation => occupation.OccupationCategory?.Name ?? string.Empty)
                .ThenBy(occupation => occupation.Name)
                .Select(occupation => new OccupationLookupDto
                {
                    Id = occupation.Id,
                    Code = occupation.Code,
                    Name = occupation.Name,
                    Description = occupation.Description,
                    CategoryId = occupation.OccupationCategoryId,
                    CategoryCode = occupation.OccupationCategory?.Code ?? string.Empty,
                    CategoryName = occupation.OccupationCategory?.Name ?? string.Empty,
                })
                .ToList();
        }
    }
}
