// <copyright file="VerifySubjectSelfieRequestValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;
    using Vettly.Enums;

    public sealed class VerifySubjectSelfieRequestValidator : AbstractValidator<VerifySubjectSelfieRequest>
    {
        private const int MaxDecodedImageBytes = 5 * 1024 * 1024;
        private static readonly string[] SupportedContentTypes = ["image/jpeg", "image/jpg", "image/png"];

        public VerifySubjectSelfieRequestValidator()
        {
            this.RuleFor(model => model.SubjectType)
                .Must(subjectType => subjectType is VerificationSubjectType.Worker or VerificationSubjectType.EmployerIndividual)
                .WithMessage("SubjectType must be Worker or EmployerIndividual.");

            this.RuleFor(model => model.SubjectId)
                .GreaterThan(0)
                .WithMessage("SubjectId is required.");

            this.RuleFor(model => model.SelfieBase64)
                .NotEmpty()
                .WithMessage("SelfieBase64 is required.")
                .Must(BeASupportedImage)
                .WithMessage($"SelfieBase64 must be a JPEG or PNG image, no larger than {MaxDecodedImageBytes / (1024 * 1024)}MB when decoded.");
        }

        private static bool BeASupportedImage(string? selfieBase64)
        {
            if (string.IsNullOrWhiteSpace(selfieBase64))
            {
                return false;
            }

            var (contentType, payload) = SplitDataUrl(selfieBase64);
            if (contentType != null && Array.IndexOf(SupportedContentTypes, contentType.ToLowerInvariant()) < 0)
            {
                return false;
            }

            try
            {
                var decodedLength = Convert.FromBase64String(payload.Trim()).Length;
                return decodedLength > 0 && decodedLength <= MaxDecodedImageBytes;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static (string? ContentType, string Payload) SplitDataUrl(string value)
        {
            const string marker = ";base64,";
            var markerIndex = value.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
            if (markerIndex < 0)
            {
                return (null, value);
            }

            var prefix = value[..markerIndex];
            var contentType = prefix.StartsWith("data:", StringComparison.OrdinalIgnoreCase)
                ? prefix["data:".Length..]
                : null;
            return (contentType, value[(markerIndex + marker.Length)..]);
        }
    }
}
