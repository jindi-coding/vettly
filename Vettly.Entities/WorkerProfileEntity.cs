// <copyright file="WorkerProfileEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Account;
    using Vettly.Entities.Common;
    using Vettly.Enums;

    /// <summary>
    /// Represents a worker's profile containing personal information, status flags,
    /// nationality, and navigation to occupations, documents, and addresses.
    /// </summary>
    [Table("Profile")]
    public class WorkerProfileEntity : BaseEntity
    {
        /// <summary>
        /// Worker's first name.
        /// </summary>
        public required string FirstName { get; set; }

        /// <summary>
        /// Worker's last name.
        /// </summary>
        public required string LastName { get; set; }

        /// <summary>
        /// South African identity number; empty if the worker is a foreign national.
        /// </summary>
        public string IdentityNumber { get; set; } = string.Empty;

        /// <summary>
        /// Passport number; empty if the worker uses an identity number.
        /// </summary>
        public string PassportNumber { get; set; } = string.Empty;

        /// <summary>
        /// Country where the worker currently lives.
        /// </summary>
        public int CurrentCountryId { get; set; }

        /// <summary>
        /// Country where the worker wants to work.
        /// </summary>
        public int WorkCountryId { get; set; }

        /// <summary>
        /// Whether the worker has a South African identity number.
        /// </summary>
        public bool HasSouthAfricanId { get; set; }

        /// <summary>
        /// Whether the worker's profile is visible to employers in search results.
        /// </summary>
        public bool IsVisible { get; set; } = false;

        /// <summary>
        /// Whether the worker is currently available for hire.
        /// </summary>
        public bool IsAvailable { get; set; } = false;

        /// <summary>
        /// Total years of work experience declared by the worker.
        /// </summary>
        public int YearsExperience { get; set; }

        /// <summary>
        /// Current publish / moderation status of the profile.
        /// </summary>
        public ProfileStatus Status { get; set; } = ProfileStatus.Deactivated;

        /// <summary>
        /// Worker's onboarding workflow state (e.g. Draft, Submitted, Verified).
        /// </summary>
        public WorkerStatus WorkerStatus { get; set; } = WorkerStatus.Draft;

        /// <summary>
        /// Percentage (0–100) reflecting how complete the worker's profile is.
        /// </summary>
        public int CompletenessPercentage { get; set; }

        /// <summary>
        /// UTC timestamp when the worker submitted their profile for onboarding review.
        /// </summary>
        public DateTime? OnboardingSubmittedAt { get; set; }

        /// <summary>
        /// Foreign key to the worker's nationality country.
        /// </summary>
        public required int NationalityId { get; set; }

        /// <summary>
        /// Navigation property to the nationality country.
        /// </summary>
        [ForeignKey(nameof(NationalityId))]
        public required virtual CountryEntity Nationality { get; set; }

        /// <summary>
        /// Foreign key to the application user account that owns this profile.
        /// </summary>
        public required string UserId { get; set; }

        /// <summary>
        /// Navigation property to the application user.
        /// </summary>
        [ForeignKey(nameof(UserId))]
        public required virtual ApplicationUserEntity User { get; set; }

        /// <summary>
        /// Occupations the worker has registered and been verified for.
        /// </summary>
        public ICollection<ProfileOccupationEntity> Occupations { get; set; } = [];

        /// <summary>
        /// Verification documents uploaded by the worker.
        /// </summary>
        public ICollection<ProfileDocumentEntity> Documents { get; set; } = [];

        /// <summary>
        /// Physical or work addresses associated with the worker.
        /// </summary>
        public ICollection<AddressEntity> Addresses { get; set; } = [];

        /// <summary>
        /// Records of employers who have unlocked (paid to view) this worker's contact details.
        /// </summary>
        public ICollection<ProfileUnlockEntity> UnlockedByProviders { get; set; } = [];
    }
}
