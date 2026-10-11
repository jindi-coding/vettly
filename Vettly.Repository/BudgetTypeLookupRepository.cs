// <copyright file="BudgetTypeLookupRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository
{
    using Vettly.Data.Context;
    using Vettly.Entities;
    using Vettly.Interface.Repositories;
    using Vettly.Repository.Common;

    /// <summary>
    /// EF Core repository implementation for budget type lookup data.
    /// </summary>
    internal class BudgetTypeLookupRepository(VettlyContext context) : RepositoryBase<BudgetTypeLookupEntity>(context), IBudgetTypeLookupRepository
    {
    }
}
