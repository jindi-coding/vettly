// <copyright file="WorkerOnboardingStep.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Identifies a discrete step within the worker onboarding wizard.
    /// </summary>
    public enum WorkerOnboardingStep
    {
        /// <summary>The worker provides personal profile information.</summary>
        Profile = 0,

        /// <summary>The worker supplies their residential or service-area address.</summary>
        Address = 1,

        /// <summary>The worker selects their occupations and specialisations.</summary>
        Occupations = 2,

        /// <summary>The worker uploads required identity and qualification documents.</summary>
        Documents = 3,

        /// <summary>The worker submits their complete profile for verification review.</summary>
        VerificationSubmission = 4,

        /// <summary>The worker pays the verification activation fee.</summary>
        VerificationPayment = 5,

        /// <summary>The worker monitors the outcome of their verification submission.</summary>
        ReviewStatus = 6,
    }
}
