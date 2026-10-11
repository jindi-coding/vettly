// <copyright file="OccupationCapabilityFieldEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;

    /// <summary>
    /// Defines a single capability input field shown on the worker capability profile form.
    /// Scoped to an occupation category, a specific occupation, or both.
    /// One entity row = one UI field (checkbox, select, multiselect, or number input).
    /// </summary>
    [Table("OccupationCapabilityField")]
    public class OccupationCapabilityFieldEntity : BaseEntity
    {
        /// <summary>
        /// Optional FK to the occupation category this field applies to.
        /// NULL means the field is not category-scoped (use OccupationId alone).
        /// </summary>
        public int? OccupationCategoryId { get; set; }

        /// <summary>
        /// Optional FK to the specific occupation this field applies to.
        /// NULL means the field applies to all occupations in the category.
        /// </summary>
        public int? OccupationId { get; set; }

        /// <summary>
        /// Camel-case key used as the JSON property name when saving to WorkerCapabilityProfile.OccupationSpecificData.
        /// Example: "hairCutting", "licenseType", "yearsExperience".
        /// </summary>
        [MaxLength(100)]
        public required string FieldKey { get; set; }

        /// <summary>Human-readable label displayed next to the field in the UI.</summary>
        [MaxLength(200)]
        public required string Label { get; set; }

        /// <summary>
        /// Render type: "checkbox" | "select" | "multiselect" | "number".
        /// </summary>
        [MaxLength(20)]
        public required string FieldType { get; set; }

        /// <summary>
        /// JSON-serialised string array of option values for "select" and "multiselect" fields.
        /// NULL for "checkbox" and "number" fields.
        /// Example: "[\"Men\",\"Women\",\"Children\"]"
        /// </summary>
        public string? Options { get; set; }

        /// <summary>
        /// Optional UI section heading to group related fields visually.
        /// Example: "Services Offered", "Availability".
        /// </summary>
        [MaxLength(100)]
        public string? GroupName { get; set; }

        /// <summary>Render order within the occupation's field list (ascending).</summary>
        public int DisplayOrder { get; set; }

        [ForeignKey(nameof(OccupationCategoryId))]
        public virtual OccupationCategoryEntity? OccupationCategory { get; set; }

        [ForeignKey(nameof(OccupationId))]
        public virtual OccupationEntity? Occupation { get; set; }
    }
}
