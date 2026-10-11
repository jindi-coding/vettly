// <copyright file="NotificationType.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Categorises the type of notification for display and filtering purposes.
    /// </summary>
    public enum NotificationType
    {
        /// <summary>Worker's verification was approved.</summary>
        VerificationApproved = 1,

        /// <summary>Worker's verification was rejected.</summary>
        VerificationRejected = 2,

        /// <summary>Worker's verification is pending admin review.</summary>
        VerificationPending = 3,

        /// <summary>A ServiceProvider viewed the worker's profile.</summary>
        ProfileViewed = 4,

        /// <summary>A ServiceProvider unlocked the worker's contact details.</summary>
        ProfileUnlocked = 5,

        /// <summary>A payment was successfully processed.</summary>
        PaymentSuccess = 6,

        /// <summary>A payment failed.</summary>
        PaymentFailed = 7,

        /// <summary>A subscription is about to expire.</summary>
        SubscriptionExpiring = 8,

        /// <summary>A subscription was renewed.</summary>
        SubscriptionRenewed = 9,

        /// <summary>General platform announcement.</summary>
        SystemAnnouncement = 10,

        /// <summary>An employer sent a worker a hire request.</summary>
        HireRequestSubmitted = 11,

        /// <summary>A worker accepted a hire request.</summary>
        HireRequestAccepted = 12,

        /// <summary>A worker rejected a hire request.</summary>
        HireRequestRejected = 13,

        /// <summary>A hiring contract has started.</summary>
        HiringStarted = 14,

        /// <summary>A hire request expired before a decision was made.</summary>
        HireRequestExpired = 15,

        /// <summary>An employer marked a hire engagement as completed, unlocking rating eligibility.</summary>
        HireRequestCompleted = 16,

        /// <summary>A rating was submitted for the user.</summary>
        RatingReceived = 17,

        /// <summary>A review dispute was opened against the user's rating.</summary>
        ReviewDisputeOpened = 18,

        /// <summary>A review dispute was resolved by admin.</summary>
        ReviewDisputeResolved = 19,
    }
}
