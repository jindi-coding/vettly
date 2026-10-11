// <copyright file="AdminAuditLogEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Common;

    /// <summary>
    /// Immutable audit log entry capturing every significant action performed by an admin user.
    /// Used for security reviews, compliance, and operational accountability.
    /// </summary>
    [Table("AdminAuditLog")]
    public class AdminAuditLogEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets application user ID of the admin who performed the action.
        /// </summary>
        public required string AdminUserId { get; set; }

        /// <summary>
        /// Gets or sets short description of the action taken (e.g. "VerifyProfile", "SuspendUser").
        /// </summary>
        public required string Action { get; set; }

        /// <summary>
        /// Gets or sets the type of entity that was the target of the action (e.g. "WorkerProfile", "User").
        /// </summary>
        public required string TargetType { get; set; }

        /// <summary>
        /// Gets or sets the identifier (ID or composite key) of the target entity.
        /// </summary>
        public required string TargetId { get; set; }

        /// <summary>
        /// Gets or sets optional free-text notes providing additional context about the action.
        /// </summary>
        public string Notes { get; set; } = string.Empty;
    }
}
