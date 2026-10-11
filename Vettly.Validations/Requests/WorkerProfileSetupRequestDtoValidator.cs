// <copyright file="WorkerProfileSetupRequestDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;

    public class WorkerProfileSetupRequestDtoValidator : AbstractValidator<WorkerProfileSetupRequestDto>
    {
        public WorkerProfileSetupRequestDtoValidator()
        {
            this.RuleFor(x => x.NationalityId).GreaterThan(0);
            this.RuleFor(x => x.CurrentCountryId).GreaterThan(0);
            this.RuleFor(x => x.WorkCountryId).GreaterThan(0);
            this.RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
            this.RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
            this.RuleFor(x => x.PhoneNumber).NotEmpty().MinimumLength(6).MaximumLength(40);
            this.RuleFor(x => x.IdentityNumber).MaximumLength(50);
            this.RuleFor(x => x.PassportNumber).MaximumLength(50);
            this.When(x => x.HasSouthAfricanId, () =>
            {
                this.RuleFor(x => x.IdentityNumber)
                    .NotEmpty()
                    .WithMessage("Identity number is required when HasSouthAfricanId is true.");
            });
            this.When(x => !x.HasSouthAfricanId, () =>
            {
                this.RuleFor(x => x.PassportNumber)
                    .NotEmpty()
                    .WithMessage("Passport number is required when HasSouthAfricanId is false.");
            });
            this.RuleFor(x => x.YearsExperience).InclusiveBetween(0, 60);
        }
    }
}
