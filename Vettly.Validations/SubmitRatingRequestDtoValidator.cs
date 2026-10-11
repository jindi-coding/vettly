// <copyright file="SubmitRatingRequestDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations
{
    using FluentValidation;
    using Vettly.Dto.Requests;

    /// <summary>
    /// Validates an incoming rating submission request.
    /// </summary>
    public class SubmitRatingRequestDtoValidator : AbstractValidator<SubmitRatingRequestDto>
    {
        public SubmitRatingRequestDtoValidator()
        {
            this.RuleFor(x => x.HireRequestId)
                .GreaterThan(0).WithMessage("A valid hire request is required.");

            this.RuleFor(x => x.OverallScore)
                .InclusiveBetween(1, 5).WithMessage("Overall score must be between 1 and 5.");

            this.RuleFor(x => x.ReviewComment)
                .NotEmpty().WithMessage("A review comment is required.")
                .MaximumLength(2000).WithMessage("Review comment must not exceed 2000 characters.");

            this.RuleFor(x => x.ReviewTitle)
                .MaximumLength(200).WithMessage("Review title must not exceed 200 characters.")
                .When(x => !string.IsNullOrWhiteSpace(x.ReviewTitle));

            this.RuleForEach(x => x.CriteriaScores).ChildRules(criteria =>
            {
                criteria.RuleFor(c => c.CriteriaCode)
                    .NotEmpty().WithMessage("Criteria code is required.");
                criteria.RuleFor(c => c.Score)
                    .InclusiveBetween(1, 5).WithMessage("Criteria score must be between 1 and 5.");
            });
        }
    }
}
