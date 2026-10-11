// <copyright file="IAdminEmailLogService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Response;

    /// <summary>
    /// Provides admin-facing access to the transactional email send history.
    /// </summary>
    public interface IAdminEmailLogService
    {
        /// <summary>
        /// Returns the most recently sent transactional email log entries.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Up to 500 email log entries ordered by send time descending.</returns>
        Task<ResponseDto<List<EmailLogResponseDto>>> GetRecentAsync(CancellationToken cancellationToken = default);
    }
}
