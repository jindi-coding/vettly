// <copyright file="UpdateAdminAccessRequestDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;
    using Vettly.Enums;

    public class UpdateAdminAccessRequestDtoValidator : AbstractValidator<UpdateAdminAccessRequestDto>
    {
        public UpdateAdminAccessRequestDtoValidator()
        {
            this.RuleFor(x => x.Role)
                .NotEmpty()
                .Must(role => Enum.TryParse<AdminAccessRole>(role, true, out _))
                .WithMessage("Role must be SuperAdmin, VerificationAdmin, PaymentAdmin, or SupportAdmin.");
        }
    }
}
