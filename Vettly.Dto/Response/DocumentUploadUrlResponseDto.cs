// <copyright file="DocumentUploadUrlResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Returned by every "request an upload URL" endpoint (worker/employer/vehicle documents,
    /// certifications). The client must PUT the file directly to <see cref="UploadUrl"/> with header
    /// <c>x-ms-blob-type: BlockBlob</c>, then call the matching completion endpoint with
    /// <see cref="DocumentId"/>. Never includes the storage account connection string or key.
    /// </summary>
    public class DocumentUploadUrlResponseDto
    {
        /// <summary>The id of the created document record; pass this to the completion/delete/download-url endpoints.</summary>
        public int DocumentId { get; set; }

        /// <summary>The blob name (object key) the file will be stored under. Informational only.</summary>
        public string BlobName { get; set; } = string.Empty;

        /// <summary>The full SAS URL to PUT the file to. Treat as a secret — do not log.</summary>
        public string UploadUrl { get; set; } = string.Empty;

        /// <summary>UTC instant the SAS URL stops being valid.</summary>
        public DateTime ExpiresAt { get; set; }
    }
}
