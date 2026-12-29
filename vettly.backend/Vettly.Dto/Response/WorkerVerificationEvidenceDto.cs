// <copyright file="WorkerVerificationEvidenceDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response;

public class WorkerVerificationEvidenceDto
{
    public int WorkerProfileId { get; set; }

    public string WorkerName { get; set; } = string.Empty;

    public string PrimaryOccupation { get; set; } = string.Empty;

    public List<string> Occupations { get; set; } = [];

    public string Location { get; set; } = string.Empty;

    public string WorkerStatus { get; set; } = string.Empty;

    public string ProfileStatus { get; set; } = string.Empty;

    public string OverallStatus { get; set; } = string.Empty;

    public string? IdentityNumber { get; set; }

    public string? PassportNumber { get; set; }

    public bool IsMasked { get; set; }

    public List<WorkerVerificationCheckEvidenceDto> Checks { get; set; } = [];

    public List<WorkerVerificationDocumentEvidenceDto> Documents { get; set; } = [];

    public List<WorkerVerificationCertificationEvidenceDto> Certifications { get; set; } = [];
}
