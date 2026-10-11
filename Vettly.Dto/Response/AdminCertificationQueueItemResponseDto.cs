// <copyright file="AdminCertificationQueueItemResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Admin certification review queue item containing worker certification details and the raw file for inspection.
    /// </summary>
    public class AdminCertificationQueueItemResponseDto
    {
        public int CertificationId { get; set; }

        public int WorkerProfileId { get; set; }

        public string WorkerFullName { get; set; } = string.Empty;

        public string OccupationSlug { get; set; } = string.Empty;

        public string CertificationTypeKey { get; set; } = string.Empty;

        public string CertificationName { get; set; } = string.Empty;

        public string? CertificateNumber { get; set; }

        public string? IssuingAuthority { get; set; }

        public string? IssueDate { get; set; }

        public string? ExpiryDate { get; set; }

        public string Status { get; set; } = string.Empty;

        public string FileName { get; set; } = string.Empty;

        public long? FileSize { get; set; }

        public string UploadedAt { get; set; } = string.Empty;

        /// <summary>
        /// A fetchable URL for the attachment: a short-lived SAS URL for Azure-stored files, or a
        /// <c>data:</c> URL when the bytes are inlined from the database.
        /// </summary>
        public string? FileUrl { get; set; }

        public string? ContentType { get; set; }

        /// <summary>True when the worker's account has already been activated and is visible on the marketplace.</summary>
        public bool IsAccountActive { get; set; }

        public bool IsLatestAttempt { get; set; }

        public bool ReplacementRequired { get; set; }
    }
}
