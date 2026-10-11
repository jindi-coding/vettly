// <copyright file="EmployerSubscriptionStatusDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Brief summary of an employer's active subscription status embedded in plan listings.
    /// </summary>
    public class EmployerSubscriptionStatusDto
    {
        /// <summary>Gets or sets the identifier of the active subscription plan.</summary>
        public int PlanId { get; set; }

        /// <summary>Gets or sets the display name of the active plan.</summary>
        public string PlanName { get; set; } = string.Empty;

        /// <summary>Gets or sets the human-readable status label (e.g., "Active", "Expired").</summary>
        public string Status { get; set; } = string.Empty;

        /// <summary>Gets or sets the UTC date the subscription auto-renews, if applicable.</summary>
        public DateTime? RenewsAt { get; set; }

        /// <summary>Gets or sets the UTC date the subscription expires.</summary>
        public DateTime? ExpiresAt { get; set; }
    }
}
