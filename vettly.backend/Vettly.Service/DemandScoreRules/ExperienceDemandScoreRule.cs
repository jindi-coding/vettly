// <copyright file="ExperienceDemandScoreRule.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service.DemandScoreRules
{
    using Vettly.Dto.Response;
    using Vettly.Interface.Services;

    /// <summary>
    /// Multiplies score by worker years of experience.
    /// </summary>
    internal class ExperienceDemandScoreRule : IDemandScoreRule
    {
        /// <summary>Gets the unique rule identifier.</summary>
        public string Name => "Experience";

        /// <summary>Gets the execution order relative to other rules (lower values run first).</summary>
        public int Order => 30;

        /// <summary>
        /// Calculates a score multiplier that increases with the worker's years of experience, capped by configuration.
        /// </summary>
        /// <param name="context">The shared calculation context containing profile and settings data.</param>
        /// <returns>A contribution DTO with a zero additive score and an experience-based multiplier.</returns>
        public DemandScoreRuleContributionDto Calculate(DemandScoreCalculationContext context)
        {
            var years = Math.Max(0, context.ProfileOccupation.Profile.YearsExperience);
            var multiplier = Math.Clamp(1m + (years * context.Settings.ExperienceMultiplierPerYear), 1m, context.Settings.ExperienceMultiplierCap);

            return new DemandScoreRuleContributionDto
            {
                RuleName = this.Name,
                AdditiveScore = 0m,
                Multiplier = multiplier,
                Notes = $"Years={years}",
            };
        }
    }
}
