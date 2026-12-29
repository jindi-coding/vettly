// <copyright file="ICriminalCheckProvider.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services.Verification
{
    /// <summary>
    /// Runs a criminal record check against a registered bureau for the given worker.
    /// </summary>
    public interface ICriminalCheckProvider : IVerificationProvider
    {
        /// <summary>
        /// Submits a criminal background check and returns a pass/fail summary.
        /// </summary>
        /// <param name="request">Worker identity details and a consent reference that must exist before this call.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>A standardised result; a pass means no disqualifying record was found.</returns>
        Task<VerificationCheckResult> RunCriminalCheckAsync(VerificationCheckRequest request, CancellationToken cancellationToken = default);
    }
}
