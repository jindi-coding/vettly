// <copyright file="ReputationDemandScoreRule.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service.DemandScoreRules
{
    using Vettly.Dto.Response;
    using Vettly.Interface.Services;

    /// <summary>
    /// Adds an additive score contribution based on the worker's verified reputation score.
    /// </summary>
    internal class ReputationDemandScoreRule : IDemandScoreRule
    {
        /// <summary>Gets the unique rule identifier.</summary>
        public string Name => "Reputation";

        /// <summary>Gets the execution order relative to other rules (lower values run first).</summary>
        public int Order => 70;

        /// <summary>
        /// Calculates an additive score contribution of up to 20 points, scaled from the worker's 0–100 reputation score.
        /// </summary>
        /// <param name="context">The shared calculation context containing profile and settings data.</param>
        /// <returns>A contribution DTO with a reputation-based additive score and a multiplier of 1.</returns>
        public DemandScoreRuleContributionDto Calculate(DemandScoreCalculationContext context)
        {
            // Reputation score is 0–100; scale to an additive 0–20 bonus matching the existing score range.
            var additive = Math.Round(context.WorkerReputationScore / 100m * 20m, 2);

            return new DemandScoreRuleContributionDto
            {
                RuleName = this.Name,
                AdditiveScore = additive,
                Multiplier = 1m,
                Notes = $"ReputationScore={context.WorkerReputationScore:F1}",
            };
        }
    }
}
