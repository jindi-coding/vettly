// <copyright file="DemandScoreSearchRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    /// <summary>
    /// Query parameters for searching worker demand scores in the admin panel.
    /// </summary>
    public class DemandScoreSearchRequestDto
    {
        /// <summary>Gets or sets the free-text search term to filter workers by name or email.</summary>
        public string Search { get; set; } = string.Empty;

        /// <summary>Gets or sets the one-based page number to return.</summary>
        public int Page { get; set; } = 1;

        /// <summary>Gets or sets the number of results per page.</summary>
        public int PageSize { get; set; } = 10;
    }
}
