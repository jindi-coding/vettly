// <copyright file="ReviewCycleResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Monthly review cycle details for a long-running hire engagement.
    /// </summary>
    public class ReviewCycleResponseDto
    {
        public int Id { get; set; }

        public int HireRequestId { get; set; }

        public int CycleNumber { get; set; }

        public DateTime CycleStartDate { get; set; }

        public DateTime CycleEndDate { get; set; }

        public DateTime DueDate { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}
