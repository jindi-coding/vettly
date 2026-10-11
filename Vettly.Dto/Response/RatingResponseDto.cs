// <copyright file="RatingResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    using Vettly.Dto.Requests;

    /// <summary>
    /// Full rating record returned to the caller after a successful submission or query.
    /// </summary>
    public class RatingResponseDto
    {
        public int RatingId { get; set; }

        public int HireRequestId { get; set; }

        public string Direction { get; set; } = string.Empty;

        public decimal OverallScore { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime SubmittedDate { get; set; }

        public string? ReviewerName { get; set; }

        public string? ReviewerCompanyName { get; set; }

        public List<RatingCriteriaScoreDto> CriteriaScores { get; set; } = [];

        public ReviewResponseDto? Review { get; set; }
    }
}
