// <copyright file="PaymentType.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Distinguishes what the payment was for.
    /// </summary>
    public enum PaymentType
    {
        /// <summary>Payment for unlocking a worker's contact details.</summary>
        ProfileUnlock = 1,

        /// <summary>Payment for an employer subscription plan.</summary>
        Subscription = 2,

        /// <summary>Payment for activating a worker's verified profile.</summary>
        WorkerActivation = 3,

        /// <summary>Payment for a bundle of profile unlock credits.</summary>
        UnlockCredits = 4,

        /// <summary>Payment for a standalone bundle of hire credits.</summary>
        HireCreditsPurchase = 5,
    }
}
