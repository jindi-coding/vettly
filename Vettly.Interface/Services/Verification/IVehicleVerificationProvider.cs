// <copyright file="IVehicleVerificationProvider.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services.Verification
{
    /// <summary>
    /// Verifies that a vehicle's registration and roadworthiness status are valid.
    /// Used for employer-owned vehicles only — drivers do not supply their own vehicles.
    /// </summary>
    public interface IVehicleVerificationProvider : IVerificationProvider
    {
        /// <summary>
        /// Looks up a vehicle by license plate and returns roadworthiness and registration status.
        /// </summary>
        /// <param name="licensePlate">The vehicle license plate to verify.</param>
        /// <param name="consentReference">Consent record that must exist before any bureau lookup.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>A standardised result; a pass means the vehicle is validly registered and roadworthy.</returns>
        Task<VerificationCheckResult> VerifyVehicleAsync(string licensePlate, string consentReference, CancellationToken cancellationToken = default);
    }
}
