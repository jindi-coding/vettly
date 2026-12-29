// <copyright file="WorkerHireRequestQueryDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    /// <summary>
    /// Query parameters for the worker hire request inbox.
    /// </summary>
    public class WorkerHireRequestQueryDto
    {
        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        public string Status { get; set; } = string.Empty;
    }
}
