// <copyright file="AdminCertificationReviewRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    /// <summary>
    /// Payload for an admin reviewing a worker certification document.
    /// </summary>
    public class AdminCertificationReviewRequestDto
    {
        /// <summary>Review decision: "UnderReview", "Approved", "Verified", "Rejected", or "Expired".</summary>
        public string Decision { get; set; } = string.Empty;

        /// <summary>Optional notes explaining the decision; required when Decision is "Rejected".</summary>
        public string? Notes { get; set; }

        /// <summary>Explicit rejection reason. Falls back to Notes for older clients.</summary>
        public string? RejectionReason { get; set; }
    }
}
