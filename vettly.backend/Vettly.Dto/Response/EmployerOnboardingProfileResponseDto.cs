// <copyright file="EmployerOnboardingProfileResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    using Vettly.Enums;

    /// <summary>
    /// Employer onboarding profile returned by GET/PUT /employers/profile.
    /// </summary>
    public class EmployerOnboardingProfileResponseDto
    {
        public EmployerType EmployerType { get; set; }

        // Individual fields
        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public bool HasSouthAfricanId { get; set; } = true;

        public string IdentityNumber { get; set; } = string.Empty;

        public string PassportNumber { get; set; } = string.Empty;

        // Company fields
        public string CompanyName { get; set; } = string.Empty;

        public string RegistrationNumber { get; set; } = string.Empty;

        public string TaxNumber { get; set; } = string.Empty;

        public string ContactPersonName { get; set; } = string.Empty;

        public string DirectorFirstName { get; set; } = string.Empty;

        public string DirectorLastName { get; set; } = string.Empty;

        public bool DirectorHasSouthAfricanId { get; set; } = true;

        public string DirectorIdentityNumber { get; set; } = string.Empty;

        public string DirectorPassportNumber { get; set; } = string.Empty;

        public string CompanyPhone { get; set; } = string.Empty;

        public string CompanyEmail { get; set; } = string.Empty;

        public string CompanyAddress { get; set; } = string.Empty;
    }
}
