// <copyright file="SaveHireRequestDraftDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests;

using System.Text.Json;

/// <summary>
/// Employer request to save or update a hire request wizard draft for a specific worker.
/// </summary>
public class SaveHireRequestDraftDto
{
    public string WorkerProfileId { get; set; } = string.Empty;

    public int? ProfileOccupationId { get; set; }

    public int? OccupationCategoryId { get; set; }

    public string? OccupationSlug { get; set; }

    /// <summary>The wizard step name at which this draft was saved.</summary>
    public string CurrentStep { get; set; } = string.Empty;

    /// <summary>Full wizard form state as a JSON object.</summary>
    public JsonElement DraftData { get; set; }
}
