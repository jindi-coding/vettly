// <copyright file="DocumentUploadPolicy.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service.Storage
{
    /// <summary>
    /// Single source of truth for document upload validation (file name, content type, size) and blob
    /// naming, shared by every SAS-based upload flow (worker documents, employer documents, vehicle
    /// documents, certifications). Mirrors the limits enforced by <see cref="DocumentStorageService"/>
    /// for the legacy synchronous upload path so both flows accept the same file types.
    /// </summary>
    public static class DocumentUploadPolicy
    {
        /// <summary>The maximum accepted document size in bytes (10 MB).</summary>
        public const int MaxDocumentBytes = 10 * 1024 * 1024;

        private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            "application/pdf",
            "image/jpeg",
            "image/png",
        };

        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".pdf",
            ".jpg",
            ".jpeg",
            ".png",
        };

        /// <summary>
        /// Validates declared upload metadata before a SAS URL is issued. This cannot inspect file bytes
        /// (the API never receives them for a direct-to-blob upload) — it only checks what the client
        /// declares. <see cref="IsAllowedContentType"/> is used again at completion time against the
        /// content type Azure actually recorded on the blob.
        /// </summary>
        /// <param name="fileName">The original file name supplied by the client.</param>
        /// <param name="contentType">The declared MIME content type.</param>
        /// <param name="fileSize">The declared file size in bytes.</param>
        /// <returns>An error message if validation fails; otherwise null.</returns>
        public static string? Validate(string fileName, string contentType, long fileSize)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(contentType))
            {
                return "A file name and content type are required.";
            }

            if (fileSize <= 0 || fileSize > MaxDocumentBytes)
            {
                return "Uploaded documents must be between 1 byte and 10 MB.";
            }

            if (!IsAllowedContentType(contentType))
            {
                return "Only PDF, JPEG, and PNG documents are supported.";
            }

            var extension = Path.GetExtension(fileName);
            if (!AllowedExtensions.Contains(extension))
            {
                return "The uploaded document extension is not supported.";
            }

            return null;
        }

        /// <summary>
        /// Returns whether the given content type is one of the allowed document types. Used both
        /// pre-upload (against the declared content type) and post-upload (against the content type
        /// Azure recorded on the blob).
        /// </summary>
        public static bool IsAllowedContentType(string contentType) =>
            AllowedContentTypes.Contains(contentType);

        /// <summary>
        /// Builds a safe, unique, non-user-controlled blob name:
        /// <c>{domain}/{ownerId}/{category}/{attachmentId}/{guid}{extension}</c>. The original file name
        /// is never used as the blob key (it is preserved separately as attachment metadata) so it can
        /// never collide, traverse paths, or let one caller overwrite another's document.
        /// </summary>
        /// <param name="domain">Top-level grouping, e.g. <c>workers</c>, <c>employers</c>, <c>vehicles</c>.</param>
        /// <param name="ownerId">The owning profile/vehicle id.</param>
        /// <param name="category">Sub-grouping, e.g. the document type.</param>
        /// <param name="attachmentId">The id of the just-created <c>AttachmentsEntity</c> row, used to keep
        /// the blob traceable to its metadata record without exposing anything guessable.</param>
        /// <param name="fileName">The original file name, used only to derive the extension.</param>
        public static string BuildBlobName(string domain, string ownerId, string category, int attachmentId, string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
            {
                extension = string.Empty;
            }

            return $"{Slug(domain)}/{Slug(ownerId)}/{Slug(category)}/{attachmentId}/{Guid.NewGuid():N}{extension}";
        }

        private static string Slug(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            var chars = value.Trim().ToLowerInvariant().Select(c => char.IsLetterOrDigit(c) ? c : '-');
            var collapsed = new string(chars.ToArray());
            while (collapsed.Contains("--"))
            {
                collapsed = collapsed.Replace("--", "-");
            }

            return collapsed.Trim('-');
        }
    }
}
