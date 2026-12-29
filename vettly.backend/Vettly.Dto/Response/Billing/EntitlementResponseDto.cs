// <copyright file="EntitlementResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response.Billing
{
    using Vettly.Enums;

    public class EntitlementResponseDto
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public string EntitlementType { get; set; } = string.Empty;

        public EntitlementStatus Status { get; set; }

        public DateTime? ActivatedAt { get; set; }

        public DateTime? ExpiresAt { get; set; }
    }
}
