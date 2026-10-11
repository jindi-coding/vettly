// <copyright file="StartIdentityVerificationRequestDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;

    public class StartIdentityVerificationRequestDtoValidator : AbstractValidator<StartIdentityVerificationRequestDto>
    {
        public StartIdentityVerificationRequestDtoValidator()
        {
            this.RuleFor(x => x.SubjectId).GreaterThan(0);
        }
    }
}
