// <copyright file="AccountLifecycleStatus.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Represents the lifecycle state of a user account on the platform.
    /// </summary>
    public enum AccountLifecycleStatus
    {
        /// <summary>Account has been created but is awaiting activation or approval.</summary>
        Pending = 0,

        /// <summary>Account is active and fully accessible.</summary>
        Active = 1,

        /// <summary>Account has been suspended and access is restricted.</summary>
        Suspended = 2,

        /// <summary>Account has been permanently deleted.</summary>
        Deleted = 3,
    }
}
