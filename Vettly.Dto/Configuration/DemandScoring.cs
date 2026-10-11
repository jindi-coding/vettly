// <copyright file="DemandScoring.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Configuration
{
    /// <summary>
    /// Configurable inputs for worker demand score calculations.
    /// </summary>
    public class DemandScoring
    {
        public string CalculationVersion { get; set; } = "v1";

        public decimal BaseScore { get; set; } = 40m;

        public decimal MaxFinalScore { get; set; } = 100m;

        public decimal DefaultSuggestedHourlyRate { get; set; } = 80m;

        public decimal ScoreToHourlyRateMultiplier { get; set; } = 2m;

        public decimal ProfileCompletenessWeight { get; set; } = 20m;

        public decimal VerificationApprovedBonus { get; set; } = 20m;

        public decimal VerificationUnderReviewBonus { get; set; } = 8m;

        public decimal VerificationSubmittedBonus { get; set; } = 5m;

        public decimal VerificationRejectedPenalty { get; set; } = -10m;

        public decimal ExperienceMultiplierPerYear { get; set; } = 0.03m;

        public decimal ExperienceMultiplierCap { get; set; } = 1.45m;

        public int ProfileViewWindowDays { get; set; } = 30;

        public decimal ProfileViewMultiplierPerView { get; set; } = 0.01m;

        public decimal ProfileViewMultiplierCap { get; set; } = 1.5m;

        public int LocationDemandWindowDays { get; set; } = 30;

        public decimal LocationDemandMultiplierDefault { get; set; } = 1m;

        public decimal LocationDemandMultiplierPerRecentUnlock { get; set; } = 0.02m;

        public decimal LocationDemandMultiplierCap { get; set; } = 1.4m;

        public decimal ActiveRequestMultiplierPerRequest { get; set; } = 0.02m;

        public decimal ActiveRequestMultiplierCap { get; set; } = 1.3m;

        public int RecalculationIntervalHours { get; set; } = 24;
    }
}
