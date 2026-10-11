// <copyright file="WorkerCapabilityProfileResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Represents a worker's saved capability profile for one technical occupation.
    /// </summary>
    public class WorkerCapabilityProfileResponseDto
    {
        public int WorkerProfileId { get; set; }

        public string OccupationSlug { get; set; } = string.Empty;

        public int YearsExperience { get; set; }

        public string ExperienceLevel { get; set; } = string.Empty;

        public List<string> WorkTypes { get; set; } = [];

        public bool EmergencyCallout { get; set; }

        public bool OwnTools { get; set; }

        public Dictionary<string, object?>? OccupationSpecificData { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
