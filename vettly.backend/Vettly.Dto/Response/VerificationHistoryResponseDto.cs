// <copyright file="VerificationHistoryResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    using Vettly.Enums;

    /// <summary>
    /// Moderation audit entry shown to admin review screens.
    /// </summary>
    public class VerificationHistoryResponseDto
    {
        public int Id { get; set; }

        public int? VerificationId { get; set; }

        public int? ProfileDocumentId { get; set; }

        public VerificationStatus FromStatus { get; set; }

        public VerificationStatus ToStatus { get; set; }

        public string ReviewerId { get; set; } = string.Empty;

        public string RejectionReason { get; set; } = string.Empty;

        public string Notes { get; set; } = string.Empty;

        public DateTime ReviewedAt { get; set; }
    }
}
