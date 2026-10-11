// <copyright file="BillingPlanType.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Represents the type of billing plan available on the platform.
    /// </summary>
    public enum BillingPlanType
    {
        /// <summary>A single one-time purchase plan.</summary>
        OneTime = 1,

        /// <summary>A recurring subscription plan.</summary>
        Subscription = 2,

        /// <summary>A bundle of profile unlock credits purchased at once.</summary>
        UnlockPackage = 3,

        /// <summary>A premium support access plan.</summary>
        PremiumSupport = 4,

        /// <summary>An employer marketplace access plan.</summary>
        EmployerAccess = 5,

        /// <summary>A worker verification activation plan.</summary>
        WorkerVerification = 6,

        /// <summary>A bundle of hire credits purchased at once.</summary>
        HireCreditsPackage = 7,
    }
}
