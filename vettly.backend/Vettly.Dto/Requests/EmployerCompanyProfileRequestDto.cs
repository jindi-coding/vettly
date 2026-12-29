// <copyright file="EmployerCompanyProfileRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    using Vettly.Enums;

    /// <summary>
    /// Company profile information supplied during employer onboarding.
    /// </summary>
    public class EmployerCompanyProfileRequestDto
    {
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

        public string DirectorFirstName { get; set; } = string.Empty;

        public string DirectorLastName { get; set; } = string.Empty;

        public bool DirectorHasSouthAfricanId { get; set; } = true;

        public string DirectorIdentityNumber { get; set; } = string.Empty;

        public string DirectorPassportNumber { get; set; } = string.Empty;

        public SubscriptionTier? PreferredSubscriptionTier { get; set; }

        public bool HasVehicle { get; set; }

        public bool IsLookingForWorkers { get; set; }
    }
}
