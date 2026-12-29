// <copyright file="BodyTypeEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;

    /// <summary>
    /// Represents a vehicle body type such as Sedan, SUV, Bakkie, or Panel Van.
    /// </summary>
    [Table("BodyType")]
    public class BodyTypeEntity : BaseEntity
    {
        /// <summary>
        /// Short uppercase code identifying the body type.
        /// </summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// Human-readable body type name.
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// Vehicle models available with this body type.
        /// </summary>
        public virtual ICollection<VehicleModelBodyTypeEntity> VehicleModelBodyTypes { get; set; } = [];
    }
}
