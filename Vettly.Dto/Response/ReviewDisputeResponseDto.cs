// <copyright file="ReviewDisputeResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Review dispute record returned to the caller or admin.
    /// </summary>
    public class ReviewDisputeResponseDto
    {
        public int Id { get; set; }

        public int RatingId { get; set; }

        public string Status { get; set; } = string.Empty;

        public string Reason { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string? AdminDecision { get; set; }

        public string? AdminNotes { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? ResolvedDate { get; set; }
    }
}
