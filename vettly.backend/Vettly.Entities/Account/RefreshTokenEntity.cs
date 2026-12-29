// <copyright file="RefreshTokenEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities.Account
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;

    /// <summary>
    /// Persists a hashed refresh token used to issue new JWTs without requiring re-authentication.
    /// Tracks issuance, expiry, revocation, and IP metadata for security auditing.
    /// </summary>
    [Table("RefreshToken")]
    public class RefreshTokenEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets foreign key to the user that owns this refresh token.
        /// </summary>
        public required string UserId { get; set; }

        /// <summary>
        /// Gets or sets navigation property to the associated application user.
        /// </summary>
        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUserEntity User { get; set; } = null!;

        /// <summary>
        /// Gets or sets sHA-256 hash of the raw refresh token string.
        /// </summary>
        [MaxLength(128)]
        public required string TokenHash { get; set; }

        /// <summary>
        /// Gets or sets the JWT ID (jti claim) this refresh token was issued alongside.
        /// </summary>
        [MaxLength(64)]
        public required string JwtId { get; set; }

        /// <summary>
        /// Gets or sets when this refresh token expires and can no longer be used.
        /// </summary>
        public required DateTime ExpiresAt { get; set; }

        /// <summary>
        /// Gets or sets timestamp when the token was revoked; null if still valid.
        /// </summary>
        public DateTime? RevokedAt { get; set; }

        /// <summary>
        /// Gets or sets hash of the token that replaced this one during rotation, if applicable.
        /// </summary>
        [MaxLength(128)]
        public string? ReplacedByTokenHash { get; set; }

        /// <summary>
        /// Gets or sets iP address from which the token was originally created.
        /// </summary>
        [MaxLength(64)]
        public string CreatedByIp { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets iP address from which the token was revoked, if applicable.
        /// </summary>
        [MaxLength(64)]
        public string? RevokedByIp { get; set; }

        /// <summary>
        /// Gets or sets human-readable reason the token was revoked (e.g. "Replaced", "Logout", "Security").
        /// </summary>
        [MaxLength(250)]
        public string? RevocationReason { get; set; }

        /// <summary>
        /// Gets a value indicating whether returns <see langword="true"/> when the current UTC time is past the token's expiry.
        /// </summary>
        [NotMapped]
        public bool IsExpired => DateTime.UtcNow >= this.ExpiresAt;

        /// <summary>
        /// Gets a value indicating whether returns <see langword="true"/> when the token has been explicitly revoked.
        /// </summary>
        [NotMapped]
        public bool IsRevoked => this.RevokedAt.HasValue;

        /// <summary>
        /// Gets a value indicating whether returns <see langword="true"/> when the token is neither revoked nor expired, and is marked active.
        /// </summary>
        [NotMapped]
        public bool IsUsable => !this.IsRevoked && !this.IsExpired && this.IsActive;
    }
}
