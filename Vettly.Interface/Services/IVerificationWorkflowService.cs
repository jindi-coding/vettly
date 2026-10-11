// <copyright file="IVerificationWorkflowService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Entities;
    using Vettly.Enums;

    /// <summary>
    /// Centralizes valid verification and document review workflow transitions.
    /// </summary>
    public interface IVerificationWorkflowService
    {
        /// <summary>
        /// Returns whether the given status transition is permitted by the verification workflow rules.
        /// </summary>
        /// <param name="currentStatus">The current verification status.</param>
        /// <param name="nextStatus">The target status being requested.</param>
        /// <returns>True if the transition is allowed; otherwise false.</returns>
        bool CanTransition(VerificationStatus currentStatus, VerificationStatus nextStatus);

        /// <summary>
        /// Applies a status transition to a profile document, updating audit fields and returning a history entry.
        /// </summary>
        /// <param name="document">The profile document entity to transition.</param>
        /// <param name="nextStatus">The target status to transition to.</param>
        /// <param name="reviewerId">The user ID of the reviewer performing the transition.</param>
        /// <param name="notes">Optional supplementary notes for the history entry.</param>
        /// <param name="rejectionReason">The reason for rejection if the document is being rejected.</param>
        /// <returns>A new history entity recording the transition.</returns>
        VerificationHistoryEntity TransitionDocument(
            ProfileDocumentEntity document,
            VerificationStatus nextStatus,
            string reviewerId,
            string notes = "",
            string rejectionReason = "");

        /// <summary>
        /// Applies a status transition to a verification record, updating audit fields and returning a history entry.
        /// </summary>
        /// <param name="verification">The verification entity to transition.</param>
        /// <param name="nextStatus">The target status to transition to.</param>
        /// <param name="reviewerId">The user ID of the reviewer performing the transition.</param>
        /// <param name="notes">Optional supplementary notes for the history entry.</param>
        /// <param name="rejectionReason">The reason for rejection if the verification is being rejected.</param>
        /// <returns>A new history entity recording the transition.</returns>
        VerificationHistoryEntity TransitionVerification(
            VerificationEntity verification,
            VerificationStatus nextStatus,
            string reviewerId,
            string notes = "",
            string rejectionReason = "");
    }
}
