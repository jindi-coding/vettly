// <copyright file="EmployerLifecycleStatus.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Represents the employer onboarding lifecycle before hiring workflows are enabled.
    /// </summary>
    public enum EmployerLifecycleStatus
    {
        /// <summary>The employer account has been registered but setup is incomplete.</summary>
        Registered = 0,

        /// <summary>The employer has completed their company profile setup.</summary>
        CompanyProfileSetup = 1,

        /// <summary>The employer is eligible to purchase a subscription.</summary>
        SubscriptionEligible = 2,

        /// <summary>The employer has an active subscription and can access hiring features.</summary>
        HiringAccess = 3,

        /// <summary>The employer account has been suspended.</summary>
        Suspended = 4,
    }
}
