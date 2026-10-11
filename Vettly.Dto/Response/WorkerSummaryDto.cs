// <copyright file="WorkerSummaryDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    using Vettly.Enums;

    /// <summary>
    /// Privacy-safe worker summary for marketplace discovery.
    /// </summary>
    public class WorkerSummaryDto
    {
        public string Id { get; set; } = string.Empty;

        public int ProfileId { get; set; }

        public string DisplayName { get; set; } = string.Empty;

        public string MaskedName { get; set; } = string.Empty;

        public string PrimaryOccupation { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string Province { get; set; } = string.Empty;

        public int YearsExperience { get; set; }

        public bool IsAvailable { get; set; }

        public WorkerStatus WorkerStatus { get; set; }

        public VerificationStatus BestVerificationStatus { get; set; }

        public string VerificationStatus { get; set; } = string.Empty;

        public decimal DemandScore { get; set; }

        public decimal TrustScore { get; set; }

        public decimal SuggestedHourlyRate { get; set; }

        public List<string> Occupations { get; set; } = [];

        public bool CanViewPrivateData { get; set; }

        public bool IsUnlocked { get; set; }
    }
}
