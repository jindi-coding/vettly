// <copyright file="AddressEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Microsoft.EntityFrameworkCore;
    using Vettly.Entities.Common;
    using Vettly.Enums;

    /// <summary>
    /// Stores a geographic address (home, work, etc.) linked to a worker's profile,
    /// including precise coordinates, city, province, and address type.
    /// </summary>
    [Table("Address")]
    public class AddressEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets foreign key to the worker profile this address belongs to.
        /// </summary>
        public int ProfileId { get; set; }

        /// <summary>
        /// Gets or sets latitude coordinate of the address with high decimal precision.
        /// </summary>
        [Precision(18, 10)]
        public required decimal Latitude { get; set; }

        /// <summary>
        /// Gets or sets longitude coordinate of the address with high decimal precision.
        /// </summary>
        [Precision(18, 10)]
        public required decimal Longitude { get; set; }

        /// <summary>
        /// Gets or sets human-readable location string (e.g. street address or area name).
        /// </summary>
        public required string Location { get; set; }

        /// <summary>
        /// Gets or sets city associated with this address.
        /// </summary>
        public string City { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets province or region associated with this address.
        /// </summary>
        public string Province { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets classification of this address (e.g. Home, Work).
        /// </summary>
        public required AddressType AddressType { get; set; }

        /// <summary>
        /// Gets or sets navigation property to the worker profile that owns this address.
        /// </summary>
        [ForeignKey(nameof(ProfileId))]
        public required virtual WorkerProfileEntity Profile { get; set; }
    }
}
