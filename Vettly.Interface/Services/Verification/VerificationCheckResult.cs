// <copyright file="VerificationCheckResult.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services.Verification
{
    /// <summary>
    /// Standardised result returned by all verification provider checks.
    /// Raw provider responses must never be stored on this record; use ProviderReference to look them up if needed.
    /// </summary>
    public record VerificationCheckResult(
        bool IsPass,
        string ProviderReference,
        string? FailureReason = null,
        string? Notes = null);
}
