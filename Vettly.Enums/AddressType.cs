// <copyright file="AddressType.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Classifies the intended purpose or context of an address record.
    /// </summary>
    public enum AddressType
    {
        /// <summary>The primary residential address of a worker.</summary>
        Home,

        /// <summary>A work-related address.</summary>
        Work,

        /// <summary>The registered business address of an employer.</summary>
        Business,

        /// <summary>A geographic area in which a worker is willing to provide services.</summary>
        ServiceArea,
    }
}
