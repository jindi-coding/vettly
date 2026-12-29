// <copyright file="ReviewModerationStatus.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Moderation state of a written review.
    /// </summary>
    public enum ReviewModerationStatus
    {
        /// <summary>The review has been approved and is publicly visible.</summary>
        Approved = 1,

        /// <summary>The review is awaiting moderation.</summary>
        Pending = 2,

        /// <summary>An admin is actively reviewing the content.</summary>
        UnderReview = 3,

        /// <summary>The review has been removed from public view.</summary>
        Removed = 4,
    }
}
