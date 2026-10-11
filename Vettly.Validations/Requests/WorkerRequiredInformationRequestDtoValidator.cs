// <copyright file="WorkerRequiredInformationRequestDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;

    public class WorkerRequiredInformationRequestDtoValidator : AbstractValidator<WorkerRequiredInformationRequestDto>
    {
        public WorkerRequiredInformationRequestDtoValidator()
        {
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
        }
    }
}
