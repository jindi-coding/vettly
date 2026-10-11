// <copyright file="AdminDemandScoreHistoryDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Admin-facing historical demand score record for a worker occupation.
    /// </summary>
    public class AdminDemandScoreHistoryDto
    {
        public int Id { get; set; }

        public int ProfileOccupationId { get; set; }

        public decimal Score { get; set; }

        public decimal PreviousScore { get; set; }

        public string Reason { get; set; } = string.Empty;

        public DateTime CalculatedAt { get; set; }

        public string CalculatedBy { get; set; } = string.Empty;
    }
}
