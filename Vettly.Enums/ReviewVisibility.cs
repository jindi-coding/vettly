// <copyright file="ReviewVisibility.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Controls who can read the written review text.
    /// </summary>
    public enum ReviewVisibility
    {
        /// <summary>The review is visible to all platform users.</summary>
        Public = 1,

        /// <summary>The review is visible only to employers.</summary>
        EmployerOnly = 2,

        /// <summary>The review is visible only to workers.</summary>
        WorkerOnly = 3,

        /// <summary>The review is visible only to platform administrators.</summary>
        AdminOnly = 4,
    }
}
