// <copyright file="ProfileOccupationEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;
    using Vettly.Enums;

    /// <summary>
    /// Junction entity linking a worker profile to an occupation they practise,
    /// with an optional vehicle association and a current verification status.
    /// </summary>
    [Table("ProfileOccupation")]
    public class ProfileOccupationEntity : BaseEntity
    {
        /// <summary>
        /// Foreign key to the worker profile.
        /// </summary>
        public int ProfileId { get; set; }

        /// <summary>
        /// Foreign key to the occupation.
        /// </summary>
        public int OccupationId { get; set; }

        /// <summary>
        /// Foreign key to the vehicle associated with this occupation entry, if applicable.
        /// </summary>
        public int? VehicleId { get; set; }

        /// <summary>
        /// Navigation property to the worker profile.
        /// </summary>
        [ForeignKey(nameof(ProfileId))]
        public required virtual WorkerProfileEntity Profile { get; set; }

        /// <summary>
        /// Navigation property to the occupation.
        /// </summary>
        [ForeignKey("OccupationId")]
        public required virtual OccupationEntity Occupation { get; set; }

        /// <summary>
        /// Navigation property to the associated vehicle, if any.
        /// </summary>
        [ForeignKey(nameof(VehicleId))]
        public virtual VehicleEntity? Vehicle { get; set; }

        /// <summary>
        /// Current verification state of this occupation on the worker's profile.
        /// </summary>
        public required VerificationStatus VerificationStatus { get; set; }

        /// <summary>
        /// Verification checks run against this profile-occupation combination.
        /// </summary>
        public virtual ICollection<VerificationEntity> Verifications { get; set; } = [];

        /// <summary>
        /// Demand scores calculated for this profile-occupation combination.
        /// </summary>
        public virtual ICollection<DemandScoreEntity> DemandScores { get; set; } = [];
    }
}
