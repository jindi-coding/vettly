// <copyright file="BillingEntitlementService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service;

using Microsoft.Extensions.Logging;
using Vettly.Dto;
using Vettly.Dto.Response.Billing;
using Vettly.Entities;
using Vettly.Enums;
using Vettly.Interface.Common;
using Vettly.Interface.Repositories;
using Vettly.Interface.Services;
using Vettly.Utilities;

/// <summary>
/// Manages billing entitlements — activating, deactivating, and querying feature access flags tied to user payments.
/// </summary>
internal class BillingEntitlementService(
    ILogger<BillingEntitlementService> logger,
    IUnitOfWork unitOfWork,
    IBillingEntitlementRepository billingEntitlementRepository) : IBillingEntitlementService
{
    /// <summary>
    /// Returns whether the user currently holds an active, non-expired entitlement of the given type.
    /// </summary>
    /// <param name="userId">The application user ID.</param>
    /// <param name="entitlementType">The string key identifying the entitlement type.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns><c>true</c> if an active entitlement exists; otherwise <c>false</c>.</returns>
    public async Task<ResponseDto<bool>> HasEntitlementAsync(
        string userId,
        string entitlementType,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var entitlement = await billingEntitlementRepository.GetByUserIdAndTypeAsync(userId, entitlementType, cancellationToken);
            var hasActive = entitlement != null &&
                           entitlement.Status == EntitlementStatus.Active &&
                           (entitlement.ExpiresAt == null || entitlement.ExpiresAt > DateTime.UtcNow);

            return new ResponseDto<bool>
            {
                Data = hasActive,
                Validation = CustomValidation.Successful,
            };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while checking entitlement {EntitlementType} for user {UserId}.", entitlementType, userId);
            return new ResponseDto<bool> { Validation = CustomValidation.InternalServerError };
        }
    }

    /// <summary>
    /// Retrieves the entitlement record for the given user and type.
    /// </summary>
    /// <param name="userId">The application user ID.</param>
    /// <param name="entitlementType">The string key identifying the entitlement type.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The entitlement details, or not-found if no matching record exists.</returns>
    public async Task<ResponseDto<EntitlementResponseDto>> GetEntitlementAsync(
        string userId,
        string entitlementType,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var entitlement = await billingEntitlementRepository.GetByUserIdAndTypeAsync(userId, entitlementType, cancellationToken);
            if (entitlement == null)
            {
                return new ResponseDto<EntitlementResponseDto> { Validation = CustomValidation.NotFound };
            }

            return new ResponseDto<EntitlementResponseDto>
            {
                Data = MapEntitlement(entitlement),
                Validation = CustomValidation.Successful,
            };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while retrieving entitlement {EntitlementType} for user {UserId}.", entitlementType, userId);
            return new ResponseDto<EntitlementResponseDto> { Validation = CustomValidation.InternalServerError };
        }
    }

    /// <summary>
    /// Returns all entitlement records associated with the given user.
    /// </summary>
    /// <param name="userId">The application user ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The list of entitlement DTOs for the user.</returns>
    public async Task<ResponseDto<List<EntitlementResponseDto>>> GetUserEntitlementsAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var entitlements = await billingEntitlementRepository.GetByUserIdAsync(userId, cancellationToken);
            return new ResponseDto<List<EntitlementResponseDto>>
            {
                Data = entitlements.Select(MapEntitlement).ToList(),
                Validation = CustomValidation.Successful,
            };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while retrieving entitlements for user {UserId}.", userId);
            return new ResponseDto<List<EntitlementResponseDto>> { Validation = CustomValidation.InternalServerError };
        }
    }

    /// <summary>
    /// Activates (or re-activates) an entitlement for the user who owns the specified payment.
    /// </summary>
    /// <param name="paymentId">The ID of the completed payment that grants the entitlement.</param>
    /// <param name="entitlementType">The string key identifying the entitlement type.</param>
    /// <param name="expiresAt">Optional expiry date for the entitlement.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A void success response, or not-found if the payment does not exist.</returns>
    public async Task<VoidResponse> ActivateEntitlementAsync(
        int paymentId,
        string entitlementType,
        DateTime? expiresAt = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var payment = await unitOfWork.PaymentRepository.GetAsync(x => x.Id == paymentId);
            if (payment == null)
            {
                return new VoidResponse { Validation = CustomValidation.NotFound };
            }

            var userId = payment.CreatedUser;
            var existing = await billingEntitlementRepository.GetByUserIdAndTypeAsync(userId, entitlementType, cancellationToken);

            await unitOfWork.ExecuteInTransactionAsync(
                async () =>
            {
                if (existing != null)
                {
                    existing.Status = EntitlementStatus.Active;
                    existing.ActivatedAt = DateTime.UtcNow;
                    existing.ExpiresAt = expiresAt;
                    existing.UpdatedDate = DateTime.UtcNow;
                    existing.UpdatedUser = userId;
                }
                else
                {
                    var entitlement = new BillingEntitlementEntity
                    {
                        UserId = userId,
                        EntitlementType = entitlementType,
                        Status = EntitlementStatus.Active,
                        ActivatedAt = DateTime.UtcNow,
                        ExpiresAt = expiresAt,
                        IsActive = true,
                        CreatedUser = userId,
                        CreatedDate = DateTime.UtcNow,
                    };

                    await billingEntitlementRepository.CreateAsync(entitlement, 0, cancellationToken);
                }
            },
                cancellationToken);

            return new VoidResponse { Validation = CustomValidation.Successful };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while activating entitlement for payment {PaymentId}.", paymentId);
            return new VoidResponse { Validation = CustomValidation.InternalServerError };
        }
    }

    /// <summary>
    /// Revokes an active entitlement, preventing further feature access for the given user and type.
    /// </summary>
    /// <param name="userId">The application user ID.</param>
    /// <param name="entitlementType">The string key identifying the entitlement type.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A void success response, or not-found if the entitlement does not exist.</returns>
    public async Task<VoidResponse> DeactivateEntitlementAsync(
        string userId,
        string entitlementType,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var entitlement = await billingEntitlementRepository.GetByUserIdAndTypeAsync(userId, entitlementType, cancellationToken);
            if (entitlement == null)
            {
                return new VoidResponse { Validation = CustomValidation.NotFound };
            }

            await unitOfWork.ExecuteInTransactionAsync(
                async () =>
            {
                entitlement.Status = EntitlementStatus.Revoked;
                entitlement.UpdatedDate = DateTime.UtcNow;
                entitlement.UpdatedUser = userId;
            },
                cancellationToken);

            return new VoidResponse { Validation = CustomValidation.Successful };
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while deactivating entitlement {EntitlementType} for user {UserId}.", entitlementType, userId);
            return new VoidResponse { Validation = CustomValidation.InternalServerError };
        }
    }

    private static EntitlementResponseDto MapEntitlement(BillingEntitlementEntity entity) => new()
    {
        Id = entity.Id,
        UserId = entity.UserId,
        EntitlementType = entity.EntitlementType,
        Status = entity.Status,
        ActivatedAt = entity.ActivatedAt,
        ExpiresAt = entity.ExpiresAt,
    };
}
