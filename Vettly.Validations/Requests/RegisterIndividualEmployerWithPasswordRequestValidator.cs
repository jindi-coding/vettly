// <copyright file="RegisterIndividualEmployerWithPasswordRequestValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;

    public class RegisterIndividualEmployerWithPasswordRequestValidator : AbstractValidator<RegisterIndividualEmployerWithPasswordRequest>
    {
        public RegisterIndividualEmployerWithPasswordRequestValidator()
        {
            this.RuleFor(x => x.FirstName)
                .NotEmpty();

            this.RuleFor(x => x.LastName)
                .NotEmpty();

            this.RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            this.RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(8);

            this.RuleFor(x => x.ConfirmPassword)
                .Equal(x => x.Password)
                .WithMessage("ConfirmPassword must match Password.");
        }
    }
}
