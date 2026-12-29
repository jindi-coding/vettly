// <copyright file="IHireCreditPoolRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories;

using Vettly.Entities;
using Vettly.Interface.Common;

public interface IHireCreditPoolRepository : IRepositoryBase<HireCreditPoolEntity>
{
    Task<HireCreditPoolEntity?> GetActiveByEmployerIdAsync(int employerProfileId, CancellationToken cancellationToken = default);

    Task<List<HireCreditPoolEntity>> GetByEmployerIdAsync(int employerProfileId, CancellationToken cancellationToken = default);
}
