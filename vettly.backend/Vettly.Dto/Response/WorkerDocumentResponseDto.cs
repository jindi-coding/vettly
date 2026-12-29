// <copyright file="WorkerDocumentResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    using Vettly.Enums;

    /// <summary>
    /// Represents an uploaded worker document and its latest moderation state.
    /// </summary>
    public class WorkerDocumentResponseDto
    {
        public int Id { get; set; }

        public DocumentType DocumentType { get; set; }

        public VerificationStatus Status { get; set; }

        public string FileName { get; set; } = string.Empty;

        public string ContentType { get; set; } = string.Empty;

        public int Size { get; set; }

        public DateTime SubmittedAt { get; set; }

        public DateTime? ExpiresAt { get; set; }

        public DateTime? ReviewedAt { get; set; }

        public string ReviewedByAdminId { get; set; } = string.Empty;

        public string RejectionReason { get; set; } = string.Empty;

        public string ExpiryNote { get; set; } = string.Empty;

        public bool ReplacementRequired { get; set; }

        public bool IsLatestAttempt { get; set; }

        public string? FileBase64 { get; set; }

        /// <summary>The blob transport lifecycle state (e.g. PendingUpload, Uploaded, Failed, Deleted).</summary>
        public string UploadStatus { get; set; } = string.Empty;
    }
}
