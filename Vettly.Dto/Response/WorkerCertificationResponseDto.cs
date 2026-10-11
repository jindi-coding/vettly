// <copyright file="WorkerCertificationResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Client-facing representation of a worker's uploaded certification document.
    /// </summary>
    public class WorkerCertificationResponseDto
    {
        public int Id { get; set; }

        public int WorkerProfileId { get; set; }

        public string OccupationSlug { get; set; } = string.Empty;

        public string CertificationTypeKey { get; set; } = string.Empty;

        public string CertificateName { get; set; } = string.Empty;

        public string? IssuingAuthority { get; set; }

        public string? CertificateNumber { get; set; }

        public string? IssueDate { get; set; }

        public string? ExpiryDate { get; set; }

        /// <summary>
        /// Human-readable status string: "Uploaded", "UnderReview", "Verified", "Rejected", or "Expired".
        /// </summary>
        public string Status { get; set; } = string.Empty;

        public string FileName { get; set; } = string.Empty;

        public string ContentType { get; set; } = string.Empty;

        public string? FileBase64 { get; set; }

        public long? Size { get; set; }

        public DateTime UploadedAt { get; set; }

        public DateTime? VerifiedAt { get; set; }

        public string? VerificationNotes { get; set; }

        public string? RejectionReason { get; set; }

        public string? ExpiryNote { get; set; }

        public bool ReplacementRequired { get; set; }

        public bool IsLatestAttempt { get; set; }

        /// <summary>True when ExpiryDate has passed, regardless of the stored status value.</summary>
        public bool IsExpired { get; set; }

        /// <summary>True when ExpiryDate is within the next 30 days and not yet expired.</summary>
        public bool IsExpiringSoon { get; set; }

        /// <summary>
        /// The physical blob upload lifecycle state of the underlying attachment: "PendingUpload",
        /// "Uploaded", "Failed", or "Deleted". Distinct from <see cref="Status"/>, which tracks admin review.
        /// </summary>
        public string UploadStatus { get; set; } = string.Empty;
    }
}
