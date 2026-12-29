// <copyright file="UserService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Microsoft.AspNetCore.Identity;
    using Vettly.Entities.Account;
    using Vettly.Enums;
    using Vettly.Interface.Services;

    /// <summary>
    /// Provides user lifecycle management including role provisioning and account status transitions.
    /// </summary>
    internal class UserService(UserManager<ApplicationUserEntity> userManager, RoleManager<IdentityRole> roleManager) : IUserService
    {
        /// <summary>
        /// Retrieves a user by their Identity ID.
        /// </summary>
        /// <param name="userId">The Identity user ID string.</param>
        /// <returns>The user entity, or <c>null</c> if not found.</returns>
        public async Task<ApplicationUserEntity?> GetById(string userId)
        {
            return await userManager.FindByIdAsync(userId);
        }

        /// <summary>
        /// Returns whether the user's account status permits login and token issuance.
        /// </summary>
        /// <param name="user">The user to check.</param>
        /// <returns><c>true</c> if the account is active or pending; otherwise <c>false</c>.</returns>
        public Task<bool> IsActive(ApplicationUserEntity user)
        {
            return Task.FromResult(user.AccountStatus is AccountLifecycleStatus.Active or AccountLifecycleStatus.Pending);
        }

        /// <summary>
        /// Creates the role in Identity if it does not exist, then adds the user to that role if they are not already a member.
        /// </summary>
        /// <param name="user">The user to assign the role to.</param>
        /// <param name="userType">The user type whose string representation is used as the role name.</param>
        public async Task EnsureUserRole(ApplicationUserEntity user, UserType userType)
        {
            var role = userType.ToString();

            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole { Name = role });
            }

            if (!await userManager.IsInRoleAsync(user, role))
            {
                await userManager.AddToRoleAsync(user, role);
            }
        }

        /// <summary>
        /// Updates the account lifecycle status for a user, recording suspension or deletion timestamps as appropriate.
        /// </summary>
        /// <param name="userId">The Identity user ID string.</param>
        /// <param name="status">The new lifecycle status to apply.</param>
        /// <param name="reason">An optional reason string stored when the account is suspended.</param>
        public async Task SetLifecycleStatus(string userId, AccountLifecycleStatus status, string reason = "")
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return;
            }

            user.AccountStatus = status;

            if (status == AccountLifecycleStatus.Suspended)
            {
                user.SuspendedAt = DateTime.UtcNow;
                user.SuspendedReason = reason;
            }

            if (status == AccountLifecycleStatus.Deleted)
            {
                user.DeletedAt = DateTime.UtcNow;
            }

            await userManager.UpdateAsync(user);
        }
    }
}
