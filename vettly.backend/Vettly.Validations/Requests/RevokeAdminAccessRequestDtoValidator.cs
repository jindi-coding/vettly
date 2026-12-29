// <copyright file="RevokeAdminAccessRequestDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;

    public class RevokeAdminAccessRequestDtoValidator : AbstractValidator<RevokeAdminAccessRequestDto>
    {
        public RevokeAdminAccessRequestDtoValidator()
        {
            this.RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
        }
    }
}
