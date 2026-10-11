// <copyright file="UpdateVehicleRequestDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;

    public class UpdateVehicleRequestDtoValidator : AbstractValidator<UpdateVehicleRequestDto>
    {
        public UpdateVehicleRequestDtoValidator()
        {
            this.RuleFor(x => x.Id).GreaterThan(0);
            this.RuleFor(x => x.ManufacturerId).GreaterThan(0).WithMessage("Manufacturer is required.");
            this.RuleFor(x => x.ModelId).GreaterThan(0).WithMessage("Model is required.");
            this.RuleFor(x => x.Year).InclusiveBetween(1950, DateTime.UtcNow.Year + 1);
            this.RuleFor(x => x.LicensePlate).NotEmpty().MaximumLength(20);
            this.RuleFor(x => x.UsageType).MaximumLength(50).When(x => x.UsageType != null);
            this.RuleFor(x => x.EHailingPlatform).MaximumLength(50).When(x => x.EHailingPlatform != null);
            this.RuleFor(x => x.RentalAmount).GreaterThanOrEqualTo(0).When(x => x.RentalAmount.HasValue);
            this.RuleFor(x => x.TruckType).MaximumLength(50).When(x => x.TruckType != null);
            this.RuleFor(x => x.LoadCapacity).MaximumLength(50).When(x => x.LoadCapacity != null);
            this.RuleFor(x => x.RequiredLicenseCode).MaximumLength(20).When(x => x.RequiredLicenseCode != null);
        }
    }
}
