// <copyright file="HireRequestDecisionDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;

    public class HireRequestDecisionDtoValidator : AbstractValidator<HireRequestDecisionDto>
    {
        public HireRequestDecisionDtoValidator()
        {
            this.RuleFor(x => x.Reason).MaximumLength(500);
            this.RuleFor(x => x.Notes).MaximumLength(1000);
        }
    }
}
