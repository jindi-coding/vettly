// <copyright file="CreateEmployerSubscriptionRequestDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Billing
{
    using FluentValidation;
    using Vettly.Dto.Requests.Billing;

    public class CreateEmployerSubscriptionRequestDtoValidator : AbstractValidator<CreateEmployerSubscriptionRequestDto>
    {
        public CreateEmployerSubscriptionRequestDtoValidator()
        {
            this.RuleFor(x => x.BillingPlanId)
                .GreaterThan(0)
                .WithMessage("Billing plan is required.");

            this.RuleFor(x => x.Provider)
                .NotEmpty()
                .MaximumLength(80)
                .WithMessage("Payment provider is required.");

            this.RuleFor(x => x.IdempotencyKey)
                .MaximumLength(120)
                .WithMessage("Idempotency key must not exceed 120 characters.");
        }
    }
}
