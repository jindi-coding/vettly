// <copyright file="ReviewCycleStatus.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// State of a monthly engagement review cycle.
    /// </summary>
    public enum ReviewCycleStatus
    {
        /// <summary>The review cycle has been created but the rating window has not yet opened.</summary>
        Pending = 1,

        /// <summary>The rating window is open and participants can submit ratings.</summary>
        Open = 2,

        /// <summary>The review cycle has closed and all ratings have been recorded.</summary>
        Completed = 3,

        /// <summary>The review cycle window closed without any ratings being submitted.</summary>
        Expired = 4,
    }
}
