// <copyright file="IApplicationUserRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories
{
    using Vettly.Entities.Account;
    using Vettly.Interface.Common;

    /// <summary>
    /// Provides persistence and identity query operations for application user accounts.
    /// </summary>
    public interface IApplicationUserRepository : IRepositoryBase<ApplicationUserEntity>
    {
        /// <summary>
        /// Returns the currently authenticated user based on the ambient HTTP context, or null if not authenticated.
        /// </summary>
        Task<ApplicationUserEntity?> GetLoggedInUser();

        /// <summary>
        /// Returns the user associated with the specified Google subject identifier, or null if not found.
        /// </summary>
        /// <param name="googleId">The Google subject (sub) claim value.</param>
        Task<ApplicationUserEntity?> GetByGoogleId(string googleId);
    }
}
