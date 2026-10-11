// <copyright file="AdminProfileRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository
{
    using Vettly.Data.Context;
    using Vettly.Entities.Account;
    using Vettly.Interface.Repositories;
    using Vettly.Repository.Common;

    /// <summary>
    /// EF Core repository implementation for admin profile entities.
    /// </summary>
    internal class AdminProfileRepository(VettlyContext context) : RepositoryBase<AdminProfileEntity>(context), IAdminProfileRepository
    {
    }
}
