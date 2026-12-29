// <copyright file="RatingStatus.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Lifecycle state of a rating record.
    /// </summary>
    public enum RatingStatus
    {
        /// <summary>The rating window is open but the user has not yet submitted a rating.</summary>
        Pending = 1,

        /// <summary>The rating has been submitted and is visible.</summary>
        Submitted = 2,

        /// <summary>The rating has been locked and can no longer be modified.</summary>
        Locked = 3,

        /// <summary>A dispute has been opened against the rating.</summary>
        Disputed = 4,

        /// <summary>The rating has been reviewed and moderated by an admin.</summary>
        Moderated = 5,

        /// <summary>The rating has been removed from public view.</summary>
        Removed = 6,
    }
}
