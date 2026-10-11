// <copyright file="EmployerHireRequestDashboardResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Paginated employer hire request dashboard response.
    /// </summary>
    public class EmployerHireRequestDashboardResponseDto
    {
        public IReadOnlyList<EmployerHireRequestDashboardItemDto> Data { get; set; } = [];

        public int Page { get; set; }

        public int PageSize { get; set; }

        public int Total { get; set; }
    }
}
