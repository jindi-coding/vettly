// <copyright file="AdminProfileEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities.Account
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;

    /// <summary>
    /// Stores permission flags and metadata for an admin user profile.
    /// </summary>
    [Table("AdminProfile")]
    public class AdminProfileEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets foreign key to the application user this admin profile belongs to.
        /// </summary>
        public required string UserId { get; set; }

        /// <summary>
        /// Gets or sets navigation property to the associated application user.
        /// </summary>
        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUserEntity User { get; set; } = null!;

        /// <summary>
        /// Gets or sets a value indicating whether whether this admin is permitted to verify worker profiles.
        /// </summary>
        public bool CanVerifyProfiles { get; set; } = false;

        /// <summary>
        /// Gets or sets a value indicating whether whether this admin is permitted to manage user accounts.
        /// </summary>
        public bool CanManageUsers { get; set; } = false;

        /// <summary>
        /// Gets or sets a value indicating whether whether this admin is permitted to view system reports.
        /// </summary>
        public bool CanViewReports { get; set; } = false;
    }
}
