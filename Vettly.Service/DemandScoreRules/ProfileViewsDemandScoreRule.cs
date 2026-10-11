// <copyright file="ProfileViewsDemandScoreRule.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service.DemandScoreRules
{
    using Vettly.Dto.Response;
    using Vettly.Interface.Services;

    /// <summary>
    /// Multiplies score by recent marketplace interest in the worker profile.
    /// </summary>
    internal class ProfileViewsDemandScoreRule : IDemandScoreRule
    {
        /// <summary>Gets the unique rule identifier.</summary>
        public string Name => "ProfileViews";

        /// <summary>Gets the execution order relative to other rules (lower values run first).</summary>
        public int Order => 40;

        /// <summary>
        /// Calculates a score multiplier based on recent marketplace interest (profile views), capped by configuration.
        /// </summary>
        /// <param name="context">The shared calculation context containing profile and settings data.</param>
        /// <returns>A contribution DTO with a zero additive score and a profile-views-based multiplier.</returns>
        public DemandScoreRuleContributionDto Calculate(DemandScoreCalculationContext context)
        {
            var multiplier = Math.Clamp(
                1m + (context.RecentProfileViews * context.Settings.ProfileViewMultiplierPerView),
                1m,
                context.Settings.ProfileViewMultiplierCap);

            return new DemandScoreRuleContributionDto
            {
                RuleName = this.Name,
                AdditiveScore = 0m,
                Multiplier = multiplier,
                Notes = $"RecentViews={context.RecentProfileViews}",
            };
        }
    }
}
