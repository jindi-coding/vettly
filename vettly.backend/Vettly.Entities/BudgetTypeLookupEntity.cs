// <copyright file="BudgetTypeLookupEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities;

using System.ComponentModel.DataAnnotations.Schema;
using Vettly.Entities.Common;

/// <summary>
/// Lookup table defining the available budget types an employer may choose when submitting a hire request
/// (e.g. "Hourly", "Monthly", "Fixed Price").
/// </summary>
[Table("BudgetTypeLookup")]
public class BudgetTypeLookupEntity : BaseEntity
{
    /// <summary>
    /// Human-readable display name of the budget type.
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// URL-friendly slug identifying the budget type (e.g. "hourly", "monthly", "fixed").
    /// </summary>
    public required string Slug { get; set; }

    /// <summary>
    /// Ordering hint for rendering options in a sorted list.
    /// </summary>
    public int SortOrder { get; set; }
}
