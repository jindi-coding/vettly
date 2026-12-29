// <copyright file="DemandScoreOccupationSearchItemDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Demand score summary for a single occupation within a worker profile search result.
    /// </summary>
    public class DemandScoreOccupationSearchItemDto
    {
        public int ProfileOccupationId { get; set; }

        public string OccupationName { get; set; } = string.Empty;

        public decimal CurrentScore { get; set; }

        public decimal? PreviousScore { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime? LastCalculatedAt { get; set; }
    }
}
