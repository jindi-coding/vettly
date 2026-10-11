// <copyright file="HireRequestStatus.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Lifecycle states for an employer-to-worker hire request.
    /// </summary>
    public enum HireRequestStatus
    {
        /// <summary>The hire request has been submitted by the employer and is awaiting a worker decision.</summary>
        Submitted = 1,

        /// <summary>The worker has accepted the hire request.</summary>
        Accepted = 2,

        /// <summary>The worker has rejected the hire request.</summary>
        Rejected = 3,

        /// <summary>The hire request expired before the worker responded.</summary>
        Expired = 4,

        /// <summary>The hire request was cancelled by the employer before a worker decision.</summary>
        Cancelled = 5,

        /// <summary>The hiring engagement has commenced following acceptance.</summary>
        HiringStarted = 6,

        /// <summary>The engagement has been marked as completed by the employer.</summary>
        Completed = 7,
    }
}
