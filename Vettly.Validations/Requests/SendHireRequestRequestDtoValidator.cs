// <copyright file="SendHireRequestRequestDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;

    public class SendHireRequestRequestDtoValidator : AbstractValidator<SendHireRequestRequestDto>
    {
        public SendHireRequestRequestDtoValidator()
        {
            this.RuleFor(x => x.Message).MaximumLength(1000);
            this.RuleFor(x => x.JobTitle).MaximumLength(120);
            this.RuleFor(x => x.StartDate)
                .GreaterThanOrEqualTo(DateTime.UtcNow.Date)
                .When(x => x.StartDate.HasValue);
        }
    }
}
