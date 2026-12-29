// <copyright file="VehicleModelEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;

    /// <summary>
    /// Represents a specific vehicle model belonging to a manufacturer (e.g. Toyota Hilux, VW Polo).
    /// </summary>
    [Table("VehicleModel")]
    public class VehicleModelEntity : BaseEntity
    {
        /// <summary>
        /// Short uppercase code identifying the model (e.g. "HILUX", "POLO").
        /// </summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// Human-readable model name.
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// Foreign key to the manufacturer that produces this model.
        /// </summary>
        public required int VehicleManufacturerId { get; set; }

        /// <summary>
        /// Navigation property to the parent vehicle manufacturer.
        /// </summary>
        [ForeignKey(nameof(VehicleManufacturerId))]
        public virtual VehicleManufacturerEntity VehicleManufacturer { get; set; } = null!;

        /// <summary>
        /// Vehicles of this model registered on the platform.
        /// </summary>
        public virtual ICollection<VehicleEntity> Vehicles { get; set; } = [];

        /// <summary>
        /// Body types available for this model.
        /// </summary>
        public virtual ICollection<VehicleModelBodyTypeEntity> VehicleModelBodyTypes { get; set; } = [];
    }
}
