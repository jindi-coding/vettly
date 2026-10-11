// <copyright file="ProvinceEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;

    /// <summary>
    /// Represents a province or state within a country, used for location-based filtering and demand scoring.
    /// </summary>
    [Table("Province")]
    public class ProvinceEntity : BaseEntity
    {
        /// <summary>
        /// Short uppercase code identifying the province (e.g. "GP", "WC").
        /// </summary>
        public required string Code { get; set; }

        /// <summary>
        /// Human-readable name of the province (e.g. "Gauteng", "Western Cape").
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// Foreign key to the country this province belongs to; null if unassigned.
        /// </summary>
        public int? CountryId { get; set; }

        /// <summary>
        /// Navigation property to the parent country.
        /// </summary>
        [ForeignKey(nameof(CountryId))]
        public virtual CountryEntity? Country { get; set; }
    }
}
