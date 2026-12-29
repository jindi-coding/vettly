// <copyright file="AdminPlatformUserDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Platform user summary returned to admins for account visibility.
    /// </summary>
    public class AdminPlatformUserDto
    {
        public string Id { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string UserName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string UserType { get; set; } = string.Empty;

        public string AccountStatus { get; set; } = string.Empty;

        public bool EmailConfirmed { get; set; }

        public bool PhoneNumberConfirmed { get; set; }

        public bool LockoutEnabled { get; set; }

        public DateTimeOffset? LockoutEnd { get; set; }

        public int AccessFailedCount { get; set; }

        public DateTime? LastLoginAt { get; set; }

        public DateTime? SuspendedAt { get; set; }

        public string SuspendedReason { get; set; } = string.Empty;

        public DateTime? DeletedAt { get; set; }

        public int? WorkerProfileId { get; set; }

        public int? EmployerProfileId { get; set; }

        public int? AdminProfileId { get; set; }
    }
}
