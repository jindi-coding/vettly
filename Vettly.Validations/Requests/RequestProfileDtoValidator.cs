// <copyright file="RequestProfileDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;

    public class RequestProfileDtoValidator : AbstractValidator<RequestProfileDto>
    {
        public RequestProfileDtoValidator()
        {
            this.RuleFor(x => x.IdToken)
                .NotEmpty();

            this.RuleFor(x => x.NationalityId)
                .GreaterThan(0);

            this.RuleFor(x => x.FirstName)
                .NotEmpty()
                .MaximumLength(100);

            this.RuleFor(x => x.LastName)
                .NotEmpty()
                .MaximumLength(100);

            this.RuleFor(x => x.IdentityNumber)
                .MaximumLength(50);

            this.RuleFor(x => x.PassportNumber)
                .MaximumLength(50);
        }
    }
}
