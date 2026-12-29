// <copyright file="WorkerCapabilityProfileEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;

    /// <summary>
    /// Stores a worker's self-declared operational capability profile for a specific technical occupation.
    /// One record per worker per occupation slug (unique constraint).
    /// </summary>
    [Table("WorkerCapabilityProfile")]
    public class WorkerCapabilityProfileEntity : BaseEntity
    {
        /// <summary>FK to the worker's profile record.</summary>
        public int WorkerProfileId { get; set; }

        /// <summary>Technical occupation identifier, e.g. "electrician", "plumber", "mechanic", "technician".</summary>
        public required string OccupationSlug { get; set; }

        /// <summary>Total years of hands-on experience in this occupation.</summary>
        public int YearsExperience { get; set; }

        /// <summary>Self-assessed experience tier: "junior", "intermediate", "senior", or "masterArtisan".</summary>
        public required string ExperienceLevel { get; set; }

        /// <summary>JSON-serialised array of applicable work settings, e.g. ["residential","commercial"].</summary>
        public string WorkTypes { get; set; } = "[]";

        /// <summary>Whether the worker is available for emergency or out-of-hours callouts.</summary>
        public bool EmergencyCallout { get; set; }

        /// <summary>Whether the worker supplies their own tools and equipment.</summary>
        public bool OwnTools { get; set; }

        /// <summary>
        /// JSON bag for occupation-specific fields.
        /// Electrician: { electricalWorkTypes: string[] }
        /// Plumber:      { plumbingWorkTypes: string[] }
        /// Mechanic:     { vehicleTypes: string[], mechanicCapabilities: string[], diagnosticToolsAvailable: bool, onSiteRepairAvailable: bool }
        /// Technician:   { specializations: string[] }
        /// </summary>
        public string? OccupationSpecificData { get; set; }

        [ForeignKey(nameof(WorkerProfileId))]
        public virtual required WorkerProfileEntity WorkerProfile { get; set; }
    }
}
