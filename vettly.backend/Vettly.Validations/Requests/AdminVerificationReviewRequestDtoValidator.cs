// <copyright file="AdminVerificationReviewRequestDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;
    using Vettly.Enums;

    public class AdminVerificationReviewRequestDtoValidator : AbstractValidator<AdminVerificationReviewRequestDto>
    {
        public AdminVerificationReviewRequestDtoValidator()
        {
            this.RuleFor(x => x.Decision)
                .Must(x => x is VerificationStatus.UnderReview or VerificationStatus.Approved or VerificationStatus.Rejected)
                .WithMessage("Review decision must be UnderReview, Approved, or Rejected.");

            this.RuleFor(x => x.RejectionReason)
                .NotEmpty()
                .MaximumLength(500)
                .When(x => x.Decision == VerificationStatus.Rejected);

            this.RuleFor(x => x.Notes).MaximumLength(1000);
        }
    }
}
