// <copyright file="CertificationVerificationStatus.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Represents the lifecycle state of a worker certification document.
    /// </summary>
    public enum CertificationVerificationStatus
    {
        /// <summary>The certification has been uploaded and is awaiting admin review.</summary>
        Uploaded = 0,

        /// <summary>The certification is currently under admin review.</summary>
        UnderReview = 1,

        /// <summary>The certification has been verified and is trusted.</summary>
        Verified = 2,

        /// <summary>The certification was rejected; the worker should re-upload.</summary>
        Rejected = 3,

        /// <summary>The certification has passed its expiry date.</summary>
        Expired = 4,
    }
}
