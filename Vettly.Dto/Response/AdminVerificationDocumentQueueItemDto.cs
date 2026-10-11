// <copyright file="AdminVerificationDocumentQueueItemDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Admin verification document queue row.
    /// </summary>
    public class AdminVerificationDocumentQueueItemDto
    {
        public int ProfileDocumentId { get; set; }

        public int? VerificationId { get; set; }

        public int WorkerProfileId { get; set; }

        public string WorkerName { get; set; } = string.Empty;

        public string DocumentType { get; set; } = string.Empty;

        public string FileName { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public DateTime SubmittedAt { get; set; }

        public DateTime? ExpiresAt { get; set; }

        public string PriorityLabel { get; set; } = "Normal";

        /// <summary>True when the worker's account has already been activated and is visible on the marketplace.</summary>
        public bool IsAccountActive { get; set; }

        public bool IsLatestAttempt { get; set; }

        public bool ReplacementRequired { get; set; }
    }
}
