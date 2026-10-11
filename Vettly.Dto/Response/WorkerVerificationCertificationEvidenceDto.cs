// <copyright file="WorkerVerificationCertificationEvidenceDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response;

using Vettly.Enums;

public class WorkerVerificationCertificationEvidenceDto
{
    public int CertificationId { get; set; }

    public string OccupationSlug { get; set; } = string.Empty;

    public string CertificationTypeKey { get; set; } = string.Empty;

    public string CertificateName { get; set; } = string.Empty;

    public string? IssuingAuthority { get; set; }

    public string? CertificateNumber { get; set; }

    public CertificationVerificationStatus Status { get; set; }

    public DateTime UploadedAt { get; set; }

    public DateTime? VerifiedAt { get; set; }

    public DateTime? ExpiryDate { get; set; }

    public bool IsLatestAttempt { get; set; }
}
