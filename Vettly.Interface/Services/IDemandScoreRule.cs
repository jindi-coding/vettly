// <copyright file="IDemandScoreRule.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto.Response;

    /// <summary>
    /// Composable worker ranking rule used by the demand score engine.
    /// </summary>
    public interface IDemandScoreRule
    {
        /// <summary>
        /// The unique name of this rule, used for logging and contribution tracking.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// The execution order of this rule relative to other rules; lower values run first.
        /// </summary>
        int Order { get; }

        /// <summary>
        /// Calculates this rule's contribution to the overall demand score based on the provided context.
        /// </summary>
        /// <param name="context">Immutable scoring inputs for the current worker occupation.</param>
        /// <returns>A contribution DTO containing the rule name, raw score, weight, and weighted contribution.</returns>
        DemandScoreRuleContributionDto Calculate(DemandScoreCalculationContext context);
    }
}
