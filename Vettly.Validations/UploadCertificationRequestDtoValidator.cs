// <copyright file="UploadCertificationRequestDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;

    /// <summary>
    /// Validates certification upload metadata submitted to request a SAS upload URL. Deep file validation
    /// (declared content type/size, and later the blob's server-observed properties) is performed in the
    /// service layer via <c>DocumentUploadPolicy</c>.
    /// </summary>
    public class UploadCertificationRequestDtoValidator : AbstractValidator<UploadCertificationRequestDto>
    {
        public UploadCertificationRequestDtoValidator()
        {
            this.RuleFor(x => x.CertificationTypeKey)
                .NotEmpty()
                .MaximumLength(100)
                .WithMessage("A certification type key is required.");

            this.RuleFor(x => x.OccupationSlug)
                .NotEmpty().WithMessage("Occupation slug is required.")
                .Matches(@"^[a-z0-9\-]+$").WithMessage("Occupation slug must be lowercase alphanumeric with hyphens.")
                .MaximumLength(100);

            this.RuleFor(x => x.CertificateNumber)
                .MaximumLength(100)
                .When(x => x.CertificateNumber != null);

            this.RuleFor(x => x.ExpiryDate)
                .GreaterThan(DateTime.UtcNow.Date)
                .When(x => x.ExpiryDate.HasValue)
                .WithMessage("Expiry date must be in the future.");

            this.RuleFor(x => x.IssueDate)
                .LessThanOrEqualTo(DateTime.UtcNow.Date)
                .When(x => x.IssueDate.HasValue)
                .WithMessage("Issue date cannot be in the future.");

            this.RuleFor(x => x.FileName)
                .NotEmpty()
                .WithMessage("A file name is required.");

            this.RuleFor(x => x.ContentType)
                .NotEmpty()
                .WithMessage("A content type is required.");

            this.RuleFor(x => x.FileSize)
                .GreaterThan(0)
                .WithMessage("File size must be greater than zero.");
        }
    }
}
