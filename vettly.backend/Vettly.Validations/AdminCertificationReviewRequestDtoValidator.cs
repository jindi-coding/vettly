// <copyright file="AdminCertificationReviewRequestDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;

    /// <summary>
    /// Validates an admin certification review request.
    /// </summary>
    public class AdminCertificationReviewRequestDtoValidator : AbstractValidator<AdminCertificationReviewRequestDto>
    {
        private static readonly string[] AllowedDecisions = ["UnderReview", "Approved", "Verified", "Rejected", "Expired"];

        public AdminCertificationReviewRequestDtoValidator()
        {
            this.RuleFor(x => x.Decision)
                .NotEmpty().WithMessage("Decision is required.")
                .Must(d => AllowedDecisions.Contains(d))
                .WithMessage("Decision must be 'UnderReview', 'Approved', 'Verified', 'Rejected', or 'Expired'.");

            this.RuleFor(x => x.Notes)
                .MaximumLength(1000)
                .When(x => x.Notes != null);

            this.RuleFor(x => x.Notes)
                .NotEmpty().WithMessage("Notes are required when rejecting a certification.")
                .MinimumLength(3).WithMessage("Notes must be at least 3 characters.")
                .When(x => x.Decision == "Rejected" && string.IsNullOrWhiteSpace(x.RejectionReason));

            this.RuleFor(x => x.RejectionReason)
                .MaximumLength(500)
                .When(x => x.RejectionReason != null);

            this.RuleFor(x => x.RejectionReason)
                .NotEmpty().WithMessage("A rejection reason is required when rejecting a certification.")
                .When(x => x.Decision == "Rejected" && string.IsNullOrWhiteSpace(x.Notes));

            this.RuleFor(x => x.Notes)
                .NotEmpty().WithMessage("An expiry note is required when marking a certification as expired.")
                .MinimumLength(3).WithMessage("Notes must be at least 3 characters.")
                .When(x => x.Decision == "Expired");
        }
    }
}
