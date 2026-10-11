// <copyright file="SubscriptionStatus.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Represents the lifecycle state of an employer subscription.
    /// </summary>
    public enum SubscriptionStatus
    {
        /// <summary>The subscription has been created but payment has not yet been confirmed.</summary>
        PendingPayment = 1,

        /// <summary>The subscription is active and the employer has full access.</summary>
        Active = 2,

        /// <summary>A renewal payment was attempted but failed; access may be restricted.</summary>
        PastDue = 3,

        /// <summary>The subscription was cancelled before its natural expiry.</summary>
        Cancelled = 4,

        /// <summary>The subscription has reached its end date without renewal.</summary>
        Expired = 5,

        /// <summary>Legacy alias for subscriptions that have expired; retained for backward compatibility.</summary>
        SubscriptionExpired = 6,
    }
}
