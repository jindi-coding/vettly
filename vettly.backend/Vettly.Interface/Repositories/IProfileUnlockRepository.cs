// <copyright file="IProfileUnlockRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories
{
    using Vettly.Entities;
    using Vettly.Interface.Common;

    /// <summary>
    /// Provides persistence operations for profile unlock event records.
    /// </summary>
    public interface IProfileUnlockRepository : IRepositoryBase<ProfileUnlockEntity>
    {
    }
}
