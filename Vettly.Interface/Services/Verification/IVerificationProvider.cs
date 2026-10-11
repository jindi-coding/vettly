// <copyright file="IVerificationProvider.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services.Verification
{
    using Vettly.Enums;

    /// <summary>
    /// Base contract for all external verification provider adapters.
    /// </summary>
    public interface IVerificationProvider
    {
        /// <summary>Stable identifier for this provider, e.g. "SmileId", "VerifyNow", "TransUnion".</summary>
        string ProviderName { get; }

        /// <summary>The set of check types this provider can execute.</summary>
        IReadOnlyCollection<VerificationCheckType> SupportedCheckTypes { get; }

        Task<VerificationProviderResult> VerifySaIdAsync(
            string idNumber,
            string idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException($"{this.ProviderName} does not support South African ID verification.");
        }

        Task<VerificationProviderResult> VerifyAliveDeathStatusAsync(
            string idNumber,
            string idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException($"{this.ProviderName} does not support alive/death status verification.");
        }

        Task<VerificationProviderResult> VerifyFaceMatchAsync(
            string idNumber,
            string selfieReference,
            string idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException($"{this.ProviderName} does not support face match verification.");
        }
    }
}
