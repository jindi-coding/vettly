// <copyright file="IDemandScoreHistoryRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories
{
    using Vettly.Entities;
    using Vettly.Interface.Common;

    /// <summary>
    /// Provides persistence operations for demand score history records.
    /// </summary>
    public interface IDemandScoreHistoryRepository : IRepositoryBase<DemandScoreHistoryEntity>
    {
    }
}
