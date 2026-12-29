// <copyright file="VerificationStatus.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Represents the review lifecycle for worker verification records and uploaded documents.
    /// </summary>
    public enum VerificationStatus
    {
        /// <summary>The record has been submitted and is awaiting admin review.</summary>
        Submitted = 0,

        /// <summary>An admin is actively reviewing the record.</summary>
        UnderReview = 1,

        /// <summary>The record has been reviewed and approved.</summary>
        Approved = 2,

        /// <summary>The record was reviewed and rejected.</summary>
        Rejected = 3,

        /// <summary>The record has passed its expiry date.</summary>
        Expired = 4,

        /// <summary>The record was revoked after approval.</summary>
        Revoked = 5,

        /// <summary>The provider or manual workflow has been started but has not returned a result.</summary>
        InProgress = 6,

        /// <summary>The provider accepted the request and Vettly is waiting for a final result.</summary>
        Processing = 7,

        /// <summary>The provider completed the request and returned a failed verification result.</summary>
        Failed = 8,

        /// <summary>The request needs admin review before a final decision can be made.</summary>
        RequiresManualReview = 9,

        /// <summary>The worker must submit corrected information before the check can continue.</summary>
        RequiresResubmission = 10,

        /// <summary>The configured provider is unavailable, unauthorized, or out of credits.</summary>
        ProviderUnavailable = 11,

        /// <summary>Backward-compatible alias for documents uploaded before Phase 3 naming was introduced.</summary>
        Pending = Submitted,

        /// <summary>Backward-compatible alias for review records created before Phase 3 naming was introduced.</summary>
        InReview = UnderReview,

        /// <summary>Alias used by manual document review workflows.</summary>
        Uploaded = Submitted,

        /// <summary>Alias used by trust badges and provider summaries.</summary>
        Verified = Approved,
    }
}
