// <copyright file="DemandScoreSearchItemDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Admin demand score search result row representing a single worker and their occupation scores.
    /// </summary>
    public class DemandScoreSearchItemDto
    {
        public int ProfileId { get; set; }

        public string WorkerName { get; set; } = string.Empty;

        public string WorkerEmail { get; set; } = string.Empty;

        public decimal ProfileDemandScore { get; set; }

        public DateTime? LastCalculatedAt { get; set; }

        public IReadOnlyList<DemandScoreOccupationSearchItemDto> Occupations { get; set; } = [];
    }
}
