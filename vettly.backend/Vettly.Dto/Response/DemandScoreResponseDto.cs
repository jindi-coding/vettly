// <copyright file="DemandScoreResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Current persisted demand score and rule contribution details.
    /// </summary>
    public class DemandScoreResponseDto
    {
        public int DemandScoreId { get; set; }

        public int ProfileOccupationId { get; set; }

        public int ProfileId { get; set; }

        public int OccupationId { get; set; }

        public string OccupationName { get; set; } = string.Empty;

        public decimal BaseScore { get; set; }

        public decimal ProfileCompletenessBonus { get; set; }

        public decimal VerificationBonus { get; set; }

        public decimal ExperienceMultiplier { get; set; }

        public decimal ViewCountMultiplier { get; set; }

        public decimal LocationDemandMultiplier { get; set; }

        public decimal ActiveRequestMultiplier { get; set; }

        public decimal FinalScore { get; set; }

        public decimal SuggestedHourlyRate { get; set; }

        public string CalculationVersion { get; set; } = string.Empty;

        public DateTime LastCalculated { get; set; }

        public List<DemandScoreRuleContributionDto> Contributions { get; set; } = [];
    }
}
