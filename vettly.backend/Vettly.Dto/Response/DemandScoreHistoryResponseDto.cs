// <copyright file="DemandScoreHistoryResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Historical snapshot of a demand score recalculation.
    /// </summary>
    public class DemandScoreHistoryResponseDto : DemandScoreResponseDto
    {
        public int HistoryId { get; set; }

        public DateTime CalculatedAt { get; set; }
    }
}
