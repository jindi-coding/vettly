// <copyright file="ReputationProfileRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository
{
    using Vettly.Data.Context;
    using Vettly.Entities;
    using Vettly.Interface.Repositories;
    using Vettly.Repository.Common;

    /// <summary>
    /// EF Core repository implementation for worker reputation profile records.
    /// </summary>
    internal class ReputationProfileRepository(VettlyContext context) : RepositoryBase<ReputationProfileEntity>(context), IReputationProfileRepository
    {
    }
}
