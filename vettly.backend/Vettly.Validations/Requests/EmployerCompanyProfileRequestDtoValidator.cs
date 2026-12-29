// <copyright file="EmployerCompanyProfileRequestDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;

    /// <summary>
    /// Validates company profile information required before employer subscription eligibility.
    /// </summary>
    public class EmployerCompanyProfileRequestDtoValidator : AbstractValidator<EmployerCompanyProfileRequestDto>
    {
        public EmployerCompanyProfileRequestDtoValidator()
        {
            this.RuleFor(x => x.CompanyName).NotEmpty().MaximumLength(160);
            this.RuleFor(x => x.RegistrationNumber).NotEmpty().MaximumLength(80);
            this.RuleFor(x => x.CompanyEmail).NotEmpty().EmailAddress().MaximumLength(256);
            this.RuleFor(x => x.CompanyPhone).NotEmpty().MaximumLength(40);
            this.RuleFor(x => x.WebsiteUrl).MaximumLength(250);
            this.RuleFor(x => x.AddressLine1).NotEmpty().MaximumLength(160);
            this.RuleFor(x => x.AddressLine2).MaximumLength(160);
            this.RuleFor(x => x.City).NotEmpty().MaximumLength(100);
            this.RuleFor(x => x.Province).NotEmpty().MaximumLength(100);
            this.RuleFor(x => x.PostalCode).NotEmpty().MaximumLength(20);
            this.RuleFor(x => x.CompanyDescription).MaximumLength(1000);
            this.RuleFor(x => x.DirectorFirstName).MaximumLength(100);
            this.RuleFor(x => x.DirectorLastName).MaximumLength(100);
            this.RuleFor(x => x.DirectorIdentityNumber)
                .NotEmpty()
                .Matches(@"^\d{13}$")
                .WithMessage("Director identity number must be a 13-digit South African ID.")
                .When(x => RequiresDirectorIdentity(x) && x.DirectorHasSouthAfricanId);
            this.RuleFor(x => x.DirectorPassportNumber)
                .NotEmpty()
                .MaximumLength(50)
                .When(x => RequiresDirectorIdentity(x) && !x.DirectorHasSouthAfricanId);
            this.RuleFor(x => x.PreferredSubscriptionTier).IsInEnum().When(x => x.PreferredSubscriptionTier.HasValue);
        }

        private static bool RequiresDirectorIdentity(EmployerCompanyProfileRequestDto request)
        {
            return !string.IsNullOrWhiteSpace(request.DirectorFirstName) ||
                !string.IsNullOrWhiteSpace(request.DirectorLastName) ||
                !string.IsNullOrWhiteSpace(request.DirectorIdentityNumber) ||
                !string.IsNullOrWhiteSpace(request.DirectorPassportNumber);
        }
    }
}
