// <copyright file="AdminAccessEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Account;
    using Vettly.Entities.Common;
    using Vettly.Enums;

    /// <summary>
    /// Controls which email addresses are permitted to register as admin users,
    /// and tracks the invitation and activation lifecycle for each admin seat.
    /// </summary>
    [Table("AdminAccess")]
    public class AdminAccessEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets email address that has been granted or invited to hold an admin role.
        /// </summary>
        public required string Email { get; set; }

        /// <summary>
        /// Gets or sets uppercase normalised form of the email address, used for case-insensitive lookups.
        /// </summary>
        public required string NormalizedEmail { get; set; }

        /// <summary>
        /// Gets or sets foreign key to the application user after they have accepted the invitation and registered.
        /// Null while the invitation is pending.
        /// </summary>
        public string? UserId { get; set; }

        /// <summary>
        /// Gets or sets navigation property to the application user, once activated.
        /// </summary>
        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUserEntity? User { get; set; }

        /// <summary>
        /// Gets or sets the admin role assigned to this seat (e.g. VerificationAdmin, SuperAdmin).
        /// </summary>
        public AdminAccessRole Role { get; set; } = AdminAccessRole.VerificationAdmin;

        /// <summary>
        /// Gets or sets current lifecycle state of this admin access record (Pending, Active, Revoked).
        /// </summary>
        public AdminAccessStatus Status { get; set; } = AdminAccessStatus.Pending;

        /// <summary>
        /// Gets or sets application user ID of the admin who sent this invitation.
        /// </summary>
        public string? InvitedByAdminId { get; set; }

        /// <summary>
        /// Gets or sets uTC timestamp when the invitation was sent.
        /// </summary>
        public DateTime InvitedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets or sets uTC timestamp when the invitee accepted and activated their account; null if still pending.
        /// </summary>
        public DateTime? ActivatedAt { get; set; }

        /// <summary>
        /// Gets or sets uTC timestamp when the admin access was revoked; null if still active.
        /// </summary>
        public DateTime? RevokedAt { get; set; }

        /// <summary>
        /// Gets or sets application user ID of the admin who revoked this access.
        /// </summary>
        public string? RevokedByAdminId { get; set; }

        /// <summary>
        /// Gets or sets reason provided by the revoking admin.
        /// </summary>
        public string RevocationReason { get; set; } = string.Empty;
    }
}
