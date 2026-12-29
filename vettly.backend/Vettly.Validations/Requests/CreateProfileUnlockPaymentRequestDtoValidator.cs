// <copyright file="CreateProfileUnlockPaymentRequestDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;

    public class CreateProfileUnlockPaymentRequestDtoValidator : AbstractValidator<CreateProfileUnlockPaymentRequestDto>
    {
        public CreateProfileUnlockPaymentRequestDtoValidator()
        {
            this.RuleFor(x => x)
                .Must(x => x.ProfileId > 0 || IsValidWorkerProfileId(x.WorkerProfileId))
                .WithMessage("A worker profile id is required.");
            this.RuleFor(x => x.OccupationPricingId).GreaterThan(0).When(x => x.ProfileId > 0 && string.IsNullOrWhiteSpace(x.WorkerProfileId));
            this.RuleFor(x => x.Provider).MaximumLength(80);
            this.RuleFor(x => x.IdempotencyKey).NotEmpty().MaximumLength(120);
        }

        private static bool IsValidWorkerProfileId(string value)
        {
            return int.TryParse(value, out var id) && id > 0;
        }
    }
}
