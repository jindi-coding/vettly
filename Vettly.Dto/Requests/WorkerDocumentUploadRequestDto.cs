// <copyright file="WorkerDocumentUploadRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    using Vettly.Enums;

    /// <summary>
    /// Metadata supplied with a worker document upload.
    /// </summary>
    public class WorkerDocumentUploadRequestDto
    {
        public DocumentType DocumentType { get; set; }

        public DateTime? ExpiresAt { get; set; }

        /// <summary>The original file name supplied by the client, used to derive the blob extension.</summary>
        public required string FileName { get; set; }

        /// <summary>The declared MIME content type the client will upload with.</summary>
        public required string ContentType { get; set; }

        /// <summary>The declared file size in bytes.</summary>
        public required long FileSize { get; set; }
    }
}
