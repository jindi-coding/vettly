// <copyright file="WorkerStatus.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Represents the lifecycle state of a worker onboarding profile.
    /// </summary>
    public enum WorkerStatus
    {
        /// <summary>
        /// The worker profile has been started but is not complete enough for review.
        /// </summary>
        Draft = 0,

        /// <summary>
        /// The worker has supplied profile, occupation, and address details but still needs required documents.
        /// </summary>
        PendingDocuments = 1,

        /// <summary>
        /// Required onboarding information is complete and ready for a future verification workflow.
        /// </summary>
        PendingVerification = 2,

        /// <summary>
        /// The worker has passed verification. Phase 2 does not move profiles into this state.
        /// </summary>
        Verified = 3,

        /// <summary>
        /// The worker onboarding submission was rejected.
        /// </summary>
        Rejected = 4,

        /// <summary>
        /// The worker profile is blocked from marketplace use by an administrative action.
        /// </summary>
        Suspended = 5,
    }
}
