// <copyright file="PaymentStatus.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Represents the lifecycle state of a payment transaction.
    /// </summary>
    public enum PaymentStatus
    {
        /// <summary>Payment initiated but not yet confirmed by provider.</summary>
        Pending = 1,

        /// <summary>Payment has been sent to the provider and is awaiting final confirmation.</summary>
        Processing = 2,

        /// <summary>Payment successfully confirmed.</summary>
        Completed = 3,

        /// <summary>Payment failed at the provider level.</summary>
        Failed = 4,

        /// <summary>Payment was cancelled by the user.</summary>
        Cancelled = 5,

        /// <summary>Payment was refunded after completion.</summary>
        Refunded = 6,

        /// <summary>Payment is queued for a retry after a recoverable failure.</summary>
        RetryPending = 7,
    }
}
