// <copyright file="EmployerProfileRequestDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;
    using Vettly.Enums;

    /// <summary>
    /// Validates the employer onboarding profile request, applying type-specific rules based on EmployerType.
    /// </summary>
    public class EmployerProfileRequestDtoValidator : AbstractValidator<EmployerProfileRequestDto>
    {
        public EmployerProfileRequestDtoValidator()
        {
            this.RuleFor(x => x.EmployerType).IsInEnum();

            this.When(x => x.EmployerType == EmployerType.Individual, () =>
            {
                this.RuleFor(x => x.FirstName).NotEmpty().MinimumLength(2).MaximumLength(100);
                this.RuleFor(x => x.LastName).NotEmpty().MinimumLength(2).MaximumLength(100);
                this.RuleFor(x => x.PhoneNumber).NotEmpty().MinimumLength(6).MaximumLength(40);
                this.RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
                this.RuleFor(x => x.Address).NotEmpty().MinimumLength(5).MaximumLength(256);
                this.RuleFor(x => x.IdentityNumber)
                    .NotEmpty()
                    .Matches(@"^\d{13}$")
                    .WithMessage("Identity number must be a 13-digit South African ID.")
                    .When(x => x.HasSouthAfricanId);
                this.RuleFor(x => x.PassportNumber)
                    .NotEmpty()
                    .MaximumLength(50)
                    .When(x => !x.HasSouthAfricanId);
            });

            this.When(x => x.EmployerType == EmployerType.Company, () =>
            {
                this.RuleFor(x => x.CompanyName).NotEmpty().MinimumLength(2).MaximumLength(160);
                this.RuleFor(x => x.RegistrationNumber).NotEmpty().MaximumLength(80);
                this.RuleFor(x => x.TaxNumber).MaximumLength(80);
                this.RuleFor(x => x.ContactPersonName).NotEmpty().MaximumLength(160);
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
                this.RuleFor(x => x.CompanyPhone).NotEmpty().MinimumLength(6).MaximumLength(40);
                this.RuleFor(x => x.CompanyEmail).NotEmpty().EmailAddress().MaximumLength(256);
                this.RuleFor(x => x.CompanyAddress).NotEmpty().MinimumLength(5).MaximumLength(256);
            });
        }

        private static bool RequiresDirectorIdentity(EmployerProfileRequestDto request)
        {
            return !string.IsNullOrWhiteSpace(request.DirectorFirstName) ||
                !string.IsNullOrWhiteSpace(request.DirectorLastName) ||
                !string.IsNullOrWhiteSpace(request.DirectorIdentityNumber) ||
                !string.IsNullOrWhiteSpace(request.DirectorPassportNumber);
        }
    }
}
