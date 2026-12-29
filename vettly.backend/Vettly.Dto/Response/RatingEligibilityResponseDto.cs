// <copyright file="RatingEligibilityResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Indicates whether the requesting user may submit a rating for a given hire request.
    /// </summary>
    public class RatingEligibilityResponseDto
    {
        public bool CanRate { get; set; }

        public string Reason { get; set; } = string.Empty;

        public string? Direction { get; set; }

        public int? ExistingRatingId { get; set; }

        public int? ReviewCycleId { get; set; }
    }
}
