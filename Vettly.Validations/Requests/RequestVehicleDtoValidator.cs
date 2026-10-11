// <copyright file="RequestVehicleDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;

    public class RequestVehicleDtoValidator : AbstractValidator<RequestVehicleDto>
    {
        public RequestVehicleDtoValidator()
        {
            this.RuleFor(x => x.LicensePlate)
                .NotEmpty()
                .MaximumLength(20);

            this.RuleFor(x => x.Transmission)
                .IsInEnum();

            this.RuleFor(x => x.Color)
                .NotEmpty()
                .MaximumLength(50);

            this.RuleFor(x => x.Mileage)
                .GreaterThanOrEqualTo(0);

            this.RuleFor(x => x.VehicleManufacturerId)
                .GreaterThan(0);

            this.RuleFor(x => x.VehicleModelId)
                .GreaterThan(0);
        }
    }
}
