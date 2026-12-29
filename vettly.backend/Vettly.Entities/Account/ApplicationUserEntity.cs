// <copyright file="ApplicationUserEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities.Account
{
    using Microsoft.AspNetCore.Identity;
    using Vettly.Enums;

    /// <summary>
    /// Extends ASP.NET Identity's <see cref="IdentityUser"/> with Vettly-specific user metadata,
    /// lifecycle state, and navigation properties to the user's profile(s).
    /// </summary>
    public class ApplicationUserEntity : IdentityUser
    {
        /// <summary>
        /// Gets or sets discriminates between Worker, Employer, and Admin user types.
        /// </summary>
        public UserType UserType { get; set; }

        /// <summary>
        /// Gets or sets current lifecycle status of the account (e.g. Pending, Active, Suspended).
        /// </summary>
        public AccountLifecycleStatus AccountStatus { get; set; } = AccountLifecycleStatus.Pending;

        /// <summary>
        /// Gets or sets google OAuth subject identifier, populated when the user signs in with Google.
        /// </summary>
        public string GoogleId { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets timestamp of the user's most recent successful login.
        /// </summary>
        public DateTime? LastLoginAt { get; set; }

        /// <summary>
        /// Gets or sets timestamp when the account was suspended; null if never suspended.
        /// </summary>
        public DateTime? SuspendedAt { get; set; }

        /// <summary>
        /// Gets or sets human-readable reason provided when the account was suspended.
        /// </summary>
        public string SuspendedReason { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets timestamp when the account was soft-deleted; null if not deleted.
        /// </summary>
        public DateTime? DeletedAt { get; set; }

        /// <summary>
        /// Gets or sets navigation property to the worker profile associated with this user, if any.
        /// </summary>
        public virtual WorkerProfileEntity? Profile { get; set; }

        /// <summary>
        /// Gets or sets navigation property to the employer profile associated with this user, if any.
        /// </summary>
        public virtual EmployerProfileEntity? EmployerProfile { get; set; }

        /// <summary>
        /// Gets or sets navigation property to the admin profile associated with this user, if any.
        /// </summary>
        public virtual AdminProfileEntity? AdminProfile { get; set; }

        /// <summary>
        /// Gets or sets collection of active and revoked refresh tokens for this user.
        /// </summary>
        public virtual ICollection<RefreshTokenEntity> RefreshTokens { get; set; } = [];
    }
}
