// <copyright file="VerificationConsentRequestDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;

    public class VerificationConsentRequestDtoValidator : AbstractValidator<VerificationConsentRequestDto>
    {
        public VerificationConsentRequestDtoValidator()
        {
            this.RuleFor(x => x.SubjectId).GreaterThan(0);
            this.RuleFor(x => x.ConsentType).NotEmpty().MaximumLength(100);
            this.RuleFor(x => x.TermsVersion).NotEmpty().MaximumLength(80);
        }
    }
}
