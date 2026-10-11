// <copyright file="VerifyWorkerIdentityRequestValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;

    public sealed class VerifyWorkerIdentityRequestValidator : AbstractValidator<VerifyWorkerIdentityRequest>
    {
        public VerifyWorkerIdentityRequestValidator()
        {
            this.RuleFor(model => model.ProfileId)
                .GreaterThan(0)
                .WithMessage("ProfileId is required.");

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
