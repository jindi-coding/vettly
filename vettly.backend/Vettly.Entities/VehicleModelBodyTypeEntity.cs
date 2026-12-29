// <copyright file="VehicleModelBodyTypeEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;

    /// <summary>
    /// Maps vehicle models to their available body types.
    /// </summary>
    [Table("VehicleModelBodyType")]
    public class VehicleModelBodyTypeEntity : BaseEntity
    {
        /// <summary>
        /// Foreign key to the vehicle model.
        /// </summary>
        public required int VehicleModelId { get; set; }

        /// <summary>
        /// Foreign key to the body type.
        /// </summary>
        public required int BodyTypeId { get; set; }

        /// <summary>
        /// Navigation property to the vehicle model.
        /// </summary>
        [ForeignKey(nameof(VehicleModelId))]
        public virtual VehicleModelEntity VehicleModel { get; set; } = null!;

        /// <summary>
        /// Navigation property to the body type.
        /// </summary>
        [ForeignKey(nameof(BodyTypeId))]
        public virtual BodyTypeEntity BodyType { get; set; } = null!;
    }
}
