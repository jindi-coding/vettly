// <copyright file="CreateVerificationPaymentRequestDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;

    public class CreateVerificationPaymentRequestDtoValidator : AbstractValidator<CreateVerificationPaymentRequestDto>
    {
        public CreateVerificationPaymentRequestDtoValidator()
        {
            this.RuleFor(x => x.ProfileOccupationId).GreaterThan(0).When(x => x.ProfileOccupationId.HasValue);
            this.RuleFor(x => x.Provider).MaximumLength(80);
            this.RuleFor(x => x.IdempotencyKey).NotEmpty().MaximumLength(120);
        }
    }
}
