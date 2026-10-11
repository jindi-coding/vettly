// <copyright file="AddVehicleRequestDto.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Requests
{
    /// <summary>
    /// Request payload for adding a new employer vehicle to the platform.
    /// </summary>
    public class AddVehicleRequestDto
    {
        public required int ManufacturerId { get; set; }

        public required int ModelId { get; set; }

        public required int Year { get; set; }

        public required string LicensePlate { get; set; }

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
    }
}
