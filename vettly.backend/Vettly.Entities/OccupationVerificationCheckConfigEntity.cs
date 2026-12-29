// <copyright file="OccupationVerificationCheckConfigEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;
    using Vettly.Enums;

    /// <summary>
    /// Defines a single automated provider check required for an occupation, including the fee charged to the worker.
    /// </summary>
    [Table("OccupationVerificationCheckConfig")]
    public class OccupationVerificationCheckConfigEntity : BaseEntity
    {
        /// <summary>FK to the occupation pricing record that owns this check line.</summary>
        public int OccupationPricingId { get; set; }

        /// <summary>The type of automated check to run against the worker.</summary>
        public VerificationCheckType CheckType { get; set; }

        /// <summary>Human-readable label shown on the pricing breakdown in the worker UI.</summary>
        public required string DisplayLabel { get; set; }

        /// <summary>The fee charged to the worker for this specific check, in ZAR.</summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        /// <summary>Whether this check is mandatory for verification or optional.</summary>
        public bool IsRequired { get; set; }

        /// <summary>
        /// Optional hint naming the preferred verification provider for this check,
        /// e.g. "SmileId", "VerifyNow", "TransUnion".
        /// </summary>
        public string? ProviderHint { get; set; }

        /// <summary>Ordering hint for display in the UI.</summary>
        public int DisplayOrder { get; set; }

        [ForeignKey(nameof(OccupationPricingId))]
        public virtual OccupationPricingEntity OccupationPricing { get; set; } = null!;
    }
}
