// <copyright file="HireStatusHistoryResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    using Vettly.Enums;

    /// <summary>
    /// Client-facing audit entry for hire request workflow transitions.
    /// </summary>
    public class HireStatusHistoryResponseDto
    {
        public int Id { get; set; }

        public int HireRequestId { get; set; }

        public HireRequestStatus? FromStatus { get; set; }

        public HireRequestStatus ToStatus { get; set; }

        public string ActorUserId { get; set; } = string.Empty;

        public string ActorRole { get; set; } = string.Empty;

        public string Reason { get; set; } = string.Empty;

        public string Notes { get; set; } = string.Empty;

        public DateTime ChangedAt { get; set; }
    }
}
