// <copyright file="AdminCreateBillingPlanRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests.Billing;

using System.ComponentModel.DataAnnotations;
using Vettly.Enums;

/// <summary>
/// Admin request to create a new billing plan with pricing, credits, and display metadata.
/// </summary>
public class AdminCreateBillingPlanRequestDto
{
    [Required]
    [MaxLength(80)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public BillingPlanType PlanType { get; set; }

    public int? DurationDays { get; set; }

    public int? CreditAmount { get; set; }

    public int? ViewCreditAmount { get; set; }

    public int? HireCreditAmount { get; set; }

    [Required]
    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }

    [MaxLength(3)]
    public string Currency { get; set; } = "ZAR";

    public bool IsRecurring { get; set; }

    public int DisplayOrder { get; set; }

    [MaxLength(1000)]
    public string Metadata { get; set; } = string.Empty;
}
