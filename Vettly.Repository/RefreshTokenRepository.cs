// <copyright file="RefreshTokenRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository
{
    using Vettly.Data.Context;
    using Vettly.Entities.Account;
    using Vettly.Interface.Repositories;
    using Vettly.Repository.Common;

    /// <summary>
    /// EF Core repository implementation for authentication refresh token entities.
    /// </summary>
    internal class RefreshTokenRepository(VettlyContext context) : RepositoryBase<RefreshTokenEntity>(context), IRefreshTokenRepository
    {
    }
}
