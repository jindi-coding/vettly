// <copyright file="SubmitRatingRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    /// <summary>
    /// Payload for submitting a new rating after a completed hire engagement.
    /// </summary>
    public class SubmitRatingRequestDto
    {
        public int HireRequestId { get; set; }

        public int? ReviewCycleId { get; set; }

        public decimal OverallScore { get; set; }

        public List<RatingCriteriaScoreDto> CriteriaScores { get; set; } = [];

        public string? ReviewTitle { get; set; }

        public string ReviewComment { get; set; } = string.Empty;

        public bool IsPublic { get; set; } = true;
    }
}
