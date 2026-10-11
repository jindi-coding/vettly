// <copyright file="ICreditCheckProvider.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services.Verification
{
    /// <summary>
    /// Retrieves a credit and financial risk report for a worker from a credit bureau.
    /// </summary>
    public interface ICreditCheckProvider : IVerificationProvider
    {
        /// <summary>
        /// Runs a credit check and returns a pass/fail summary based on configurable risk thresholds.
        /// </summary>
        /// <param name="request">Worker identity details and a consent reference that must exist before this call.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>A standardised result; raw credit scores are never stored on the result record.</returns>
        Task<VerificationCheckResult> RunCreditCheckAsync(VerificationCheckRequest request, CancellationToken cancellationToken = default);
    }
}
