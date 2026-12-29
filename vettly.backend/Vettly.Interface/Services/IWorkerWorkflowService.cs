// <copyright file="IWorkerWorkflowService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto.Response;
    using Vettly.Entities;
    using Vettly.Enums;

    /// <summary>
    /// Centralizes worker onboarding status transitions and completeness calculations.
    /// </summary>
    public interface IWorkerWorkflowService
    {
        /// <summary>
        /// Calculates the appropriate next draft status for the worker based on profile completeness.
        /// </summary>
        /// <param name="profile">The worker profile entity to evaluate.</param>
        /// <returns>The next <see cref="WorkerStatus"/> value the profile should be set to.</returns>
        WorkerStatus DetermineNextDraftStatus(WorkerProfileEntity profile);

        /// <summary>
        /// Calculates a 0–100 completeness percentage for the worker profile.
        /// </summary>
        /// <param name="profile">The worker profile entity to evaluate.</param>
        /// <returns>An integer between 0 and 100 representing profile completeness.</returns>
        int CalculateCompleteness(WorkerProfileEntity profile);

        /// <summary>
        /// Returns whether the given status transition is permitted by the onboarding workflow rules.
        /// </summary>
        /// <param name="currentStatus">The current worker status.</param>
        /// <param name="nextStatus">The target status being requested.</param>
        /// <returns>True if the transition is allowed; otherwise false.</returns>
        bool CanTransition(WorkerStatus currentStatus, WorkerStatus nextStatus);

        /// <summary>
        /// Applies a status transition to the worker profile entity.
        /// </summary>
        /// <param name="profile">The worker profile entity to update.</param>
        /// <param name="nextStatus">The target status to apply.</param>
        void Transition(WorkerProfileEntity profile, WorkerStatus nextStatus);

        /// <summary>
        /// Constructs the standard onboarding response DTO from the current state of a worker profile.
        /// </summary>
        /// <param name="profile">The worker profile entity to project.</param>
        /// <returns>An onboarding response DTO reflecting the profile's current state and next steps.</returns>
        WorkerOnboardingResponseDto CreateResponse(WorkerProfileEntity profile);

        /// <summary>
        /// Calculates the onboarding progress DTO for the given worker profile.
        /// </summary>
        /// <param name="profile">The worker profile entity to evaluate.</param>
        /// <returns>An onboarding progress DTO including percentage complete and the current step.</returns>
        WorkerOnboardingProgressDto CalculateProgress(WorkerProfileEntity profile);
    }
}
