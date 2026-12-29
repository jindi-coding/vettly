// <copyright file="CreateSubscriptionPaymentRequestDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;

    public class CreateSubscriptionPaymentRequestDtoValidator : AbstractValidator<CreateSubscriptionPaymentRequestDto>
    {
        public CreateSubscriptionPaymentRequestDtoValidator()
        {
            this.RuleFor(x => x)
                .Must(x => x.SubscriptionPlanId > 0 || x.OccupationPricingId > 0)
                .WithMessage("A subscription plan or occupation pricing must be selected.");
            this.RuleFor(x => x.SubscriptionPlanId).GreaterThan(0).When(x => x.OccupationPricingId <= 0);
            this.RuleFor(x => x.OccupationPricingId).GreaterThan(0).When(x => x.SubscriptionPlanId <= 0);
            this.RuleFor(x => x.Tier).NotNull().IsInEnum().When(x => x.SubscriptionPlanId <= 0);
            this.RuleFor(x => x.Provider).MaximumLength(80);
            this.RuleFor(x => x.IdempotencyKey).NotEmpty().MaximumLength(120);
        }
    }
}
