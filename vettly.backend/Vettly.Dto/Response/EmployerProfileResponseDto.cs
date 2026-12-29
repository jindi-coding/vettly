// <copyright file="EmployerProfileResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    using Vettly.Enums;

    /// <summary>
    /// Employer company profile and onboarding status returned to employer users.
    /// </summary>
    public class EmployerProfileResponseDto
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public string CompanyName { get; set; } = string.Empty;

        public string RegistrationNumber { get; set; } = string.Empty;

        public string VatNumber { get; set; } = string.Empty;

        public string CompanyEmail { get; set; } = string.Empty;

        public string CompanyPhone { get; set; } = string.Empty;

        public string WebsiteUrl { get; set; } = string.Empty;

        public string AddressLine1 { get; set; } = string.Empty;

        public string AddressLine2 { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string Province { get; set; } = string.Empty;

        public string PostalCode { get; set; } = string.Empty;

        public string CompanyDescription { get; set; } = string.Empty;

        public bool HasSouthAfricanId { get; set; }

        public string IdentityNumber { get; set; } = string.Empty;

        public string PassportNumber { get; set; } = string.Empty;

        public string DirectorIdentityNumber { get; set; } = string.Empty;

        public string DirectorPassportNumber { get; set; } = string.Empty;

        public bool DirectorHasSouthAfricanId { get; set; } = true;

        public string DirectorFirstName { get; set; } = string.Empty;

        public string DirectorLastName { get; set; } = string.Empty;

        public EmployerLifecycleStatus LifecycleStatus { get; set; }

        public SubscriptionTier? SubscriptionTier { get; set; }

        public bool HasVehicle { get; set; }

        public bool IsLookingForWorkers { get; set; }

        public DateTime RegisteredAt { get; set; }

        public DateTime? CompanyProfileCompletedAt { get; set; }

        public DateTime? SubscriptionEligibleAt { get; set; }

        public DateTime? HiringAccessGrantedAt { get; set; }
    }
}
