// <copyright file="LifeStatus.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// The Home Affairs alive/deceased fact for a South African identity number, as returned by a
    /// <c>home_affairs_real_time_idv</c> check. This is independent of the technical
    /// <see cref="VerificationStatus"/> of the check that produced it: a deceased result is a
    /// successfully completed check, not a failed one.
    /// </summary>
    public enum LifeStatus
    {
        /// <summary>Home Affairs has no death record for this identity number.</summary>
        Alive = 0,

        /// <summary>Home Affairs holds a death record for this identity number.</summary>
        Deceased = 1,

        /// <summary>The provider did not return a conclusive alive/deceased determination.</summary>
        Unknown = 2,
    }
}
