// <copyright file="DocumentRequirementLookupDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    using Vettly.Enums;

    /// <summary>
    /// Lookup entry describing a document type required or accepted during worker onboarding.
    /// </summary>
    public class DocumentRequirementLookupDto
    {
        public required DocumentType DocumentType { get; set; }

        public required string Name { get; set; }

        public string Label { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public bool IsRequired { get; set; }

        public int? OccupationId { get; set; }

        public string OccupationName { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;

        public IReadOnlyCollection<string> AllowedContentTypes { get; set; } =
        [
            "application/pdf",
            "image/jpeg",
            "image/png",
            "image/webp"
        ];

        public long MaxFileSizeBytes { get; set; } = 10 * 1024 * 1024;
    }
}
