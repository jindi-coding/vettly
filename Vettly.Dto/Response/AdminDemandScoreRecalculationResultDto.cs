// <copyright file="AdminDemandScoreRecalculationResultDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Result of a single demand score recalculation, including the change in score.
    /// </summary>
    public class AdminDemandScoreRecalculationResultDto
    {
        public int Id { get; set; }

        public int ProfileId { get; set; }

        public int? ProfileOccupationId { get; set; }

        public decimal Score { get; set; }

        public decimal PreviousScore { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime RecalculatedAt { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}
