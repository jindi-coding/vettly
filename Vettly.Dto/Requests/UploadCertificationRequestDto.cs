// <copyright file="UploadCertificationRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    /// <summary>
    /// Metadata accompanying a request to upload a worker certification document via the direct-to-Azure-Blob
    /// SAS flow. Submitted as a JSON body; the file bytes themselves never pass through the API.
    /// </summary>
    public class UploadCertificationRequestDto
    {
        /// <summary>Registry key identifying the certification type, e.g. "wireman-license".</summary>
        public required string CertificationTypeKey { get; set; }

        /// <summary>Technical occupation this certification belongs to, e.g. "electrician".</summary>
        public required string OccupationSlug { get; set; }

        /// <summary>Reference number printed on the certificate, if available.</summary>
        public string? CertificateNumber { get; set; }

        /// <summary>Date the certification was issued.</summary>
        public DateTime? IssueDate { get; set; }

        /// <summary>Date the certification expires; omit if the certification does not expire.</summary>
        public DateTime? ExpiryDate { get; set; }

        /// <summary>The original file name supplied by the client.</summary>
        public required string FileName { get; set; }

        /// <summary>The declared MIME content type of the file to be uploaded.</summary>
        public required string ContentType { get; set; }

        /// <summary>The declared file size in bytes.</summary>
        public required long FileSize { get; set; }
    }
}
