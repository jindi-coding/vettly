// <copyright file="ProfileCompletenessDemandScoreRule.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service.DemandScoreRules
{
    using Vettly.Dto.Response;
    using Vettly.Interface.Services;

    /// <summary>
    /// Adds score based on worker onboarding completeness.
    /// </summary>
    internal class ProfileCompletenessDemandScoreRule : IDemandScoreRule
    {
        /// <summary>Gets the unique rule identifier.</summary>
        public string Name => "ProfileCompleteness";

        /// <summary>Gets the execution order relative to other rules (lower values run first).</summary>
        public int Order => 10;

        /// <summary>
        /// Calculates an additive score contribution proportional to the worker's onboarding completeness percentage.
        /// </summary>
        /// <param name="context">The shared calculation context containing profile and settings data.</param>
        /// <returns>A contribution DTO with an additive score and a multiplier of 1.</returns>
        public DemandScoreRuleContributionDto Calculate(DemandScoreCalculationContext context)
        {
            var completeness = Math.Clamp(context.ProfileOccupation.Profile.CompletenessPercentage, 0, 100);
            var additive = context.Settings.ProfileCompletenessWeight * completeness / 100m;

            return new DemandScoreRuleContributionDto
            {
                RuleName = this.Name,
                AdditiveScore = additive,
                Multiplier = 1m,
                Notes = $"Completeness={completeness}",
            };
        }
    }
}
