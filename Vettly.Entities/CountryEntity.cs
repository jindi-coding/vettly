// <copyright file="CountryEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;

    /// <summary>
    /// Represents a country with associated metadata such as code, name, currency, and time zone information.
    /// Used to populate nationality lookups and drive locale-aware formatting.
    /// </summary>
    [Table("Countries")]
    public class CountryEntity : BaseEntity
    {
        /// <summary>
        /// ISO 3166-1 alpha-2 country code (e.g. "ZA", "US").
        /// </summary>
        public required string Code { get; set; }

        /// <summary>
        /// Human-readable name of the country.
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// International dialling prefix for this country (e.g. "+27").
        /// </summary>
        public required string Prefix { get; set; }

        /// <summary>
        /// ISO 4217 three-letter currency code for this country (e.g. "ZAR", "USD").
        /// </summary>
        [MaxLength(3)]
        public required string Currency { get; set; }

        /// <summary>
        /// IANA time zone identifier for this country (e.g. "Africa/Johannesburg", "America/New_York").
        /// </summary>
        public required string TimeZone { get; set; }

        /// <summary>
        /// Worker profiles whose nationality is this country.
        /// </summary>
        public virtual ICollection<WorkerProfileEntity> Profiles { get; set; } = [];
    }
}
