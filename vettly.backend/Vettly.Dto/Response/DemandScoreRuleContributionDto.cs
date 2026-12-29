// <copyright file="DemandScoreRuleContributionDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Contribution made by a single demand scoring rule.
    /// </summary>
    public class DemandScoreRuleContributionDto
    {
        public string RuleName { get; set; } = string.Empty;

        public decimal AdditiveScore { get; set; }

        public decimal Multiplier { get; set; } = 1m;

        public string Notes { get; set; } = string.Empty;
    }
}
