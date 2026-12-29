// <copyright file="WorkerVerificationDocumentEvidenceDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response;

using Vettly.Enums;

public class WorkerVerificationDocumentEvidenceDto
{
    public int DocumentId { get; set; }

    public DocumentType DocumentType { get; set; }

    public string Label { get; set; } = string.Empty;

    public VerificationStatus Status { get; set; }

    public DateTime SubmittedAt { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public DateTime? ExpiresAt { get; set; }

    public string MaskedDocumentReference { get; set; } = string.Empty;

    public bool IsLatestAttempt { get; set; }
}
