// <copyright file="WorkerOnboardingProgressDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    using Vettly.Enums;

    /// <summary>
    /// Comprehensive onboarding progress summary for a worker, including step status and eligibility to submit.
    /// </summary>
    public class WorkerOnboardingProgressDto
    {
        /// <summary>Gets or sets the worker's profile identifier.</summary>
        public required int ProfileId { get; set; }

        /// <summary>Gets or sets the user identifier associated with the worker profile.</summary>
        public required string UserId { get; set; }

        /// <summary>Gets or sets the current lifecycle status of the worker.</summary>
        public required WorkerStatus WorkerStatus { get; set; }

        /// <summary>Gets or sets the current onboarding state (e.g., InProgress, Submitted).</summary>
        public required WorkerOnboardingState State { get; set; }

        /// <summary>Gets or sets the completion percentage across all required onboarding steps.</summary>
        public required int CompletionPercentage { get; set; }

        /// <summary>Gets or sets a value indicating whether the profile is still in draft status.</summary>
        public required bool IsDraft { get; set; }

        /// <summary>Gets or sets a value indicating whether all mandatory steps are complete and the worker can submit for verification.</summary>
        public required bool CanSubmitForVerification { get; set; }

        /// <summary>Gets or sets the verification status, if verification has been initiated.</summary>
        public VerificationStatus? VerificationStatus { get; set; }

        /// <summary>Gets or sets the payment status for the verification fee, if applicable.</summary>
        public PaymentStatus? PaymentStatus { get; set; }

        /// <summary>Gets or sets a value indicating whether a verification payment must be made before submission.</summary>
        public bool PaymentRequired { get; set; }

        /// <summary>Gets or sets the UTC date and time when the worker submitted for verification.</summary>
        public DateTime? SubmittedAt { get; set; }

        /// <summary>Gets or sets the per-step progress details.</summary>
        public required List<WorkerOnboardingStepProgressDto> Steps { get; set; }

        /// <summary>Gets or sets the onboarding steps not yet completed.</summary>
        public required List<WorkerOnboardingStep> MissingSteps { get; set; }

        /// <summary>Gets or sets human-readable labels for the incomplete steps.</summary>
        public required List<string> MissingStepLabels { get; set; }
    }
}
