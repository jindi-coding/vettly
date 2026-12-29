// <copyright file="AdminVerificationDocumentReviewDetailDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Admin document review detail for a worker verification document.
    /// </summary>
    public class AdminVerificationDocumentReviewDetailDto
    {
        public int ProfileDocumentId { get; set; }

        public int? VerificationId { get; set; }

        public int WorkerProfileId { get; set; }

        public string WorkerName { get; set; } = string.Empty;

        public string IdentityNumber { get; set; } = string.Empty;

        public string PassportNumber { get; set; } = string.Empty;

        public string DocumentType { get; set; } = string.Empty;

        public string FileName { get; set; } = string.Empty;

        public string ContentType { get; set; } = string.Empty;

        public string FileUrl { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public DateTime SubmittedAt { get; set; }

        public DateTime? ExpiresAt { get; set; }

        public DateTime? ReviewedAt { get; set; }

        public string ReviewedByAdminId { get; set; } = string.Empty;

        public string? RejectionReason { get; set; }

        public string? ExpiryNote { get; set; }

        public bool IsLatestAttempt { get; set; }

        public bool ReplacementRequired { get; set; }
    }
}
