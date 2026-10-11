// <copyright file="EntitlementStatus.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Represents the current state of a billing entitlement.
    /// </summary>
    public enum EntitlementStatus
    {
        /// <summary>The entitlement is active and can be used.</summary>
        Active = 1,

        /// <summary>The entitlement has passed its expiry date.</summary>
        Expired = 2,

        /// <summary>The entitlement has been manually revoked by an admin.</summary>
        Revoked = 3,

        /// <summary>The entitlement has been fully consumed.</summary>
        Consumed = 4,

        /// <summary>The entitlement has been created but is not yet active.</summary>
        Pending = 5,
    }
}
