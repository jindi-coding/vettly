// <copyright file="EmailLogRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository
{
    using Microsoft.EntityFrameworkCore;
    using Vettly.Data.Context;
    using Vettly.Entities;
    using Vettly.Interface.Repositories;
    using Vettly.Repository.Common;

    /// <summary>
    /// EF Core repository implementation for transactional email send log entries.
    /// </summary>
    internal class EmailLogRepository(VettlyContext context) : RepositoryBase<EmailLogEntity>(context), IEmailLogRepository
    {
        /// <inheritdoc/>
        public async Task<List<EmailLogEntity>> GetRecentAsync(int take, CancellationToken cancellationToken = default)
        {
            return await this.TableSet
                .OrderByDescending(x => x.CreatedDate)
                .Take(take)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }
    }
}
