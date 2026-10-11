// <copyright file="HireContractStatus.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Lifecycle states for a hiring contract created from an accepted hire request.
    /// </summary>
    public enum HireContractStatus
    {
        /// <summary>The contract is currently active and the engagement is in progress.</summary>
        Active = 1,

        /// <summary>The engagement has been successfully completed.</summary>
        Completed = 2,

        /// <summary>The contract was cancelled before completion.</summary>
        Cancelled = 3,
    }
}
