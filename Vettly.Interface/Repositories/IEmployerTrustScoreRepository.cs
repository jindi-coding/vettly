// <copyright file="IEmployerTrustScoreRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories
{
    using Vettly.Entities;
    using Vettly.Interface.Common;

    /// <summary>
    /// Provides data access operations for employer trust score records.
    /// </summary>
    public interface IEmployerTrustScoreRepository : IRepositoryBase<EmployerTrustScoreEntity>
    {
    }
}
