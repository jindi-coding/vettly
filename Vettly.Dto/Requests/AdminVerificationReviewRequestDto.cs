// <copyright file="AdminVerificationReviewRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    using Vettly.Enums;

    /// <summary>
    /// Admin moderation decision for an occupation-level verification check.
    /// </summary>
    public class AdminVerificationReviewRequestDto
    {
        public VerificationStatus Decision { get; set; }

        public string Notes { get; set; } = string.Empty;

        public string RejectionReason { get; set; } = string.Empty;
    }
}
