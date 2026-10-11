// <copyright file="VerificationProviderType.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Identifies the provider family responsible for a verification check.
    /// </summary>
    public enum VerificationProviderType
    {
        /// <summary>Manual Vettly admin review.</summary>
        Manual = 0,

        /// <summary>Smile ID identity verification provider.</summary>
        SmileId = 1,

        /// <summary>VerifyNow South African verification provider.</summary>
        VerifyNow = 2,

        /// <summary>Provider is not yet selected.</summary>
        Unknown = 99,
    }
}
