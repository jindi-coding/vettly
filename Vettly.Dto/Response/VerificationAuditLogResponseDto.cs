// <copyright file="VerificationAuditLogResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    using Vettly.Enums;

    public sealed class VerificationAuditLogResponseDto
    {
        public int Id { get; set; }

        public VerificationSubjectType SubjectType { get; set; }

        public int SubjectId { get; set; }

        public VerificationType VerificationType { get; set; }

        public string Action { get; set; } = string.Empty;

        public VerificationStatus? FromStatus { get; set; }

        public VerificationStatus? ToStatus { get; set; }

        public string ActorUserId { get; set; } = string.Empty;

        public string? Notes { get; set; }

        public DateTime OccurredAt { get; set; }
    }
}
