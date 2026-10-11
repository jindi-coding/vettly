// <copyright file="CreateAdminAccessRequestDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;
    using Vettly.Enums;

    public class CreateAdminAccessRequestDtoValidator : AbstractValidator<CreateAdminAccessRequestDto>
    {
        public CreateAdminAccessRequestDtoValidator()
        {
            this.RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
            this.RuleFor(x => x.Role)
                .NotEmpty()
                .Must(role => Enum.TryParse<AdminAccessRole>(role, true, out _))
                .WithMessage("Role must be SuperAdmin, VerificationAdmin, PaymentAdmin, or SupportAdmin.");
        }
    }
}
