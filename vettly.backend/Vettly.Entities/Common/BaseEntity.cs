// <copyright file="BaseEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities.Common
{
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Base class for all database entities, providing a primary key, audit fields, and a soft-delete flag.
    /// </summary>
    public class BaseEntity
    {
        /// <summary>
        /// Gets or sets auto-incremented surrogate primary key.
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets identity (user ID or system name) that created this record.
        /// </summary>
        public required string CreatedUser { get; set; }

        /// <summary>
        /// Gets or sets identity (user ID or system name) that last updated this record.
        /// </summary>
        public string UpdatedUser { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets uTC timestamp when this record was created.
        /// </summary>
        public required DateTime CreatedDate { get; set; }

        /// <summary>
        /// Gets or sets uTC timestamp of the most recent update; null if never updated.
        /// </summary>
        public DateTime? UpdatedDate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether soft-delete / active flag; <see langword="false"/> means the record is logically deleted.
        /// </summary>
        public bool IsActive { get; set; }
    }
}
