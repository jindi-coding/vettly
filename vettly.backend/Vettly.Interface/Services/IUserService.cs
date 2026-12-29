// <copyright file="IUserService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Entities.Account;
    using Vettly.Enums;

    /// <summary>
    /// Provides user account query and lifecycle management operations.
    /// </summary>
    public interface IUserService
    {
        /// <summary>
        /// Returns the application user with the specified ID, or null if not found.
        /// </summary>
        /// <param name="userId">The application user ID to look up.</param>
        Task<ApplicationUserEntity?> GetById(string userId);

        /// <summary>
        /// Returns whether the specified user account is currently active and permitted to access the platform.
        /// </summary>
        /// <param name="user">The user entity to check.</param>
        Task<bool> IsActive(ApplicationUserEntity user);

        /// <summary>
        /// Ensures the user has the specified role assigned, adding it if missing.
        /// </summary>
        /// <param name="user">The user entity whose roles to update.</param>
        /// <param name="userType">The role type to ensure the user holds.</param>
        Task EnsureUserRole(ApplicationUserEntity user, UserType userType);

        /// <summary>
        /// Updates the lifecycle status of a user account, optionally recording a reason for the change.
        /// </summary>
        /// <param name="userId">The application user ID whose status to change.</param>
        /// <param name="status">The new lifecycle status to apply.</param>
        /// <param name="reason">An optional reason for the status change, recorded in the audit trail.</param>
        Task SetLifecycleStatus(string userId, AccountLifecycleStatus status, string reason = "");
    }
}
