// <copyright file="CountryLookupMapper.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Vettly.Dto.Response;
    using Vettly.Entities;

    /// <summary>
    /// Maps country entities to lookup DTOs used by the client-facing country selection endpoints.
    /// </summary>
    internal static class CountryLookupMapper
    {
        /// <summary>
        /// Projects active country entities to <see cref="CountryLookupDto"/> records, ordered by name.
        /// </summary>
        /// <param name="countries">The country entities to map.</param>
        /// <returns>A sorted list of country lookup DTOs.</returns>
        public static List<CountryLookupDto> CreateCountryLookups(IEnumerable<CountryEntity> countries)
        {
            return countries
                .Where(country => country.IsActive)
                .OrderBy(country => country.Name)
                .Select(country => new CountryLookupDto
                {
                    Id = country.Id,
                    Code = country.Code,
                    Name = country.Name,
                    Prefix = country.Prefix,
                    Currency = country.Currency,
                    TimeZone = country.TimeZone,
                })
                .ToList();
        }
    }
}
