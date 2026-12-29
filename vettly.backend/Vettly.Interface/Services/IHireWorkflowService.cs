// <copyright file="IHireWorkflowService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Entities;
    using Vettly.Enums;

    /// <summary>
    /// Centralized state machine for hire request lifecycle transitions.
    /// </summary>
    public interface IHireWorkflowService
    {
        /// <summary>
        /// Returns whether the given status transition is permitted by the workflow rules.
        /// </summary>
        /// <param name="from">The current hire request status.</param>
        /// <param name="to">The target status being requested.</param>
        /// <returns>True if the transition is allowed; otherwise false.</returns>
        Task<bool> CanTransitionAsync(HireRequestStatus from, HireRequestStatus to);

        /// <summary>
        /// Applies a status transition to the hire request, updates audit timestamps, and persists the history entry.
        /// </summary>
        /// <param name="request">The hire request entity to transition.</param>
        /// <param name="nextStatus">The target status to transition to.</param>
        /// <param name="actorUserId">The user ID of the actor performing the transition.</param>
        /// <param name="actorRole">The role of the actor (e.g., "Employer", "Worker", "Admin").</param>
        /// <param name="reason">The reason for the transition.</param>
        /// <param name="notes">Optional supplementary notes for the history entry.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <exception cref="InvalidOperationException">When the requested transition is not permitted from the current status.</exception>
        Task TransitionAsync(
            HireRequestEntity request,
            HireRequestStatus nextStatus,
            string actorUserId,
            string actorRole,
            string reason,
            string notes = "",
            CancellationToken cancellationToken = default);
    }
}
