// <copyright file="DemandScoreBreakdownResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Detailed demand score breakdown for a worker profile occupation, visible to admin.
    /// </summary>
    public class DemandScoreBreakdownResponseDto
    {
        public int ProfileId { get; set; }

        public int ProfileOccupationId { get; set; }

        public string OccupationName { get; set; } = string.Empty;

        public decimal VerificationScore { get; set; }

        public decimal ExperienceScore { get; set; }

        public decimal OccupationDemandScore { get; set; }

        public decimal LocationDemandScore { get; set; }

        public decimal EngagementActivityScore { get; set; }

        public decimal ReputationScore { get; set; }

        public decimal ProfileCompletenessScore { get; set; }

        public decimal RiskAdjustmentScore { get; set; }

        public decimal FinalScore { get; set; }

        public DateTime? LastCalculatedDate { get; set; }
    }
}
