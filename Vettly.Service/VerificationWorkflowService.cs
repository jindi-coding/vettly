// <copyright file="VerificationWorkflowService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Services;

    /// <summary>
    /// Applies the verification state machine and emits audit entries for every transition.
    /// </summary>
    internal class VerificationWorkflowService : IVerificationWorkflowService
    {
        /// <inheritdoc/>
        public bool CanTransition(VerificationStatus currentStatus, VerificationStatus nextStatus)
        {
            if (currentStatus == nextStatus)
            {
                return true;
            }

            return currentStatus switch
            {
                VerificationStatus.Submitted => nextStatus is VerificationStatus.UnderReview or VerificationStatus.Approved or VerificationStatus.Rejected or VerificationStatus.Expired,
                VerificationStatus.UnderReview => nextStatus is VerificationStatus.Approved or VerificationStatus.Rejected or VerificationStatus.Expired,
                VerificationStatus.Rejected => nextStatus is VerificationStatus.Submitted or VerificationStatus.UnderReview,
                VerificationStatus.Expired => nextStatus is VerificationStatus.Submitted,
                VerificationStatus.Approved => nextStatus is VerificationStatus.Revoked or VerificationStatus.Expired,
                VerificationStatus.Revoked => nextStatus is VerificationStatus.Submitted,
                _ => false,
            };
        }

        /// <inheritdoc/>
        public VerificationHistoryEntity TransitionDocument(
            ProfileDocumentEntity document,
            VerificationStatus nextStatus,
            string reviewerId,
            string notes = "",
            string rejectionReason = "")
        {
            this.ValidateTransition(document.Status, nextStatus, rejectionReason);

            var now = DateTime.UtcNow;
            var fromStatus = document.Status;

            document.Status = nextStatus;
            document.ReviewedAt = now;
            document.ReviewedByAdminId = reviewerId;
            document.RejectionReason = nextStatus == VerificationStatus.Rejected ? rejectionReason : string.Empty;

            return new VerificationHistoryEntity
            {
                ProfileDocumentId = document.Id,
                ProfileDocument = document,
                FromStatus = fromStatus,
                ToStatus = nextStatus,
                ReviewerId = reviewerId,
                Notes = notes,
                RejectionReason = document.RejectionReason,
                ReviewedAt = now,
                CreatedUser = reviewerId,
                CreatedDate = now,
            };
        }

        /// <inheritdoc/>
        public VerificationHistoryEntity TransitionVerification(
            VerificationEntity verification,
            VerificationStatus nextStatus,
            string reviewerId,
            string notes = "",
            string rejectionReason = "")
        {
            this.ValidateTransition(verification.Status, nextStatus, rejectionReason);

            var now = DateTime.UtcNow;
            var fromStatus = verification.Status;

            verification.Status = nextStatus;
            verification.ReviewedAt = now;
            verification.ReviewedByAdminId = reviewerId;
            verification.Notes = notes;
            verification.RejectionReason = nextStatus == VerificationStatus.Rejected ? rejectionReason : string.Empty;

            return new VerificationHistoryEntity
            {
                VerificationId = verification.Id,
                Verification = verification,
                FromStatus = fromStatus,
                ToStatus = nextStatus,
                ReviewerId = reviewerId,
                Notes = notes,
                RejectionReason = verification.RejectionReason,
                ReviewedAt = now,
                CreatedUser = reviewerId,
                CreatedDate = now,
            };
        }

        /// <summary>
        /// Validates that a status transition is allowed and that a rejection reason is supplied when rejecting.
        /// </summary>
        /// <param name="currentStatus">The current verification status.</param>
        /// <param name="nextStatus">The desired next status.</param>
        /// <param name="rejectionReason">The rejection reason; required when <paramref name="nextStatus"/> is <see cref="VerificationStatus.Rejected"/>.</param>
        /// <exception cref="InvalidOperationException">Thrown when the transition is not permitted or a rejection reason is missing.</exception>
        private void ValidateTransition(VerificationStatus currentStatus, VerificationStatus nextStatus, string rejectionReason)
        {
            if (!this.CanTransition(currentStatus, nextStatus))
            {
                throw new InvalidOperationException($"Verification status cannot transition from {currentStatus} to {nextStatus}.");
            }

            if (nextStatus == VerificationStatus.Rejected && string.IsNullOrWhiteSpace(rejectionReason))
            {
                throw new InvalidOperationException("A rejection reason is required when rejecting a verification item.");
            }
        }
    }
}
