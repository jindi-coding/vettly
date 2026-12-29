// <copyright file="LoginWithPasswordRequestValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;

    public class LoginWithPasswordRequestValidator : AbstractValidator<LoginWithPasswordRequest>
    {
        public LoginWithPasswordRequestValidator()
        {
            this.RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            this.RuleFor(x => x.Password)
                .NotEmpty();
        }
    }
}
