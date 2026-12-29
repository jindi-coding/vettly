// <copyright file="ManualVerificationReviewRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    using Vettly.Enums;

    public class ManualVerificationReviewRequestDto
    {
        public VerificationStatus Decision { get; set; }

        public string Notes { get; set; } = string.Empty;

        public string RejectionReason { get; set; } = string.Empty;

        public DateTime? ExpiryDate { get; set; }
    }
}
