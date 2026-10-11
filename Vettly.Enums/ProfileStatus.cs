// <copyright file="ProfileStatus.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Represents the current review and visibility state of a worker profile.
    /// </summary>
    public enum ProfileStatus
    {
        /// <summary>Profile created but incomplete.</summary>
        Draft = 0,

        /// <summary>All required information and documents have been submitted.</summary>
        Submitted = 1,

        /// <summary>Activation fee has not yet been paid.</summary>
        PaymentPending = 2,

        /// <summary>An admin is reviewing the submitted documents.</summary>
        UnderReview = 3,

        /// <summary>At least one occupation has been verified but others are still pending.</summary>
        PartiallyVerified = 4,

        /// <summary>At least one occupation has been fully verified.</summary>
        Verified = 5,

        /// <summary>Verification failed and the profile was rejected.</summary>
        Rejected = 6,

        /// <summary>The profile has been suspended by an admin.</summary>
        Suspended = 7,

        /// <summary>The profile has been deactivated by the user or an admin.</summary>
        Deactivated = 8,
    }
}
