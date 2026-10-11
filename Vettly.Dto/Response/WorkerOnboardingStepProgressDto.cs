// <copyright file="WorkerOnboardingStepProgressDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    using Vettly.Enums;

    /// <summary>
    /// Progress detail for a single worker onboarding step.
    /// </summary>
    public class WorkerOnboardingStepProgressDto
    {
        /// <summary>Gets or sets the onboarding step this record describes.</summary>
        public required WorkerOnboardingStep Step { get; set; }

        /// <summary>Gets or sets the human-readable label for this step.</summary>
        public required string Label { get; set; }

        /// <summary>Gets or sets a value indicating whether this step has been completed.</summary>
        public required bool IsCompleted { get; set; }

        /// <summary>Gets or sets a value indicating whether this step is mandatory for verification submission.</summary>
        public required bool IsRequired { get; set; }

        /// <summary>Gets or sets the reason this step is not yet complete; empty when already completed.</summary>
        public required string MissingReason { get; set; }

        /// <summary>Gets or sets the label for the call-to-action button for this step.</summary>
        public string ActionLabel { get; set; } = string.Empty;

        /// <summary>Gets or sets the relative URL the call-to-action button navigates to.</summary>
        public string ActionHref { get; set; } = string.Empty;

        /// <summary>Gets or sets a short status label displayed alongside the step (e.g., "Pending", "Approved").</summary>
        public string StatusLabel { get; set; } = string.Empty;
    }
}
