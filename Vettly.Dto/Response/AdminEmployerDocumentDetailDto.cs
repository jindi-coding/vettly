// <copyright file="AdminEmployerDocumentDetailDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    public class AdminEmployerDocumentDetailDto
    {
        public int Id { get; set; }

        public int EmployerProfileId { get; set; }

        public string EmployerName { get; set; } = string.Empty;

        public string DocumentType { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public DateTime UploadedAt { get; set; }

        public DateTime? ReviewedAt { get; set; }

        public string DownloadUrl { get; set; } = string.Empty;

        public string? RejectionReason { get; set; }

        public string? ReviewedByAdminId { get; set; }
    }
}
