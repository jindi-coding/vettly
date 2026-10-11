// <copyright file="EmployerProfileRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository
{
    using Vettly.Data.Context;
    using Vettly.Entities.Account;
    using Vettly.Interface.Repositories;
    using Vettly.Repository.Common;

    /// <summary>
    /// EF Core repository implementation for employer profile entities.
    /// </summary>
    internal class EmployerProfileRepository(VettlyContext context) : RepositoryBase<EmployerProfileEntity>(context), IEmployerProfileRepository
    {
    }
}
