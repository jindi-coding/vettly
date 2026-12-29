// <copyright file="RequestUserDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;
    using Vettly.Enums;

    public class RequestUserDtoValidator : AbstractValidator<RequestUserDto>
    {
        public RequestUserDtoValidator()
        {
            this.RuleFor(x => x.IdToken)
                .NotEmpty();

            this.RuleFor(x => x.UserType)
                .IsInEnum()
                .Must(x => x != UserType.Admin)
                .WithMessage("Admin accounts cannot be selected during public Google authentication.");
        }
    }
}
