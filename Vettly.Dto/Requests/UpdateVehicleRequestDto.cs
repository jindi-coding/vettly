// <copyright file="UpdateVehicleRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    /// <summary>
    /// Request payload for updating an existing employer vehicle.
    /// </summary>
    public class UpdateVehicleRequestDto : AddVehicleRequestDto
    {
        /// <summary>Gets or sets the identifier of the vehicle to update.</summary>
        public int Id { get; set; }
    }
}
