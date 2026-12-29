// <copyright file="BillingPlanListResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response.Billing
{
    using Vettly.Enums;

    /// <summary>
    /// Categorised list of all active billing plans grouped by plan type.
    /// </summary>
    public class BillingPlanListResponseDto
    {
        public List<BillingPlanResponseDto> EmployerPlans { get; set; } = [];

        public List<BillingPlanResponseDto> WorkerPlans { get; set; } = [];

        public List<BillingPlanResponseDto> UnlockPackages { get; set; } = [];

        public List<BillingPlanResponseDto> PremiumSupportPlans { get; set; } = [];
    }
}
