// <copyright file="IEmailLogRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories
{
    using Vettly.Entities;
    using Vettly.Interface.Common;

    /// <summary>
    /// Provides persistence operations for transactional email send log entries.
    /// </summary>
    public interface IEmailLogRepository : IRepositoryBase<EmailLogEntity>
    {
        /// <summary>
        /// Returns the most recently sent email log entries, newest first.
        /// </summary>
        /// <param name="take">The maximum number of entries to return.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>Up to <paramref name="take"/> email log entries ordered by send time descending.</returns>
        Task<List<EmailLogEntity>> GetRecentAsync(int take, CancellationToken cancellationToken = default);
    }
}
