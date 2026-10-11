// <copyright file="DemandScoreSearchResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Paged response for admin demand score search results.
    /// </summary>
    public class DemandScoreSearchResponseDto
    {
        public IReadOnlyList<DemandScoreSearchItemDto> Data { get; set; } = [];

        public int Page { get; set; }

        public int PageSize { get; set; }

        public int Total { get; set; }
    }
}
