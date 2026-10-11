// <copyright file="HireRequestVehicleSummaryDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Minimal vehicle summary embedded in a hire request response so the worker can identify the assigned vehicle.
    /// </summary>
    public class HireRequestVehicleSummaryDto
    {
        public int Id { get; set; }

        public string ManufacturerName { get; set; } = string.Empty;

        public string ModelName { get; set; } = string.Empty;

        public int Year { get; set; }

        public string LicensePlate { get; set; } = string.Empty;

        public string? UsageType { get; set; }
    }
}
