// <copyright file="VehicleModelLookupDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Lookup entry representing a vehicle model belonging to a specific manufacturer.
    /// </summary>
    public class VehicleModelLookupDto
    {
        /// <summary>Gets or sets the unique vehicle model identifier.</summary>
        public required int Id { get; set; }

        /// <summary>Gets or sets the identifier of the manufacturer this model belongs to.</summary>
        public required int ManufacturerId { get; set; }

        /// <summary>Gets or sets the model's display name (e.g., "Hilux").</summary>
        public required string Name { get; set; }

        /// <summary>Gets or sets the short code for the model.</summary>
        public string Code { get; set; } = string.Empty;
    }
}
