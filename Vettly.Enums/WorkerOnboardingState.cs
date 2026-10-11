// <copyright file="WorkerOnboardingState.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Represents the overall progression state of a worker's onboarding workflow.
    /// </summary>
    public enum WorkerOnboardingState
    {
        /// <summary>The onboarding process has been started but is not yet ready to submit.</summary>
        Draft = 0,

        /// <summary>All required information has been provided and the worker is ready to submit.</summary>
        ReadyForSubmission = 1,

        /// <summary>The worker has submitted their profile for admin verification.</summary>
        SubmittedForVerification = 2,

        /// <summary>The worker has been fully verified and is active on the marketplace.</summary>
        Verified = 3,

        /// <summary>The verification submission was rejected and the worker must remedy issues.</summary>
        Rejected = 4,

        /// <summary>The worker profile has been suspended by an administrator.</summary>
        Suspended = 5,
    }
}
