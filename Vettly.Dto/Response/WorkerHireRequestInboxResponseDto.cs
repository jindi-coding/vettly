// <copyright file="WorkerHireRequestInboxResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Paginated worker hire request inbox response.
    /// </summary>
    public class WorkerHireRequestInboxResponseDto
    {
        public IReadOnlyList<WorkerHireRequestInboxItemDto> Data { get; set; } = [];

        public int Page { get; set; }

        public int PageSize { get; set; }

        public int Total { get; set; }
    }
}
