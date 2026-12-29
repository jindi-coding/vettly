// <copyright file="VehicleResponseDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Response
{
    /// <summary>
    /// Full vehicle record returned to the employer after creation or retrieval.
    /// </summary>
    public class VehicleResponseDto
    {
        public required int Id { get; set; }

        public required int ManufacturerId { get; set; }

        public string ManufacturerName { get; set; } = string.Empty;

        public required int ModelId { get; set; }

        public string ModelName { get; set; } = string.Empty;

        public required int Year { get; set; }

        public string LicensePlate { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public string? UsageType { get; set; }

        // E-Hailing
        public string? EHailingPlatform { get; set; }

        public decimal? RentalAmount { get; set; }

        public bool DepositRequired { get; set; }

        // Trucking
        public string? TruckType { get; set; }

        public string? LoadCapacity { get; set; }

        public string? RequiredLicenseCode { get; set; }

        public bool PdpRequired { get; set; }

        public bool LongDistance { get; set; }

        // Document readiness
        public bool HasInsuranceDoc { get; set; }

        public bool HasLicenseDisk { get; set; }

        public bool HasRoadworthyCert { get; set; }

        public bool HasVehiclePhotos { get; set; }

        public DateTime CreatedAt { get; set; }

        // Document readiness score
        public int ReadinessScore { get; set; }

        public string ReadinessBadge { get; set; } = string.Empty;
    }
}
