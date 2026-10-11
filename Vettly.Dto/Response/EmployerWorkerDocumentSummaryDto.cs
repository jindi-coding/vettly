// <copyright file="EmployerWorkerDocumentSummaryDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response;

using Vettly.Enums;

/// <summary>
/// Employer-facing worker document verification summary. It intentionally excludes raw file content and file paths.
/// </summary>
public class EmployerWorkerDocumentSummaryDto
{
    public int DocumentId { get; set; }

    public DocumentType DocumentType { get; set; }

    public VerificationStatus VerificationStatus { get; set; }

    public DateTime? VerifiedAt { get; set; }

    public DateTime? ExpiresAt { get; set; }

    public string MaskedDocumentReference { get; set; } = string.Empty;

    public bool IsLatestAttempt { get; set; }
}
