// <copyright file="WorkerDemandScoreResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Current demand score summary for the authenticated worker profile.
    /// </summary>
    public class WorkerDemandScoreResponseDto
    {
        public int WorkerProfileId { get; set; }

        public int? ProfileOccupationId { get; set; }

        public string OccupationName { get; set; } = string.Empty;

        public decimal DemandScore { get; set; }

        public decimal SuggestedHourlyRate { get; set; }

        public DateTime? LastCalculated { get; set; }
    }
}
