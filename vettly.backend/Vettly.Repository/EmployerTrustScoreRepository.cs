// <copyright file="EmployerTrustScoreRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository
{
    using Vettly.Data.Context;
    using Vettly.Entities;
    using Vettly.Interface.Repositories;
    using Vettly.Repository.Common;

    /// <summary>
    /// EF Core repository implementation for employer trust score records.
    /// </summary>
    internal class EmployerTrustScoreRepository(VettlyContext context) : RepositoryBase<EmployerTrustScoreEntity>(context), IEmployerTrustScoreRepository
    {
    }
}
