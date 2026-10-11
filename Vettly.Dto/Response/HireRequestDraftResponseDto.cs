// <copyright file="HireRequestDraftResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response;

using System.Text.Json;

/// <summary>
/// Represents a saved hire request draft returned to the employer.
/// </summary>
public class HireRequestDraftResponseDto
{
    public int Id { get; set; }

    public string WorkerProfileId { get; set; } = string.Empty;

    public int? OccupationCategoryId { get; set; }

    public string? OccupationSlug { get; set; }

    /// <summary>The wizard step at which this draft was last saved.</summary>
    public string CurrentStep { get; set; } = string.Empty;

    /// <summary>Deserialized wizard form state.</summary>
    public JsonElement DraftData { get; set; }

    public DateTime? ExpiresAt { get; set; }
}
