// <copyright file="AdminVerificationReviewResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    using Vettly.Enums;

    /// <summary>
    /// Admin-facing review summary for occupation-level worker verification checks.
    /// </summary>
    public class AdminVerificationReviewResponseDto
    {
        public int VerificationId { get; set; }

        public int ProfileOccupationId { get; set; }

        public VerificationType Type { get; set; }

        public VerificationStatus Status { get; set; }

        public string Notes { get; set; } = string.Empty;

        public string ReviewedByAdminId { get; set; } = string.Empty;

        public DateTime? ReviewedAt { get; set; }

        public string RejectionReason { get; set; } = string.Empty;
    }
}
