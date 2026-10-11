// <copyright file="HireContractResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    using Vettly.Enums;

    /// <summary>
    /// Client-facing hiring contract summary.
    /// </summary>
    public class HireContractResponseDto
    {
        public int Id { get; set; }

        public int HireRequestId { get; set; }

        public int EmployerProfileId { get; set; }

        public int WorkerProfileId { get; set; }

        public HireContractStatus Status { get; set; }

        public DateTime StartedAt { get; set; }

        public DateTime? EndedAt { get; set; }

        public decimal? HourlyRate { get; set; }

        public string TermsSummary { get; set; } = string.Empty;
    }
}
