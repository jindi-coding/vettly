// <copyright file="SaveCapabilityProfileRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    /// <summary>
    /// Payload for creating or updating a worker's technical capability profile for one occupation.
    /// </summary>
    public class SaveCapabilityProfileRequestDto
    {
        /// <summary>Occupation slug: "electrician", "plumber", "mechanic", or "technician".</summary>
        public required string OccupationSlug { get; set; }

        /// <summary>Total years of hands-on experience in this occupation.</summary>
        public int YearsExperience { get; set; }

        /// <summary>Experience tier: "junior", "intermediate", "senior", or "masterArtisan".</summary>
        public required string ExperienceLevel { get; set; }

        /// <summary>Work settings applicable to this worker, e.g. ["residential", "commercial"].</summary>
        public List<string> WorkTypes { get; set; } = [];

        /// <summary>Whether the worker is available for emergency or out-of-hours callouts.</summary>
        public bool EmergencyCallout { get; set; }

        /// <summary>Whether the worker supplies their own tools.</summary>
        public bool OwnTools { get; set; }

        /// <summary>
        /// Occupation-specific fields as a free-form dictionary.
        /// Keys vary by occupation — see frontend registry for expected shapes.
        /// </summary>
        public Dictionary<string, object?>? OccupationSpecificData { get; set; }
    }
}
