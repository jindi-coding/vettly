// <copyright file="AdminAccessStatus.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Represents the current state of an admin access record.
    /// </summary>
    public enum AdminAccessStatus
    {
        /// <summary>The admin access record has been created but not yet activated.</summary>
        Pending = 1,

        /// <summary>The admin access is currently active and the user can log in.</summary>
        Active = 2,

        /// <summary>The admin access has been revoked and the user no longer has admin privileges.</summary>
        Revoked = 3,
    }
}
