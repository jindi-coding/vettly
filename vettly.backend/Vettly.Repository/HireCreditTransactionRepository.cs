// <copyright file="HireCreditTransactionRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository;

using Vettly.Data.Context;
using Vettly.Entities;
using Vettly.Interface.Repositories;
using Vettly.Repository.Common;

/// <summary>
/// EF Core repository implementation for hire credit transaction records.
/// </summary>
internal class HireCreditTransactionRepository(VettlyContext context)
    : RepositoryBase<HireCreditTransactionEntity>(context), IHireCreditTransactionRepository
{
    /// <summary>
    /// Returns all hire credit transactions belonging to the specified employer.
    /// </summary>
    /// <param name="employerProfileId">The employer profile identifier.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A list of all hire credit transactions for the employer.</returns>
    public async Task<List<HireCreditTransactionEntity>> GetByEmployerIdAsync(int employerProfileId, CancellationToken cancellationToken = default)
    {
        return await this.GetAllAsync(x => x.EmployerProfileId == employerProfileId, asNoTracking: true);
    }
}
