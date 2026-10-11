// <copyright file="BillingPlanResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response.Billing
{
    using Vettly.Enums;

    /// <summary>
    /// Billing plan details returned in plan listings and embedded in subscription/access responses.
    /// </summary>
    public class BillingPlanResponseDto
    {
        public int Id { get; set; }

        public string Code { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public BillingPlanType PlanType { get; set; }

        public int? DurationDays { get; set; }

        public int? CreditAmount { get; set; }

        public int? ViewCreditAmount { get; set; }

        public int? HireCreditAmount { get; set; }

        public decimal Price { get; set; }

        public string Currency { get; set; } = string.Empty;

        public bool IsRecurring { get; set; }

        public bool IsActive { get; set; }

        public int DisplayOrder { get; set; }
    }
}
