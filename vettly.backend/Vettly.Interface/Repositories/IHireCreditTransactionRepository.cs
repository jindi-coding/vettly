// <copyright file="IHireCreditTransactionRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories;

using Vettly.Entities;
using Vettly.Interface.Common;

public interface IHireCreditTransactionRepository : IRepositoryBase<HireCreditTransactionEntity>
{
    Task<List<HireCreditTransactionEntity>> GetByEmployerIdAsync(int employerProfileId, CancellationToken cancellationToken = default);
}
