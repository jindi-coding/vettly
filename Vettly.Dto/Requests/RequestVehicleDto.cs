// <copyright file="RequestVehicleDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    using Vettly.Enums;

    /// <summary>
    /// Request payload for registering or updating a vehicle.
    /// </summary>
    public class RequestVehicleDto
    {
        /// <summary>Gets or sets the vehicle's license plate number.</summary>
        public required string LicensePlate { get; set; }

        /// <summary>Gets or sets the transmission type of the vehicle.</summary>
        public required TransmissionType Transmission { get; set; }

        /// <summary>Gets or sets the color of the vehicle.</summary>
        public required string Color { get; set; }

        /// <summary>Gets or sets the vehicle's current mileage in kilometres.</summary>
        public required long Mileage { get; set; }

        /// <summary>Gets or sets the identifier of the vehicle model.</summary>
        public required int VehicleModelId { get; set; }

        /// <summary>Gets or sets the identifier of the vehicle manufacturer.</summary>
        public required int VehicleManufacturerId { get; set; }
    }
}
