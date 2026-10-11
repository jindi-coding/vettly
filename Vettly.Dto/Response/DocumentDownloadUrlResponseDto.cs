// <copyright file="DocumentDownloadUrlResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Returned by every "get a download URL" endpoint (worker/employer/vehicle documents,
    /// certifications). Read-only SAS, short-lived. Never includes the storage account connection
    /// string or key.
    /// </summary>
    public class DocumentDownloadUrlResponseDto
    {
        /// <summary>The full read-only SAS URL to GET the file from. Treat as a secret — do not log.</summary>
        public string DownloadUrl { get; set; } = string.Empty;

        /// <summary>UTC instant the SAS URL stops being valid.</summary>
        public DateTime ExpiresAt { get; set; }
    }
}
