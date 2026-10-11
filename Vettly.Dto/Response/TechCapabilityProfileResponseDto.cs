// <copyright file="TechCapabilityProfileResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Aggregated technical capability response containing all occupation profiles and certifications
    /// for the requesting worker.
    /// </summary>
    public class TechCapabilityProfileResponseDto
    {
        public int WorkerProfileId { get; set; }

        /// <summary>
        /// Capability profiles keyed by occupation slug, e.g. "electrician" → profile.
        /// Only slugs for which the worker has saved a profile are included.
        /// </summary>
        public Dictionary<string, WorkerCapabilityProfileResponseDto> Profiles { get; set; } = [];

        /// <summary>All certification documents uploaded by this worker across all occupations.</summary>
        public List<WorkerCertificationResponseDto> Certifications { get; set; } = [];
    }
}
