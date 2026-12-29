// <copyright file="IVerificationAuditService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Enums;

    public interface IVerificationAuditService
    {
        Task LogAsync(
            int? verificationRequestId,
            VerificationSubjectType subjectType,
            int subjectId,
            VerificationType verificationType,
            string action,
            VerificationStatus? fromStatus,
            VerificationStatus? toStatus,
            string actorUserId,
            string? notes = null,
            CancellationToken cancellationToken = default);
    }
}
