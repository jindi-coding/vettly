// <copyright file="ITransactionalEmailService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Enums;

    public interface ITransactionalEmailService
    {
        Task SendWorkerDocumentActionRequiredAsync(
            string? toEmail,
            string workerName,
            string itemName,
            VerificationStatus status,
            string note,
            string idempotencyKey,
            CancellationToken cancellationToken = default);

        Task SendWorkerCertificationActionRequiredAsync(
            string? toEmail,
            string workerName,
            string itemName,
            CertificationVerificationStatus status,
            string note,
            string idempotencyKey,
            CancellationToken cancellationToken = default);

        Task SendWelcomeEmailAsync(
            string? toEmail,
            string displayName,
            UserType userType,
            string idempotencyKey,
            CancellationToken cancellationToken = default);

        Task SendWorkerProfileApprovedAsync(
            string? toEmail,
            string workerName,
            string idempotencyKey,
            CancellationToken cancellationToken = default);

        Task SendEmployerProfileApprovedAsync(
            string? toEmail,
            string employerName,
            string idempotencyKey,
            CancellationToken cancellationToken = default);

        Task SendSubscriptionRenewalReminderAsync(
            string? toEmail,
            string employerName,
            string? planName,
            int daysUntilExpiry,
            bool isUrgent,
            string idempotencyKey,
            CancellationToken cancellationToken = default);

        Task SendWorkerAccessRenewalReminderAsync(
            string? toEmail,
            string workerName,
            string? planName,
            int daysUntilExpiry,
            bool isUrgent,
            string idempotencyKey,
            CancellationToken cancellationToken = default);

        Task SendHireRequestSubmittedEmailAsync(
            string? toEmail,
            string employerName,
            string workerName,
            string idempotencyKey,
            CancellationToken cancellationToken = default);

        Task SendHireRequestAcceptedEmailAsync(
            string? toEmail,
            string employerName,
            string workerName,
            string idempotencyKey,
            CancellationToken cancellationToken = default);

        Task SendHireRequestCompletedEmailAsync(
            string? toEmail,
            string employerName,
            string workerName,
            string reviewPath,
            string idempotencyKey,
            CancellationToken cancellationToken = default);
    }
}
