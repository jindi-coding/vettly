// <copyright file="EmployerAccessResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Describes what employer marketplace capabilities are currently available and what the next onboarding step is.
    /// </summary>
    public class EmployerAccessResponseDto
    {
        /// <summary>Human-readable access tier: "None", "Browsing", "Full", or "Suspended".</summary>
        public string AccessLevel { get; set; } = string.Empty;

        /// <summary>Current subscription state: "None", "Active", or "Expired".</summary>
        public string SubscriptionStatus { get; set; } = string.Empty;

        /// <summary>Actions the employer can perform right now.</summary>
        public List<EmployerAccessActionDto> AllowedActions { get; set; } = [];

        /// <summary>Actions that are currently unavailable, each with a reason explaining why.</summary>
        public List<EmployerAccessActionDto> BlockedActions { get; set; } = [];

        /// <summary>The single most important next step the employer should take; null when setup is complete.</summary>
        public EmployerAccessActionDto? NextStep { get; set; }

        // Internal state consumed by other services — not part of the public API contract.
        public bool HasCompanyProfile { get; set; }

        public bool HasActiveSubscription { get; set; }

        public bool CanBrowseWorkers { get; set; }

        public bool CanViewWorkerContactDetails { get; set; }

        public bool HasHiringAccess { get; set; }
    }
}
