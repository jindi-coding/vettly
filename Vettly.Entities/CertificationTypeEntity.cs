// <copyright file="CertificationTypeEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;

    /// <summary>
    /// Defines a certification type that workers in a given occupation may or must hold.
    /// </summary>
    [Table("CertificationType")]
    public class CertificationTypeEntity : BaseEntity
    {
        /// <summary>Short unique identifier for this certification type, e.g. "wireman-license".</summary>
        public required string Code { get; set; }

        /// <summary>Human-readable name, e.g. "Wireman's License".</summary>
        public required string Name { get; set; }

        /// <summary>Optional explanation of what this certification covers.</summary>
        public string? Description { get; set; }

        /// <summary>FK to the occupation category this certification belongs to; null means cross-category.</summary>
        public int? OccupationCategoryId { get; set; }

        /// <summary>FK to the specific occupation this certification belongs to; null means all occupations in the category.</summary>
        public int? OccupationId { get; set; }

        /// <summary>Whether this certification is required for the occupation.</summary>
        public bool IsMandatory { get; set; }

        /// <summary>Whether this certification is strongly recommended but not required.</summary>
        public bool IsRecommended { get; set; }

        /// <summary>Whether workers must supply an expiry date when uploading this certification.</summary>
        public bool RequiresExpiryDate { get; set; }

        /// <summary>Whether workers must supply a certificate number when uploading this certification.</summary>
        public bool RequiresCertificateNumber { get; set; }

        /// <summary>Comma-separated list of accepted MIME types, e.g. "application/pdf,image/jpeg".</summary>
        public required string AcceptedFileTypes { get; set; }

        /// <summary>Weighting of this certification toward the worker's trust score (0–100).</summary>
        public int TrustWeightPercent { get; set; }

        /// <summary>Ordering hint for display in the UI.</summary>
        public int DisplayOrder { get; set; }

        [ForeignKey(nameof(OccupationCategoryId))]
        public virtual OccupationCategoryEntity? OccupationCategory { get; set; }

        [ForeignKey(nameof(OccupationId))]
        public virtual OccupationEntity? Occupation { get; set; }
    }
}
