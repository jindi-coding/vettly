// <copyright file="AdminDocumentReviewRequestDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;
    using Vettly.Enums;

    public class AdminDocumentReviewRequestDtoValidator : AbstractValidator<AdminDocumentReviewRequestDto>
    {
        public AdminDocumentReviewRequestDtoValidator()
        {
            this.RuleFor(x => x.Decision)
                .Must(x => x is VerificationStatus.UnderReview or VerificationStatus.Approved or VerificationStatus.Rejected or VerificationStatus.Expired)
                .WithMessage("Review decision must be UnderReview, Approved, Rejected, or Expired.");

            this.RuleFor(x => x.RejectionReason)
                .NotEmpty()
                .MaximumLength(500)
                .When(x => x.Decision == VerificationStatus.Rejected);

            this.RuleFor(x => x.Notes)
                .NotEmpty()
                .When(x => x.Decision == VerificationStatus.Expired)
                .WithMessage("An expiry note is required when marking a document as expired.");

            this.RuleFor(x => x.Notes).MaximumLength(1000);
        }
    }
}
