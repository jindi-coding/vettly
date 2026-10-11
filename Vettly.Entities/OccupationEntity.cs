// <copyright file="OccupationEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;

    /// <summary>
    /// Represents a specific worker occupation (e.g. Driver, Cleaner, Technician) within a category.
    /// </summary>
    [Table("Occupation")]
    public class OccupationEntity : BaseEntity
    {
        /// <summary>
        /// Short uppercase identifier for the occupation (e.g. "DRIVER", "CLEANER", "TECHNICIAN").
        /// </summary>
        public required string Code { get; set; }

        /// <summary>
        /// Human-readable display name of the occupation.
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// One-sentence description of what this occupation involves, shown to workers during selection.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Foreign key to the category this occupation belongs to.
        /// </summary>
        public required int OccupationCategoryId { get; set; }

        /// <summary>
        /// Navigation property to the parent occupation category.
        /// </summary>
        [ForeignKey(nameof(OccupationCategoryId))]
        public virtual OccupationCategoryEntity OccupationCategory { get; set; } = null!;

        /// <summary>
        /// Worker profiles that have registered this occupation.
        /// </summary>
        public virtual ICollection<ProfileOccupationEntity> ProfileOccupations { get; set; } = [];

        /// <summary>
        /// Document requirements defined for this occupation.
        /// </summary>
        public virtual ICollection<OccupationDocumentRequirementEntity> OccupationDocumentRequirements { get; set; } = [];

        /// <summary>
        /// Pricing configurations for this occupation (verification and unlock fees).
        /// </summary>
        public virtual ICollection<OccupationPricingEntity> OccupationPricings { get; set; } = [];
    }
}
