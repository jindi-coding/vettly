// <copyright file="VerifySubjectIdentityRequestValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;
    using Vettly.Enums;

    public sealed class VerifySubjectIdentityRequestValidator : AbstractValidator<VerifySubjectIdentityRequest>
    {
        public VerifySubjectIdentityRequestValidator()
        {
            this.RuleFor(model => model.SubjectType)
                .Must(subjectType => subjectType is VerificationSubjectType.Worker or VerificationSubjectType.EmployerIndividual)
                .WithMessage("SubjectType must be Worker or EmployerIndividual.");

            this.RuleFor(model => model.SubjectId)
                .GreaterThan(0)
                .WithMessage("SubjectId is required.");

            this.RuleFor(model => model.IdNumber)
                .NotEmpty()
                .WithMessage("IdNumber is required.")
                .MaximumLength(50)
                .WithMessage("IdNumber must be 50 characters or fewer.");

            this.RuleFor(model => model.SelfieReference)
                .MaximumLength(500)
                .WithMessage("SelfieReference must be 500 characters or fewer.");
        }
    }
}
