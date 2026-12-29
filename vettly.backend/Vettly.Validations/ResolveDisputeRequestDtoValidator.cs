// <copyright file="ResolveDisputeRequestDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations
{
    using FluentValidation;
    using Vettly.Dto.Requests;

    /// <summary>
    /// Validates an admin dispute resolution request.
    /// </summary>
    public class ResolveDisputeRequestDtoValidator : AbstractValidator<ResolveDisputeRequestDto>
    {
        public ResolveDisputeRequestDtoValidator()
        {
            this.RuleFor(x => x.Decision)
                .NotEmpty().WithMessage("A decision is required.")
                .MaximumLength(200).WithMessage("Decision must not exceed 200 characters.");

            this.RuleFor(x => x.AdminNotes)
                .MaximumLength(2000).WithMessage("Admin notes must not exceed 2000 characters.")
                .When(x => !string.IsNullOrWhiteSpace(x.AdminNotes));
        }
    }
}
