// <copyright file="DemandScoreRecalculationRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    /// <summary>
    /// Request for batch demand score recalculation.
    /// </summary>
    public class DemandScoreRecalculationRequestDto
    {
        public int? ProfileId { get; set; }

        public int? ProfileOccupationId { get; set; }

        public bool RecalculateAllVisibleWorkers { get; set; }

        public int? MaxProfileOccupations { get; set; }
    }
}
