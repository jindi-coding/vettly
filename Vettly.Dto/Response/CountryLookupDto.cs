// <copyright file="CountryLookupDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Lookup entry representing a country, used for nationality selection and address forms.
    /// </summary>
    public class CountryLookupDto
    {
        /// <summary>Gets or sets the unique country identifier.</summary>
        public required int Id { get; set; }

        /// <summary>Gets or sets the ISO 3166-1 alpha-2 country code (e.g., "ZA").</summary>
        public required string Code { get; set; }

        /// <summary>Gets or sets the full country name.</summary>
        public required string Name { get; set; }

        /// <summary>Gets or sets the international dialling prefix (e.g., "+27").</summary>
        public string Prefix { get; set; } = string.Empty;

        /// <summary>Gets or sets the ISO 4217 currency code used in the country (e.g., "ZAR").</summary>
        public string Currency { get; set; } = string.Empty;

        /// <summary>Gets or sets the IANA time zone identifier for the country (e.g., "Africa/Johannesburg").</summary>
        public string TimeZone { get; set; } = string.Empty;
    }
}
