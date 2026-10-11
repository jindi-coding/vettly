// <copyright file="OccupationCapabilityFieldDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Describes a single capability input field for a worker's occupation profile.
    /// Consumed by the frontend to dynamically render the capability form.
    /// </summary>
    public class OccupationCapabilityFieldDto
    {
        public int Id { get; set; }

        public int? OccupationCategoryId { get; set; }

        public int? OccupationId { get; set; }

        /// <summary>Camel-case key used as the JSON property in OccupationSpecificData.</summary>
        public string FieldKey { get; set; } = string.Empty;

        /// <summary>Human-readable UI label.</summary>
        public string Label { get; set; } = string.Empty;

        /// <summary>"checkbox" | "select" | "multiselect" | "number"</summary>
        public string FieldType { get; set; } = string.Empty;

        /// <summary>Ordered list of option strings for select and multiselect fields; null otherwise.</summary>
        public List<string>? Options { get; set; }

        /// <summary>Optional UI section heading to group related fields.</summary>
        public string? GroupName { get; set; }

        public int DisplayOrder { get; set; }
    }
}
