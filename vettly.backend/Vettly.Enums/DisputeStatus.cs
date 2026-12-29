// <copyright file="DisputeStatus.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Lifecycle state of a review dispute.
    /// </summary>
    public enum DisputeStatus
    {
        /// <summary>The dispute has been filed and is awaiting admin review.</summary>
        Open = 1,

        /// <summary>An admin is actively reviewing the dispute.</summary>
        UnderReview = 2,

        /// <summary>The dispute has been resolved by an admin.</summary>
        Resolved = 3,

        /// <summary>The dispute was rejected as invalid or unfounded.</summary>
        Rejected = 4,

        /// <summary>The disputed review was removed as a result of the dispute outcome.</summary>
        Removed = 5,
    }
}
