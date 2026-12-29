// <copyright file="VerificationDemandScoreRule.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service.DemandScoreRules
{
    using Vettly.Dto.Response;
    using Vettly.Enums;
    using Vettly.Interface.Services;

    /// <summary>
    /// Adds or subtracts score based on verification status.
    /// </summary>
    internal class VerificationDemandScoreRule : IDemandScoreRule
    {
        /// <summary>Gets the unique rule identifier.</summary>
        public string Name => "Verification";

        /// <summary>Gets the execution order relative to other rules (lower values run first).</summary>
        public int Order => 20;

        /// <summary>
        /// Calculates an additive score contribution or penalty based on the worker's verification status.
        /// </summary>
        /// <param name="context">The shared calculation context containing profile and settings data.</param>
        /// <returns>A contribution DTO with an additive score and a multiplier of 1.</returns>
        public DemandScoreRuleContributionDto Calculate(DemandScoreCalculationContext context)
        {
            var status = context.ProfileOccupation.VerificationStatus;
            var additive = status switch
            {
                VerificationStatus.Approved => context.Settings.VerificationApprovedBonus,
                VerificationStatus.UnderReview => context.Settings.VerificationUnderReviewBonus,
                VerificationStatus.Submitted => context.Settings.VerificationSubmittedBonus,
                VerificationStatus.Rejected => context.Settings.VerificationRejectedPenalty,
                _ => 0m,
            };

            return new DemandScoreRuleContributionDto
            {
                RuleName = this.Name,
                AdditiveScore = additive,
                Multiplier = 1m,
                Notes = $"Status={status}",
            };
        }
    }
}
