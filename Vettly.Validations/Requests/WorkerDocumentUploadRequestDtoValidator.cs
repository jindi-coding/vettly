// <copyright file="WorkerDocumentUploadRequestDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;

    /// <summary>
    /// Validates document metadata; file content checks are enforced by IDocumentStorageService.
    /// </summary>
    public class WorkerDocumentUploadRequestDtoValidator : AbstractValidator<WorkerDocumentUploadRequestDto>
    {
        public WorkerDocumentUploadRequestDtoValidator()
        {
            this.RuleFor(x => x.DocumentType).IsInEnum();
            this.RuleFor(x => x.ExpiresAt)
                .GreaterThan(DateTime.UtcNow.Date)
                .When(x => x.ExpiresAt.HasValue)
                .WithMessage("Document expiry date must be in the future.");
            this.RuleFor(x => x.FileName).NotEmpty();
            this.RuleFor(x => x.ContentType).NotEmpty();
            this.RuleFor(x => x.FileSize).GreaterThan(0);
        }
    }
}
