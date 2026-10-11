// <copyright file="OccupationDocumentRequirementEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;
    using Vettly.Enums;

    /// <summary>
    /// Defines a document type that is required (or optional) for a specific occupation during verification.
    /// </summary>
    [Table("OccupationDocumentRequirement")]
    public class OccupationDocumentRequirementEntity : BaseEntity
    {
        /// <summary>
        /// The category of document required for this occupation (e.g. Identity, DrivingLicense).
        /// </summary>
        public required DocumentType DocumentType { get; set; }

        /// <summary>
        /// Whether this document is mandatory for the occupation's verification to proceed.
        /// </summary>
        public required bool IsRequired { get; set; }

        /// <summary>
        /// Navigation property to the occupation this requirement belongs to.
        /// </summary>
        [ForeignKey("OccupationId")]
        public virtual required OccupationEntity Occupation { get; set; }
    }
}
