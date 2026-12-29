// <copyright file="VerificationAuditService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Services;

    internal class VerificationAuditService(IUnitOfWork unitOfWork) : IVerificationAuditService
    {
        public async Task LogAsync(
            int? verificationRequestId,
            VerificationSubjectType subjectType,
            int subjectId,
            VerificationType verificationType,
            string action,
            VerificationStatus? fromStatus,
            VerificationStatus? toStatus,
            string actorUserId,
            string? notes = null,
            CancellationToken cancellationToken = default)
        {
            var log = new VerificationAuditLogEntity
            {
                VerificationRequestId = verificationRequestId,
                SubjectType = subjectType,
                SubjectId = subjectId,
                VerificationType = verificationType,
                Action = action,
                FromStatus = fromStatus,
                ToStatus = toStatus,
                ActorUserId = actorUserId,
                Notes = notes,
                CreatedUser = actorUserId,
                CreatedDate = DateTime.UtcNow,
            };

            await unitOfWork.VerificationAuditLogRepository.CreateAsync(log, 0, cancellationToken);
        }
    }
}
