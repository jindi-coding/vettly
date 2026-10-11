// <copyright file="HireWorkflowService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Services;

    /// <summary>
    /// Applies validated hire request workflow transitions and creates audit entries.
    /// </summary>
    internal class HireWorkflowService(IUnitOfWork unitOfWork) : IHireWorkflowService
    {
        /// <summary>Defines the allowed target statuses for each source hire request status.</summary>
        private static readonly Dictionary<HireRequestStatus, HireRequestStatus[]> AllowedTransitions = new()
        {
            [HireRequestStatus.Submitted] =
            [
                HireRequestStatus.Accepted,
                HireRequestStatus.Rejected,
                HireRequestStatus.Expired,
                HireRequestStatus.Cancelled,
            ],
            [HireRequestStatus.Accepted] =
            [
                HireRequestStatus.HiringStarted,
                HireRequestStatus.Cancelled,
                HireRequestStatus.Expired,
            ],
            [HireRequestStatus.HiringStarted] =
            [
                HireRequestStatus.Completed,
                HireRequestStatus.Cancelled,
            ],
        };

        /// <inheritdoc/>
        /// <param name="from">The current hire request status.</param>
        /// <param name="to">The desired next status.</param>
        /// <returns><c>true</c> if the transition is permitted by the workflow rules.</returns>
        public Task<bool> CanTransitionAsync(HireRequestStatus from, HireRequestStatus to)
            => Task.FromResult(AllowedTransitions.TryGetValue(from, out var allowed) && allowed.Contains(to));

        /// <inheritdoc/>
        /// <param name="request">The hire request entity to transition.</param>
        /// <param name="nextStatus">The target status to transition to.</param>
        /// <param name="actorUserId">The ID of the user performing the transition.</param>
        /// <param name="actorRole">A role label for the actor (e.g., "Employer", "Worker", "Admin").</param>
        /// <param name="reason">A short reason string stored on the hire request entity.</param>
        /// <param name="notes">Optional detailed notes stored in the history entry.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <exception cref="InvalidOperationException">Thrown when the transition is not allowed by the workflow rules.</exception>
        public async Task TransitionAsync(
            HireRequestEntity request,
            HireRequestStatus nextStatus,
            string actorUserId,
            string actorRole,
            string reason,
            string notes = "",
            CancellationToken cancellationToken = default)
        {
            if (!AllowedTransitions.TryGetValue(request.Status, out var allowed) || !allowed.Contains(nextStatus))
            {
                throw new InvalidOperationException($"Hire request cannot transition from {request.Status} to {nextStatus}.");
            }

            var previousStatus = request.Status;
            request.Status = nextStatus;

            if (nextStatus is HireRequestStatus.Accepted or HireRequestStatus.Rejected)
            {
                request.RespondedAt = DateTime.UtcNow;
            }

            if (nextStatus == HireRequestStatus.Rejected)
            {
                request.RejectionReason = reason;
            }

            if (nextStatus == HireRequestStatus.Cancelled)
            {
                request.CancelReason = reason;
            }

            if (nextStatus == HireRequestStatus.HiringStarted)
            {
                request.HiringStartedAt = DateTime.UtcNow;
            }

            var history = new HireStatusHistoryEntity
            {
                HireRequest = request,
                HireRequestId = request.Id,
                FromStatus = previousStatus,
                ToStatus = nextStatus,
                ActorUserId = actorUserId,
                ActorRole = actorRole,
                Reason = reason,
                Notes = notes,
                ChangedAt = DateTime.UtcNow,
                CreatedUser = actorUserId,
                CreatedDate = DateTime.UtcNow,
            };

            await unitOfWork.HireStatusHistoryRepository.CreateAsync(history, 0, cancellationToken);
        }
    }
}
