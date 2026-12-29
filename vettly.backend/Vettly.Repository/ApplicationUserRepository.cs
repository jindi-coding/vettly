// <copyright file="ApplicationUserRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository
{
    using System.Security.Claims;
    using Microsoft.AspNetCore.Http;
    using Microsoft.EntityFrameworkCore;
    using Vettly.Data.Context;
    using Vettly.Entities.Account;
    using Vettly.Interface.Repositories;
    using Vettly.Repository.Common;

    /// <summary>
    /// EF Core repository implementation for application user accounts, providing
    /// helpers to resolve the currently authenticated user.
    /// </summary>
    internal class ApplicationUserRepository(VettlyContext context, IHttpContextAccessor httpContextAccessor) : RepositoryBase<ApplicationUserEntity>(context), IApplicationUserRepository
    {
        /// <summary>
        /// Returns the <see cref="ApplicationUserEntity"/> for the currently authenticated user,
        /// including their worker profile, admin profile, and employer profile, or <c>null</c>
        /// if no user is authenticated.
        /// </summary>
        /// <returns>The authenticated user entity with related profiles, or <c>null</c>.</returns>
        public async Task<ApplicationUserEntity?> GetLoggedInUser()
        {
            var userId = httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return null;
            }

            return await this.TableSet
                .Include(s => s.Profile)
                .Include(s => s.AdminProfile)
                .Include(s => s.EmployerProfile)
                .FirstOrDefaultAsync(s => s.Id == userId);
        }

        /// <summary>
        /// Returns the <see cref="ApplicationUserEntity"/> whose <c>GoogleId</c> matches
        /// <paramref name="googleId"/>, or <c>null</c> if no match is found or the value is blank.
        /// </summary>
        /// <param name="googleId">The Google OAuth subject identifier to look up.</param>
        /// <returns>The matching user entity, or <c>null</c>.</returns>
        public async Task<ApplicationUserEntity?> GetByGoogleId(string googleId)
        {
            if (string.IsNullOrWhiteSpace(googleId))
            {
                return null;
            }

            return await this.TableSet.FirstOrDefaultAsync(s => s.GoogleId == googleId);
        }
    }
}
