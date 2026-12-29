// <copyright file="OccupationPricingEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;

    /// <summary>
    /// Defines the fee schedule for a specific occupation, including the verification fee,
    /// activation fee, per-profile unlock fee, and monthly subscription fee.
    /// </summary>
    [Table("OccupationPricing")]
    public class OccupationPricingEntity : BaseEntity
    {
        /// <summary>
        /// Navigation property to the occupation this pricing record belongs to.
        /// </summary>
        [ForeignKey("OccupationId")]
        public virtual required OccupationEntity Occupation { get; set; }

        /// <summary>
        /// Base fee charged to every worker regardless of which checks are configured, in ZAR.
        /// Defaults to 250.00.
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal BaseVerificationFee { get; set; } = 250m;

        /// <summary>
        /// One-time activation fee charged to the worker when their profile is first activated.
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public required decimal ActivationFee { get; set; }

        /// <summary>
        /// Fee charged to an employer each time they unlock a worker's contact details.
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public required decimal ProfileUnlockFee { get; set; }

        /// <summary>
        /// Monthly subscription fee that grants unlimited or quota-based access to profiles in this occupation.
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public required decimal MonthlySubscriptionFee { get; set; }

        /// <summary>
        /// Profile unlock records that used this pricing configuration.
        /// </summary>
        public ICollection<ProfileUnlockEntity> ProfileUnlocks { get; set; } = [];

        /// <summary>
        /// Automated check requirements and their per-check fees for this occupation.
        /// </summary>
        public ICollection<OccupationVerificationCheckConfigEntity> VerificationChecks { get; set; } = [];
    }
}
