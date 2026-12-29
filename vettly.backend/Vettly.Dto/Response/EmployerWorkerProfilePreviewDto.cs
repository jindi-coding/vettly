// <copyright file="EmployerWorkerProfilePreviewDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Worker profile preview returned to an employer, with contact details revealed only when the profile is unlocked.
    /// </summary>
    public class EmployerWorkerProfilePreviewDto
    {
        public string Id { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public string MaskedName { get; set; } = string.Empty;

        public string PrimaryOccupation { get; set; } = string.Empty;

        public List<string> Occupations { get; set; } = [];

        public string City { get; set; } = string.Empty;

        public string Province { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public string VerificationStatus { get; set; } = string.Empty;

        public int YearsExperience { get; set; }

        public bool IsAvailable { get; set; }

        public string AvailabilityLabel { get; set; } = string.Empty;

        public decimal DemandScore { get; set; }

        public decimal TrustScore { get; set; }

        public bool IsUnlocked { get; set; }

        public string? Email { get; set; }

        public string? Phone { get; set; }

        public string MaskedEmail { get; set; } = string.Empty;

        public string MaskedPhone { get; set; } = string.Empty;

        public bool CanUnlock { get; set; }

        public string? UnlockReason { get; set; }

        public decimal UnlockPrice { get; set; }

        public string UnlockCurrency { get; set; } = string.Empty;

        public bool CanSendHireRequest { get; set; }

        public bool HasHireCredits { get; set; } = true;

        public bool HasPendingHireRequest { get; set; }

        public string Summary { get; set; } = string.Empty;

        public bool IsCurrentlyEmployed { get; set; }

        public WorkerCurrentEngagementDto? CurrentEngagement { get; set; }
    }
}
