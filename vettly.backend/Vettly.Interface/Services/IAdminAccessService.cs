// <copyright file="IAdminAccessService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;
    using Vettly.Entities.Account;

    /// <summary>
    /// Manages admin user access, including creation, updates, and revocation.
    /// </summary>
    public interface IAdminAccessService
    {
        /// <summary>
        /// Resolves or provisions the application user for an admin Google login attempt.
        /// </summary>
        /// <param name="email">The email address from the Google token.</param>
        /// <param name="googleSubject">The Google subject (sub) claim.</param>
        /// <param name="emailVerified">Whether the email has been verified by Google.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The matched admin user entity, or null if no admin access record exists for the email.</returns>
        Task<ApplicationUserEntity?> ResolveAdminGoogleLogin(string email, string googleSubject, bool emailVerified, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns a list of all admin access records on the platform.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>A response containing all admin access records.</returns>
        Task<ResponseDto<AdminAccessListResponseDto>> GetAdmins(CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns a list of all platform user accounts for admin review.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>A response containing all application users.</returns>
        Task<ResponseDto<AdminPlatformUserListResponseDto>> GetPlatformUsers(CancellationToken cancellationToken = default);

        /// <summary>
        /// Creates a new admin access record and associated user account.
        /// </summary>
        /// <param name="request">Details of the admin to create including role and email.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The created admin access record, or an error on failure.</returns>
        Task<ResponseDto<AdminAccessDto>> CreateAdmin(CreateAdminAccessRequestDto request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates the role or status of an existing admin access record.
        /// </summary>
        /// <param name="adminAccessId">The identifier of the admin access record to update.</param>
        /// <param name="request">Updated fields for the admin access record.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated admin access record, or an error if not found.</returns>
        Task<ResponseDto<AdminAccessDto>> UpdateAdmin(int adminAccessId, UpdateAdminAccessRequestDto request, CancellationToken cancellationToken = default);

        /// <summary>
        /// Revokes admin access for the specified record, removing the user's elevated privileges.
        /// </summary>
        /// <param name="adminAccessId">The identifier of the admin access record to revoke.</param>
        /// <param name="request">Revocation details including reason.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated admin access record with revoked status, or an error if not found.</returns>
        Task<ResponseDto<AdminAccessDto>> RevokeAdmin(int adminAccessId, RevokeAdminAccessRequestDto request, CancellationToken cancellationToken = default);
    }
}
