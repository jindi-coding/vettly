// <copyright file="WorkerAddressSetupRequestDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;

    public class WorkerAddressSetupRequestDtoValidator : AbstractValidator<WorkerAddressSetupRequestDto>
    {
        public WorkerAddressSetupRequestDtoValidator()
        {
            this.RuleFor(x => x.Latitude).InclusiveBetween(-90, 90);
            this.RuleFor(x => x.Longitude).InclusiveBetween(-180, 180);
            this.RuleFor(x => x.Location).NotEmpty().MaximumLength(250);
            this.RuleFor(x => x.City).MaximumLength(100);
            this.RuleFor(x => x.Province).MaximumLength(100);
            this.RuleFor(x => x.AddressType).IsInEnum();
        }
    }
}
