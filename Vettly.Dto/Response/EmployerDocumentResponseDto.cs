// <copyright file="EmployerDocumentResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Uploaded employer business document and its current moderation state.
    /// </summary>
    public class EmployerDocumentResponseDto
    {
        public required int Id { get; set; }

        public required int EmployerProfileId { get; set; }

        public required int DocumentType { get; set; }

        public required string DocumentTypeName { get; set; }

        public required string Status { get; set; }

        public required string FileName { get; set; }

        public required string ContentType { get; set; }

        public required long Size { get; set; }

        public required DateTime UploadedAt { get; set; }

        public DateTime? ExpiresAt { get; set; }

        public bool IsExpired { get; set; }

        public string? RejectionReason { get; set; }

        /// <summary>Physical upload lifecycle state (PendingUpload/Uploaded/Failed/Deleted) of the underlying blob.</summary>
        public string UploadStatus { get; set; } = string.Empty;
    }
}
