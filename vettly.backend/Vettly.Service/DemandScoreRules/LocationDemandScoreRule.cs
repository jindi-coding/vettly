// <copyright file="LocationDemandScoreRule.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service.DemandScoreRules
{
    using Vettly.Dto.Response;
    using Vettly.Interface.Services;

    /// <summary>
    /// Multiplies score by recent demand for the same occupation in the worker's location.
    /// </summary>
    internal class LocationDemandScoreRule : IDemandScoreRule
    {
        /// <summary>Gets the unique rule identifier.</summary>
        public string Name => "LocationDemand";

        /// <summary>Gets the execution order relative to other rules (lower values run first).</summary>
        public int Order => 50;

        /// <summary>
        /// Calculates a score multiplier based on recent profile unlocks for the same occupation and location.
        /// </summary>
        /// <param name="context">The shared calculation context containing profile and settings data.</param>
        /// <returns>A contribution DTO with a zero additive score and a location-demand-based multiplier.</returns>
        public DemandScoreRuleContributionDto Calculate(DemandScoreCalculationContext context)
        {
            var multiplier = Math.Clamp(
                context.Settings.LocationDemandMultiplierDefault + (context.RecentLocationUnlocks * context.Settings.LocationDemandMultiplierPerRecentUnlock),
                context.Settings.LocationDemandMultiplierDefault,
                context.Settings.LocationDemandMultiplierCap);

            return new DemandScoreRuleContributionDto
            {
                RuleName = this.Name,
                AdditiveScore = 0m,
                Multiplier = multiplier,
                Notes = $"RecentLocationUnlocks={context.RecentLocationUnlocks}",
            };
        }
    }
}
