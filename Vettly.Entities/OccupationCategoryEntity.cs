// <copyright file="OccupationCategoryEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;

    /// <summary>
    /// Represents a top-level grouping of occupations (e.g. Transport, Technical).
    /// </summary>
    [Table("OccupationCategory")]
    public class OccupationCategoryEntity : BaseEntity
    {
        /// <summary>
        /// Short uppercase identifier for the category (e.g. "TRANSPORT", "TECHNICAL").
        /// </summary>
        public required string Code { get; set; }

        /// <summary>
        /// Human-readable display name of the category (e.g. "Transport", "Technical").
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// Collection of occupations that belong to this category.
        /// </summary>
        public virtual ICollection<OccupationEntity> Occupations { get; set; } = [];
    }
}
