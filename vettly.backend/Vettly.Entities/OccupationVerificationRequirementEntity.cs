// <copyright file="OccupationVerificationRequirementEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;
    using Vettly.Enums;

    /// <summary>
    /// Defines a verification or profile-completeness requirement tied to an occupation category or specific occupation.
    /// </summary>
    [Table("OccupationVerificationRequirement")]
    public class OccupationVerificationRequirementEntity : BaseEntity
    {
        /// <summary>FK to the occupation category this requirement applies to; null means all categories.</summary>
        public int? OccupationCategoryId { get; set; }

        /// <summary>FK to the specific occupation this requirement applies to; null means all occupations in the category.</summary>
        public int? OccupationId { get; set; }

        /// <summary>Short unique identifier for this requirement within its scope, e.g. "identity-doc".</summary>
        public required string RequirementCode { get; set; }

        /// <summary>Human-readable display name shown in the worker UI.</summary>
        public required string RequirementName { get; set; }

        /// <summary>The category of document or action this requirement maps to.</summary>
        public OccupationRequirementType RequirementType { get; set; }

        /// <summary>Whether this requirement is mandatory, recommended, or optional.</summary>
        public OccupationRequirementLevel RequirementLevel { get; set; }

        /// <summary>Optional longer description explaining what is needed and why.</summary>
        public string? Description { get; set; }

        /// <summary>Whether failing this requirement blocks verification submission.</summary>
        public bool IsMandatory { get; set; }

        /// <summary>Whether this requirement is shown as strongly recommended but not blocking.</summary>
        public bool IsRecommended { get; set; }

        /// <summary>Whether this requirement is evaluated during the admin verification workflow.</summary>
        public bool AppliesToVerification { get; set; }

        /// <summary>Whether this requirement contributes to the worker's profile completeness score.</summary>
        public bool AppliesToProfileCompleteness { get; set; }

        /// <summary>Whether this requirement contributes to the worker's trust score.</summary>
        public bool AppliesToTrustScore { get; set; }

        /// <summary>Ordering hint for display in the UI.</summary>
        public int DisplayOrder { get; set; }

        [ForeignKey(nameof(OccupationCategoryId))]
        public virtual OccupationCategoryEntity? OccupationCategory { get; set; }

        [ForeignKey(nameof(OccupationId))]
        public virtual OccupationEntity? Occupation { get; set; }
    }
}
