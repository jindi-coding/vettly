// <copyright file="SubscriptionTier.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Defines available subscription tiers for Employers.
    /// </summary>
    public enum SubscriptionTier
    {
        /// <summary>
        /// Access to a limited number of profile unlocks per month.
        /// </summary>
        Basic = 1,

        /// <summary>
        /// Access to a higher quota of profile unlocks per month.
        /// </summary>
        Professional = 2,

        /// <summary>
        /// Unlimited profile unlocks per month.
        /// </summary>
        Enterprise = 3,
    }
}
