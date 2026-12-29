// <copyright file="IIdentityVerificationProvider.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services.Verification
{
    /// <summary>
    /// Validates a worker's national identity document against a government or bureau registry.
    /// </summary>
    public interface IIdentityVerificationProvider : IVerificationProvider
    {
        /// <summary>
        /// Submits an identity verification request and returns a pass/fail summary.
        /// </summary>
        /// <param name="request">Worker identity details and a consent reference that must exist before this call.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>A standardised result containing the provider reference and outcome.</returns>
        Task<VerificationCheckResult> VerifyIdentityAsync(VerificationCheckRequest request, CancellationToken cancellationToken = default);
    }
}
