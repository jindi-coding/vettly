// <copyright file="RatingCriteriaScoreDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    /// <summary>
    /// Score awarded for a single rating criterion.
    /// </summary>
    public class RatingCriteriaScoreDto
    {
        public string CriteriaCode { get; set; } = string.Empty;

        public decimal Score { get; set; }
    }
}
