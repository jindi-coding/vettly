// <copyright file="UserType.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Identifies the role category of an application user.
    /// </summary>
    public enum UserType
    {
        /// <summary>A worker who builds a profile and seeks employment opportunities.</summary>
        Worker,

        /// <summary>An employer who searches for and hires workers.</summary>
        Employer,

        /// <summary>A third-party service provider with platform access.</summary>
        ServiceProvider,

        /// <summary>A platform administrator with elevated access rights.</summary>
        Admin,
    }
}
