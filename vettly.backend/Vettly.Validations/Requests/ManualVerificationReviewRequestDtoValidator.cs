// <copyright file="ManualVerificationReviewRequestDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;
    using Vettly.Enums;

    public class ManualVerificationReviewRequestDtoValidator : AbstractValidator<ManualVerificationReviewRequestDto>
    {
        public ManualVerificationReviewRequestDtoValidator()
        {
            this.RuleFor(x => x.Decision)
                .Must(status => status == VerificationStatus.UnderReview ||
                                status == VerificationStatus.Verified ||
                                status == VerificationStatus.Approved ||
                                status == VerificationStatus.Rejected ||
                                status == VerificationStatus.Expired);

            this.RuleFor(x => x.RejectionReason)
                .NotEmpty()
                .When(x => x.Decision == VerificationStatus.Rejected)
                .MaximumLength(500);

            this.RuleFor(x => x.Notes).MaximumLength(1000);
        }
    }
}
