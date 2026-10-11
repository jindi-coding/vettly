// <copyright file="SensitiveDataAccessLogEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities;

using System.ComponentModel.DataAnnotations.Schema;
using Vettly.Entities.Common;

/// <summary>
/// Append-only record of attempts to access sensitive personal or verification data.
/// </summary>
[Table("SensitiveDataAccessLog")]
public class SensitiveDataAccessLogEntity : BaseEntity
{
    public string UserId { get; set; } = string.Empty;

    public string? TargetUserId { get; set; }

    public int? WorkerProfileId { get; set; }

    public string EntityType { get; set; } = string.Empty;

    public string EntityId { get; set; } = string.Empty;

    public string AccessType { get; set; } = string.Empty;

    public string Purpose { get; set; } = string.Empty;

    public string IpAddress { get; set; } = string.Empty;

    public string UserAgent { get; set; } = string.Empty;

    public bool WasAllowed { get; set; }

    public string? DenialReason { get; set; }
}
