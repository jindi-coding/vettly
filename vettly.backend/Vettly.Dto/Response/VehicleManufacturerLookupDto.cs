// <copyright file="VehicleManufacturerLookupDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Lookup entry representing a vehicle manufacturer for dropdown selection.
    /// </summary>
    public class VehicleManufacturerLookupDto
    {
        /// <summary>Gets or sets the unique manufacturer identifier.</summary>
        public required int Id { get; set; }

        /// <summary>Gets or sets the manufacturer's display name (e.g., "Toyota").</summary>
        public required string Name { get; set; }

        /// <summary>Gets or sets the short code for the manufacturer.</summary>
        public string Code { get; set; } = string.Empty;
    }
}
