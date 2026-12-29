// <copyright file="AdminUpdateBillingPlanRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests.Billing;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Admin request to update mutable fields of an existing billing plan. Null properties are ignored.
/// </summary>
public class AdminUpdateBillingPlanRequestDto
{
    [MaxLength(120)]
    public string? Name { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    public int? DurationDays { get; set; }

    public int? CreditAmount { get; set; }

    public int? ViewCreditAmount { get; set; }

    public int? HireCreditAmount { get; set; }

    [Range(0, double.MaxValue)]
    public decimal? Price { get; set; }

    public int? DisplayOrder { get; set; }

    [MaxLength(1000)]
    public string? Metadata { get; set; }
}
