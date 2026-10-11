// <copyright file="VehicleReadinessResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Vehicle document readiness summary, including score, badge, and individual document states.
    /// </summary>
    public class VehicleReadinessResponseDto
    {
        public required int VehicleId { get; set; }

        public required int ReadinessScore { get; set; }

        public required string ReadinessBadge { get; set; }

        public required List<VehicleDocumentResponseDto> Documents { get; set; }

        public required List<string> MissingRecommendedTypes { get; set; }
    }
}
