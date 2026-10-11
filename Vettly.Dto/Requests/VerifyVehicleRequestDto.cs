// <copyright file="VerifyVehicleRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    public sealed class VerifyVehicleRequestDto
    {
        public int VehicleId { get; set; }

        public string? RegistrationNumber { get; set; }

        public string? Vin { get; set; }
    }
}
