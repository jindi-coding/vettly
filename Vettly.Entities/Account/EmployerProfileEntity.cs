// <copyright file="EmployerProfileEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities.Account
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;
    using Vettly.Enums;

    /// <summary>
    /// Stores company and access metadata for an employer account.
    /// </summary>
    [Table("EmployerProfile")]
    public class EmployerProfileEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets foreign key to the application user who owns this employer profile.
        /// </summary>
        public required string UserId { get; set; }

        /// <summary>
        /// Gets or sets navigation property to the associated application user.
        /// </summary>
        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUserEntity User { get; set; } = null!;

        /// <summary>
        /// Gets or sets indicates whether this employer is an individual or a registered company.
        /// </summary>
        public EmployerType EmployerType { get; set; } = EmployerType.Individual;

        // Individual fields

        /// <summary>Gets or sets first name of the individual employer.</summary>
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        /// <summary>Gets or sets last name of the individual employer.</summary>
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        /// <summary>Gets or sets contact phone number of the individual employer.</summary>
        [MaxLength(40)]
        public string PhoneNumber { get; set; } = string.Empty;

        /// <summary>Gets or sets email address of the individual employer.</summary>
        [MaxLength(256)]
        public string Email { get; set; } = string.Empty;

        /// <summary>Gets or sets physical or postal address of the individual employer.</summary>
        [MaxLength(256)]
        public string Address { get; set; } = string.Empty;

        /// <summary>Gets or sets a value indicating whether whether the individual employer has a South African identity number.</summary>
        public bool HasSouthAfricanId { get; set; }

        /// <summary>Gets or sets south African identity number for individual employer verification.</summary>
        [MaxLength(50)]
        public string IdentityNumber { get; set; } = string.Empty;

        /// <summary>Gets or sets passport number for individual employer verification when no South African ID is available.</summary>
        [MaxLength(50)]
        public string PassportNumber { get; set; } = string.Empty;

        // Company fields

        /// <summary>Gets or sets registered trading name of the company.</summary>
        public string CompanyName { get; set; } = string.Empty;

        /// <summary>Gets or sets company registration number issued by the relevant authority.</summary>
        public string RegistrationNumber { get; set; } = string.Empty;

        /// <summary>Gets or sets vAT registration number of the company.</summary>
        public string VatNumber { get; set; } = string.Empty;

        /// <summary>Gets or sets tax reference number of the company.</summary>
        [MaxLength(80)]
        public string TaxNumber { get; set; } = string.Empty;

        /// <summary>Gets or sets full name of the primary contact person at the company.</summary>
        [MaxLength(160)]
        public string ContactPersonName { get; set; } = string.Empty;

        /// <summary>Gets or sets first name of the director or authorised representative to verify.</summary>
        [MaxLength(100)]
        public string DirectorFirstName { get; set; } = string.Empty;

        /// <summary>Gets or sets last name of the director or authorised representative to verify.</summary>
        [MaxLength(100)]
        public string DirectorLastName { get; set; } = string.Empty;

        /// <summary>Gets or sets a value indicating whether whether the director or authorised representative has a South African ID.</summary>
        public bool DirectorHasSouthAfricanId { get; set; } = true;

        /// <summary>Gets or sets south African ID number for the director or authorised representative.</summary>
        [MaxLength(50)]
        public string DirectorIdentityNumber { get; set; } = string.Empty;

        /// <summary>Gets or sets passport number for a foreign director or authorised representative.</summary>
        [MaxLength(50)]
        public string DirectorPassportNumber { get; set; } = string.Empty;

        /// <summary>Gets or sets official email address of the company.</summary>
        public string CompanyEmail { get; set; } = string.Empty;

        /// <summary>Gets or sets phone number of the company.</summary>
        public string CompanyPhone { get; set; } = string.Empty;

        /// <summary>Gets or sets physical address of the company.</summary>
        [MaxLength(256)]
        public string CompanyAddress { get; set; } = string.Empty;

        /// <summary>Gets or sets company website URL.</summary>
        public string WebsiteUrl { get; set; } = string.Empty;

        /// <summary>Gets or sets first line of the company's street address.</summary>
        public string AddressLine1 { get; set; } = string.Empty;

        /// <summary>Gets or sets second line of the company's street address (optional).</summary>
        public string AddressLine2 { get; set; } = string.Empty;

        /// <summary>Gets or sets city where the company is located.</summary>
        public string City { get; set; } = string.Empty;

        /// <summary>Gets or sets province or state where the company is located.</summary>
        public string Province { get; set; } = string.Empty;

        /// <summary>Gets or sets postal code of the company's address.</summary>
        public string PostalCode { get; set; } = string.Empty;

        /// <summary>Gets or sets brief description of the company and its services.</summary>
        public string CompanyDescription { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets current lifecycle status of the employer account (e.g. Registered, Active, Suspended).
        /// </summary>
        public EmployerLifecycleStatus LifecycleStatus { get; set; } = EmployerLifecycleStatus.Registered;

        /// <summary>
        /// Gets or sets subscription tier the employer is enrolled in, if any.
        /// </summary>
        public SubscriptionTier? SubscriptionTier { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether whether the employer has a vehicle registered on the platform.
        /// </summary>
        public bool HasVehicle { get; set; } = false;

        /// <summary>
        /// Gets or sets a value indicating whether whether the employer is actively seeking workers.
        /// </summary>
        public bool IsLookingForWorkers { get; set; } = false;

        /// <summary>
        /// Gets or sets total number of worker profiles the employer has accessed.
        /// </summary>
        public int ProfileAccessCount { get; set; } = 0;

        /// <summary>
        /// Gets or sets timestamp when the employer registered on the platform.
        /// </summary>
        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets or sets timestamp when the company profile was completed; null if incomplete.
        /// </summary>
        public DateTime? CompanyProfileCompletedAt { get; set; }

        /// <summary>
        /// Gets or sets timestamp when the employer became eligible to purchase a subscription.
        /// </summary>
        public DateTime? SubscriptionEligibleAt { get; set; }

        /// <summary>
        /// Gets or sets timestamp when full hiring access was granted to the employer.
        /// </summary>
        public DateTime? HiringAccessGrantedAt { get; set; }

        /// <summary>
        /// Gets or sets collection of legacy subscriptions associated with this employer.
        /// </summary>
        public virtual ICollection<SubscriptionEntity> Subscriptions { get; set; } = [];

        /// <summary>
        /// Gets or sets collection of worker profile unlocks purchased by this employer.
        /// </summary>
        public virtual ICollection<ProfileUnlockEntity> ProfileUnlocks { get; set; } = [];

        /// <summary>
        /// Gets or sets collection of billing-plan subscriptions associated with this employer.
        /// </summary>
        public virtual ICollection<EmployerSubscriptionEntity> EmployerSubscriptions { get; set; } = [];
    }
}
