// <copyright file="WorkerSearchResultDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Paged worker marketplace search result.
    /// </summary>
    public class WorkerSearchResultDto
    {
        public IReadOnlyList<WorkerSummaryDto> Data { get; set; } = [];

        public IReadOnlyList<WorkerSummaryDto> Workers { get; set; } = [];

        public int Page { get; set; }

        public int PageNumber { get; set; }

        public int PageSize { get; set; }

        public int Total { get; set; }

        public int TotalCount { get; set; }

        public int TotalPages { get; set; }

        public bool HasNextPage { get; set; }

        public bool HasPreviousPage { get; set; }
    }
}
