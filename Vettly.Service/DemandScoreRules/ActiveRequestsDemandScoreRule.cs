// <copyright file="ActiveRequestsDemandScoreRule.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service.DemandScoreRules
{
    using Vettly.Dto.Response;
    using Vettly.Interface.Services;

    /// <summary>
    /// Multiplies score by active request demand when a hiring request source is added later.
    /// </summary>
    internal class ActiveRequestsDemandScoreRule : IDemandScoreRule
    {
        /// <summary>Gets the unique rule identifier.</summary>
        public string Name => "ActiveRequests";

        /// <summary>Gets the execution order relative to other rules (lower values run first).</summary>
        public int Order => 60;

        /// <summary>
        /// Calculates a score multiplier based on active hire requests targeting the worker, capped by configuration.
        /// </summary>
        /// <param name="context">The shared calculation context containing profile and settings data.</param>
        /// <returns>A contribution DTO with a zero additive score and an active-request-based multiplier.</returns>
        public DemandScoreRuleContributionDto Calculate(DemandScoreCalculationContext context)
        {
            var multiplier = Math.Clamp(
                1m + (context.ActiveRequestCount * context.Settings.ActiveRequestMultiplierPerRequest),
                1m,
                context.Settings.ActiveRequestMultiplierCap);

            return new DemandScoreRuleContributionDto
            {
                RuleName = this.Name,
                AdditiveScore = 0m,
                Multiplier = multiplier,
                Notes = $"ActiveRequests={context.ActiveRequestCount}",
            };
        }
    }
}
