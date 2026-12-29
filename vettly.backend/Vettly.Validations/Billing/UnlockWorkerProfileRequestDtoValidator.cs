// <copyright file="UnlockWorkerProfileRequestDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Billing
{
    using FluentValidation;
    using Vettly.Dto.Requests.Billing;

    public class UnlockWorkerProfileRequestDtoValidator : AbstractValidator<UnlockWorkerProfileRequestDto>
    {
        public UnlockWorkerProfileRequestDtoValidator()
        {
            this.RuleFor(x => x.WorkerProfileId)
                .GreaterThan(0)
                .WithMessage("Worker profile ID is required.");

            this.RuleFor(x => x.ProfileOccupationId)
                .GreaterThan(0)
                .WithMessage("Profile occupation ID is required.");
        }
    }
}
