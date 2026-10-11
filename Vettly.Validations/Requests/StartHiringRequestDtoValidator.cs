// <copyright file="StartHiringRequestDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;

    public class StartHiringRequestDtoValidator : AbstractValidator<StartHiringRequestDto>
    {
        public StartHiringRequestDtoValidator()
        {
            this.RuleFor(x => x.TermsSummary).MaximumLength(1000);
        }
    }
}
