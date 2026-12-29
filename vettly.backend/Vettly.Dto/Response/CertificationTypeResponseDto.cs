// <copyright file="CertificationTypeResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Describes a certification type that workers can upload for a given occupation.
    /// </summary>
    public class CertificationTypeResponseDto
    {
        public int Id { get; set; }

        public string Code { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int? OccupationCategoryId { get; set; }

        public int? OccupationId { get; set; }

        public bool IsMandatory { get; set; }

        public bool IsRecommended { get; set; }

        public bool RequiresExpiryDate { get; set; }

        public bool RequiresCertificateNumber { get; set; }

        public string AcceptedFileTypes { get; set; } = string.Empty;

        public int TrustWeightPercent { get; set; }

        public int DisplayOrder { get; set; }

        public string RequirementLevel { get; set; } = "Optional";

        public bool IsUploaded { get; set; }

        public int? UploadedCertificationId { get; set; }

        public string? UploadedStatus { get; set; }

        public DateTime? UploadedAt { get; set; }
    }
}
