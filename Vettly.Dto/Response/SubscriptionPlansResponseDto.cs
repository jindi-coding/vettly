// <copyright file="SubscriptionPlansResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Response containing the available subscription plans and the employer's current subscription, if any.
    /// </summary>
    public class SubscriptionPlansResponseDto
    {
        /// <summary>Gets or sets the list of available subscription plans.</summary>
        public List<SubscriptionPlanDto> Plans { get; set; } = [];

        /// <summary>Gets or sets the employer's currently active subscription, or <see langword="null"/> if no active subscription exists.</summary>
        public EmployerSubscriptionStatusDto? ActiveSubscription { get; set; }
    }
}
