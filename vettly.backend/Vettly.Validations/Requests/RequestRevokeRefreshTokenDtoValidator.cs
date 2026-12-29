// <copyright file="RequestRevokeRefreshTokenDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;

    public class RequestRevokeRefreshTokenDtoValidator : AbstractValidator<RequestRevokeRefreshTokenDto>
    {
        public RequestRevokeRefreshTokenDtoValidator()
        {
            this.RuleFor(x => x.RefreshToken)
                .NotEmpty();
        }
    }
}
