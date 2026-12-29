// <copyright file="CreateReviewDisputeDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations
{
    using FluentValidation;
    using Vettly.Dto.Requests;

    /// <summary>
    /// Validates a request to open a dispute against an existing rating.
    /// </summary>
    public class CreateReviewDisputeDtoValidator : AbstractValidator<CreateReviewDisputeDto>
    {
        public CreateReviewDisputeDtoValidator()
        {
            this.RuleFor(x => x.RatingId)
                .GreaterThan(0).WithMessage("A valid rating is required.");

            this.RuleFor(x => x.Reason)
                .NotEmpty().WithMessage("A dispute reason is required.")
                .MaximumLength(200).WithMessage("Reason must not exceed 200 characters.");

            this.RuleFor(x => x.Description)
                .NotEmpty().WithMessage("A dispute description is required.")
                .MaximumLength(2000).WithMessage("Description must not exceed 2000 characters.");
        }
    }
}
