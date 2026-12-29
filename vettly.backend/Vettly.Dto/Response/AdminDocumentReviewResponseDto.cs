// <copyright file="AdminDocumentReviewResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    using Vettly.Enums;

    /// <summary>
    /// Admin-facing review summary for worker documents.
    /// </summary>
    public class AdminDocumentReviewResponseDto
    {
        public int ProfileDocumentId { get; set; }

        public int ProfileId { get; set; }

        public DocumentType DocumentType { get; set; }

        public VerificationStatus Status { get; set; }

        public string WorkerName { get; set; } = string.Empty;

        public string FileName { get; set; } = string.Empty;

        public DateTime SubmittedAt { get; set; }

        public DateTime? ExpiresAt { get; set; }

        public DateTime? ReviewedAt { get; set; }

        public string ReviewedByAdminId { get; set; } = string.Empty;

        public string RejectionReason { get; set; } = string.Empty;
    }
}
