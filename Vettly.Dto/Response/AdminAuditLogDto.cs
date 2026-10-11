// <copyright file="AdminAuditLogDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Single admin audit log entry recording an administrative action.
    /// </summary>
    public class AdminAuditLogDto
    {
        public int Id { get; set; }

        public string AdminUserId { get; set; } = string.Empty;

        public string Action { get; set; } = string.Empty;

        public string TargetType { get; set; } = string.Empty;

        public string TargetId { get; set; } = string.Empty;

        public string Notes { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}
