// <copyright file="ChangeSubscriptionPlanRequestDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;

    public class ChangeSubscriptionPlanRequestDtoValidator : AbstractValidator<ChangeSubscriptionPlanRequestDto>
    {
        public ChangeSubscriptionPlanRequestDtoValidator()
        {
            this.RuleFor(x => x.SubscriptionPlanId).GreaterThan(0);
            this.RuleFor(x => x.IdempotencyKey).NotEmpty();
        }
    }
}
