// <copyright file="IReviewRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories
{
    using Vettly.Entities;
    using Vettly.Interface.Common;

    /// <summary>
    /// Provides data access operations for written review records.
    /// </summary>
    public interface IReviewRepository : IRepositoryBase<ReviewEntity>
    {
    }
}
