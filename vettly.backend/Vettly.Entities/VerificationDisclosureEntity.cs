// <copyright file="VerificationDisclosureEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities;

using System.ComponentModel.DataAnnotations.Schema;
using Vettly.Entities.Common;

/// <summary>
/// Records an authorised employer disclosure of worker verification information.
/// </summary>
[Table("VerificationDisclosure")]
public class VerificationDisclosureEntity : BaseEntity
{
    public int WorkerProfileId { get; set; }

    public string EmployerUserId { get; set; } = string.Empty;

    public int? VerificationRecordId { get; set; }

    public int? DocumentId { get; set; }

    public string DisclosureType { get; set; } = string.Empty;

    public string Purpose { get; set; } = string.Empty;

    public bool WorkerConsented { get; set; }

    public DateTime? ConsentedAt { get; set; }

    public DateTime DisclosedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ExpiresAt { get; set; }

    public string DisclosedByUserId { get; set; } = string.Empty;
}
