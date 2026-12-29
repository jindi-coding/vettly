// <copyright file="WorkerWorkflowService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Vettly.Dto.Response;
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Services;

    /// <summary>
    /// Implements explicit worker onboarding workflow rules without introducing handler-style architecture.
    /// </summary>
    internal class WorkerWorkflowService : IWorkerWorkflowService
    {
        /// <inheritdoc/>
        public WorkerStatus DetermineNextDraftStatus(WorkerProfileEntity profile)
        {
            if (profile.WorkerStatus is WorkerStatus.Suspended or WorkerStatus.Verified)
            {
                return profile.WorkerStatus;
            }

            if (!HasProfile(profile) || !HasOccupation(profile) || !HasAddress(profile))
            {
                return WorkerStatus.Draft;
            }

            if (!HasDocuments(profile))
            {
                return WorkerStatus.PendingDocuments;
            }

            return WorkerStatus.PendingVerification;
        }

        /// <inheritdoc/>
        public int CalculateCompleteness(WorkerProfileEntity profile)
        {
            return this.CalculateProgress(profile).CompletionPercentage;
        }

        /// <inheritdoc/>
        public bool CanTransition(WorkerStatus currentStatus, WorkerStatus nextStatus)
        {
            if (currentStatus == nextStatus)
            {
                return true;
            }

            return currentStatus switch
            {
                WorkerStatus.Draft => nextStatus is WorkerStatus.PendingDocuments or WorkerStatus.PendingVerification or WorkerStatus.Suspended,
                WorkerStatus.PendingDocuments => nextStatus is WorkerStatus.Draft or WorkerStatus.PendingVerification or WorkerStatus.Suspended,
                WorkerStatus.PendingVerification => nextStatus is WorkerStatus.Draft or WorkerStatus.Suspended,
                WorkerStatus.Rejected => nextStatus is WorkerStatus.Draft or WorkerStatus.Suspended,
                WorkerStatus.Verified => nextStatus is WorkerStatus.Suspended,
                WorkerStatus.Suspended => false,
                _ => false,
            };
        }

        /// <inheritdoc/>
        public void Transition(WorkerProfileEntity profile, WorkerStatus nextStatus)
        {
            if (!this.CanTransition(profile.WorkerStatus, nextStatus))
            {
                throw new InvalidOperationException($"Worker status cannot transition from {profile.WorkerStatus} to {nextStatus}.");
            }

            profile.WorkerStatus = nextStatus;
            profile.CompletenessPercentage = this.CalculateCompleteness(profile);

            if (nextStatus == WorkerStatus.PendingVerification)
            {
                profile.OnboardingSubmittedAt ??= DateTime.UtcNow;
            }
        }

        /// <inheritdoc/>
        public WorkerOnboardingResponseDto CreateResponse(WorkerProfileEntity profile)
        {
            return new WorkerOnboardingResponseDto
            {
                ProfileId = profile.Id,
                UserId = profile.UserId,
                FirstName = profile.FirstName,
                LastName = profile.LastName,
                WorkerStatus = profile.WorkerStatus,
                CompletenessPercentage = profile.CompletenessPercentage,
                HasCoreProfile = HasCoreProfile(profile),
                HasOccupation = HasOccupation(profile),
                HasAddress = HasAddress(profile),
                HasRequiredInformation = HasRequiredInformation(profile),
            };
        }

        /// <inheritdoc/>
        public WorkerOnboardingProgressDto CalculateProgress(WorkerProfileEntity profile)
        {
            var steps = new List<WorkerOnboardingStepProgressDto>
            {
                CreateStep(
                    WorkerOnboardingStep.Profile,
                    "Profile Info",
                    HasProfile(profile),
                    "Complete your profile details and required identity information.",
                    "Edit profile",
                    "/worker/profile"),
                CreateStep(
                    WorkerOnboardingStep.Address,
                    "Address",
                    HasAddress(profile),
                    "Add at least one address.",
                    "Edit address",
                    "/worker/address"),
                CreateStep(
                    WorkerOnboardingStep.Occupations,
                    "Occupations",
                    HasOccupation(profile),
                    "Select at least one occupation.",
                    "Edit occupations",
                    "/worker/occupations"),
                CreateStep(
                    WorkerOnboardingStep.Documents,
                    "Documents",
                    HasDocuments(profile),
                    "Upload at least one active verification document.",
                    "Manage documents",
                    "/worker/documents"),
                CreateStep(
                    WorkerOnboardingStep.VerificationSubmission,
                    "Verification submission",
                    HasVerificationSubmission(profile),
                    "Submit onboarding for verification.",
                    "Submit verification",
                    "/worker/verification"),
                CreateStep(
                    WorkerOnboardingStep.VerificationPayment,
                    "Verification Payment",
                    false,
                    "Complete the verification payment.",
                    "Pay verification fee",
                    "/worker/payments/verification"),
                CreateStep(
                    WorkerOnboardingStep.ReviewStatus,
                    "Review Status",
                    profile.WorkerStatus is WorkerStatus.Verified,
                    "Await verification review.",
                    "View review status",
                    "/worker/verification/status"),
            };

            var completedSteps = steps.Count(step => step.IsCompleted);
            var missingSteps = steps.Where(step => !step.IsCompleted).ToList();
            var canSubmit = steps
                .Where(step => step.Step is not WorkerOnboardingStep.VerificationSubmission
                    and not WorkerOnboardingStep.VerificationPayment
                    and not WorkerOnboardingStep.ReviewStatus)
                .All(step => step.IsCompleted);

            return new WorkerOnboardingProgressDto
            {
                ProfileId = profile.Id,
                UserId = profile.UserId,
                WorkerStatus = profile.WorkerStatus,
                State = DetermineOnboardingState(profile, canSubmit),
                CompletionPercentage = completedSteps * 100 / steps.Count,
                IsDraft = !HasVerificationSubmission(profile),
                CanSubmitForVerification = canSubmit && !HasVerificationSubmission(profile),
                SubmittedAt = profile.OnboardingSubmittedAt,
                Steps = steps,
                MissingSteps = missingSteps.Select(step => step.Step).ToList(),
                MissingStepLabels = missingSteps.Select(step => step.Label).ToList(),
            };
        }

        /// <summary>
        /// Builds a single onboarding step progress DTO from discrete status fields.
        /// </summary>
        /// <param name="step">The onboarding step enum value.</param>
        /// <param name="label">The human-readable step label.</param>
        /// <param name="isCompleted">Whether the step has been completed.</param>
        /// <param name="missingReason">The reason shown to the worker when the step is incomplete.</param>
        /// <param name="actionLabel">The label for the call-to-action link.</param>
        /// <param name="actionHref">The relative URL for the call-to-action link.</param>
        /// <returns>A populated step progress DTO.</returns>
        private static WorkerOnboardingStepProgressDto CreateStep(
            WorkerOnboardingStep step,
            string label,
            bool isCompleted,
            string missingReason,
            string actionLabel,
            string actionHref)
        {
            return new WorkerOnboardingStepProgressDto
            {
                Step = step,
                Label = label,
                IsCompleted = isCompleted,
                IsRequired = true,
                MissingReason = isCompleted ? string.Empty : missingReason,
                ActionLabel = actionLabel,
                ActionHref = actionHref,
                StatusLabel = isCompleted ? "Completed" : "Missing",
            };
        }

        /// <summary>
        /// Maps the current worker status and readiness flags to a high-level onboarding state enum value.
        /// </summary>
        /// <param name="profile">The worker profile entity.</param>
        /// <param name="canSubmit">Whether the non-submission mandatory steps are all completed.</param>
        /// <returns>The resolved <see cref="WorkerOnboardingState"/>.</returns>
        private static WorkerOnboardingState DetermineOnboardingState(WorkerProfileEntity profile, bool canSubmit)
        {
            return profile.WorkerStatus switch
            {
                WorkerStatus.Suspended => WorkerOnboardingState.Suspended,
                WorkerStatus.Verified => WorkerOnboardingState.Verified,
                WorkerStatus.Rejected => WorkerOnboardingState.Rejected,
                WorkerStatus.PendingVerification => WorkerOnboardingState.SubmittedForVerification,
                _ => HasVerificationSubmission(profile)
                    ? WorkerOnboardingState.SubmittedForVerification
                    : canSubmit
                        ? WorkerOnboardingState.ReadyForSubmission
                        : WorkerOnboardingState.Draft,
            };
        }

        /// <summary>Returns true when the profile has both a core profile and required identity information.</summary>
        private static bool HasProfile(WorkerProfileEntity profile)
        {
            return HasCoreProfile(profile) && HasRequiredInformation(profile);
        }

        /// <summary>Returns true when core profile and country/location fields are provided.</summary>
        private static bool HasCoreProfile(WorkerProfileEntity profile)
        {
            return profile.NationalityId > 0 &&
                   profile.CurrentCountryId > 0 &&
                   profile.WorkCountryId > 0 &&
                   !string.IsNullOrWhiteSpace(profile.FirstName) &&
                   !string.IsNullOrWhiteSpace(profile.LastName);
        }

        /// <summary>Returns true when the profile has at least one occupation assigned.</summary>
        private static bool HasOccupation(WorkerProfileEntity profile)
        {
            return profile.Occupations.Any();
        }

        /// <summary>Returns true when the profile has at least one address with a non-empty location, city, or province.</summary>
        private static bool HasAddress(WorkerProfileEntity profile)
        {
            return profile.Addresses.Any(address =>
                !string.IsNullOrWhiteSpace(address.Location) ||
                !string.IsNullOrWhiteSpace(address.City) ||
                !string.IsNullOrWhiteSpace(address.Province));
        }

        /// <summary>Returns true when the identity answer has the matching document number.</summary>
        private static bool HasRequiredInformation(WorkerProfileEntity profile)
        {
            return profile.HasSouthAfricanId
                ? !string.IsNullOrWhiteSpace(profile.IdentityNumber)
                : !string.IsNullOrWhiteSpace(profile.PassportNumber);
        }

        /// <summary>Returns true when the profile has at least one active, non-expired document in a submitted, under-review, or approved state.</summary>
        private static bool HasDocuments(WorkerProfileEntity profile)
        {
            return profile.Documents
                .Where(document => document.IsActive)
                .GroupBy(document => document.DocumentType)
                .Select(group => group
                    .OrderByDescending(document => document.SubmittedAt)
                    .ThenByDescending(document => document.Id)
                    .First())
                .Any(document =>
                    document.Status is (VerificationStatus.Submitted or VerificationStatus.UnderReview or VerificationStatus.Approved) &&
                    (!document.ExpiresAt.HasValue || document.ExpiresAt.Value > DateTime.UtcNow));
        }

        /// <summary>Returns true when the worker has already submitted their onboarding for verification review.</summary>
        private static bool HasVerificationSubmission(WorkerProfileEntity profile)
        {
            if (profile.OnboardingSubmittedAt.HasValue ||
                profile.WorkerStatus is WorkerStatus.PendingVerification or WorkerStatus.Verified)
            {
                return true;
            }

            return profile.Occupations.Any(occupation =>
                occupation.Verifications.Any(verification =>
                    verification.Status is VerificationStatus.Submitted or VerificationStatus.UnderReview or VerificationStatus.Approved));
        }
    }
}
