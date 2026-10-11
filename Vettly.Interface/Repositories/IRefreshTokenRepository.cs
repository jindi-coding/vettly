// <copyright file="IRefreshTokenRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories
{
    using Vettly.Entities.Account;
    using Vettly.Interface.Common;

    /// <summary>
    /// Provides persistence operations for JWT refresh token records.
    /// </summary>
    public interface IRefreshTokenRepository : IRepositoryBase<RefreshTokenEntity>
    {
    }
}
