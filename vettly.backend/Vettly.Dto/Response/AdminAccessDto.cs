// <copyright file="AdminAccessDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Admin user access record showing lifecycle state and audit metadata.
    /// </summary>
    public class AdminAccessDto
    {
        public int Id { get; set; }

        public string Email { get; set; } = string.Empty;

        public string UserId { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public string InvitedByAdminId { get; set; } = string.Empty;

        public DateTime InvitedAt { get; set; }

        public DateTime? ActivatedAt { get; set; }

        public DateTime? RevokedAt { get; set; }

        public string RevokedByAdminId { get; set; } = string.Empty;

        public string RevocationReason { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }
}
