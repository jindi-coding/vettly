// <copyright file="VerificationProviderResult.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services.Verification
{
    using Vettly.Enums;

    public sealed class VerificationProviderResult
    {
        public bool Success { get; set; }

        public string Status { get; set; } = string.Empty;

        public int? HttpStatusCode { get; set; }

        public string? RequestId { get; set; }

        public string? TransactionId { get; set; }

        public string? Message { get; set; }

        public string RawJson { get; set; } = string.Empty;

        public bool IsTemporaryFailure { get; set; }

        public decimal? ConfidenceScore { get; set; }

        public decimal? RemainingCredits { get; set; }

        /// <summary>The Home Affairs ID-number match status ("MATCH"/"NO_MATCH"/etc.), when returned by a <c>home_affairs_real_time_idv</c> check.</summary>
        public string? IdNoMatchStatus { get; set; }

        /// <summary>The Home Affairs first name(s), when returned by a <c>home_affairs_real_time_idv</c> check.</summary>
        public string? FirstNames { get; set; }

        /// <summary>The Home Affairs surname, when returned by a <c>home_affairs_real_time_idv</c> check.</summary>
        public string? SurName { get; set; }

        /// <summary>The Home Affairs date of birth, when returned by a <c>home_affairs_real_time_idv</c> check.</summary>
        public DateTime? Dob { get; set; }

        /// <summary>The Home Affairs gender, when returned by a <c>home_affairs_real_time_idv</c> check.</summary>
        public string? Gender { get; set; }

        /// <summary>The Home Affairs citizenship, when returned by a <c>home_affairs_real_time_idv</c> check.</summary>
        public string? Citizenship { get; set; }

        /// <summary>The Home Affairs identity document type, when returned by a <c>home_affairs_real_time_idv</c> check.</summary>
        public string? IdentityDocumentType { get; set; }

        /// <summary>Whether Home Affairs has flagged this identity number as blocked, when returned by a <c>home_affairs_real_time_idv</c> check.</summary>
        public bool? IdBlocked { get; set; }

        /// <summary>The alive/deceased fact returned alongside identity data by a <c>home_affairs_real_time_idv</c> check.</summary>
        public LifeStatus? LifeStatus { get; set; }

        /// <summary>The recorded date of death, when Home Affairs reports the subject as deceased.</summary>
        public DateTime? DeceasedDate { get; set; }
    }
}
