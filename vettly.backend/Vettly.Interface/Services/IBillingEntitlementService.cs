// <copyright file="IBillingEntitlementService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services;

using Vettly.Dto;
using Vettly.Dto.Response.Billing;

/// <summary>
/// Manages billing entitlements including activation, deactivation, and entitlement checks.
/// </summary>
public interface IBillingEntitlementService
{
    /// <summary>
    /// Returns whether the specified user holds an active entitlement of the given type.
    /// </summary>
    /// <param name="userId">The application user ID to check.</param>
    /// <param name="entitlementType">The entitlement type string to check for.</param>
    /// <param name="cancellationToken">Token to observe for cancellation.</param>
    /// <returns>True if an active entitlement exists; otherwise false.</returns>
    Task<ResponseDto<bool>> HasEntitlementAsync(string userId, string entitlementType, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the details of a specific entitlement for the given user and type.
    /// </summary>
    /// <param name="userId">The application user ID to query.</param>
    /// <param name="entitlementType">The entitlement type string to retrieve.</param>
    /// <param name="cancellationToken">Token to observe for cancellation.</param>
    /// <returns>The entitlement details, or a not-found error if no entitlement exists.</returns>
    Task<ResponseDto<EntitlementResponseDto>> GetEntitlementAsync(string userId, string entitlementType, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns all entitlements held by the specified user.
    /// </summary>
    /// <param name="userId">The application user ID to query.</param>
    /// <param name="cancellationToken">Token to observe for cancellation.</param>
    /// <returns>A list of all entitlement records for the user.</returns>
    Task<ResponseDto<List<EntitlementResponseDto>>> GetUserEntitlementsAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Activates an entitlement for the user associated with the specified payment.
    /// </summary>
    /// <param name="paymentId">The identifier of the completed payment that grants the entitlement.</param>
    /// <param name="entitlementType">The entitlement type string to activate.</param>
    /// <param name="expiresAt">Optional expiry date for the entitlement; null for non-expiring entitlements.</param>
    /// <param name="cancellationToken">Token to observe for cancellation.</param>
    Task<VoidResponse> ActivateEntitlementAsync(int paymentId, string entitlementType, DateTime? expiresAt = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deactivates the specified entitlement for the given user.
    /// </summary>
    /// <param name="userId">The application user ID whose entitlement to deactivate.</param>
    /// <param name="entitlementType">The entitlement type string to deactivate.</param>
    /// <param name="cancellationToken">Token to observe for cancellation.</param>
    Task<VoidResponse> DeactivateEntitlementAsync(string userId, string entitlementType, CancellationToken cancellationToken = default);
}
