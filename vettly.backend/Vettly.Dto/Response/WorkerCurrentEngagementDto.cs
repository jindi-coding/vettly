// <copyright file="WorkerCurrentEngagementDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Brief summary of a worker's current active engagement, embedded in profile preview responses.
    /// </summary>
    public class WorkerCurrentEngagementDto
    {
        public string Role { get; set; } = string.Empty;

        public decimal? BudgetRate { get; set; }

        public string? BudgetTypeName { get; set; }

        public DateTime? EndDate { get; set; }
    }
}
