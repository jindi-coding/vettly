// <copyright file="VehicleManufacturerEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;

    /// <summary>
    /// Represents a vehicle manufacturer (e.g. Toyota, VW, Ford) used to populate vehicle lookup data.
    /// </summary>
    [Table("VehicleManufacturer")]
    public class VehicleManufacturerEntity : BaseEntity
    {
        /// <summary>
        /// Short uppercase code identifying the manufacturer (e.g. "TOYOTA", "VW").
        /// </summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// Human-readable name of the manufacturer (e.g. "Toyota", "VW", "Ford").
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// Country where the manufacturer originates.
        /// </summary>
        public required int CountryId { get; set; }

        /// <summary>
        /// Navigation property to the manufacturer's origin country.
        /// </summary>
        [ForeignKey(nameof(CountryId))]
        public virtual CountryEntity Country { get; set; } = null!;

        /// <summary>
        /// Vehicles manufactured by this manufacturer.
        /// </summary>
        public virtual ICollection<VehicleEntity> Vehicles { get; set; } = [];
    }
}
