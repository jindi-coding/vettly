// <copyright file="VehicleEntity.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Vettly.Entities.Account;
    using Vettly.Entities.Common;
    using Vettly.Enums;

    /// <summary>
    /// Represents a vehicle registered on the platform by a worker or employer,
    /// capturing make, model, year, transmission, and occupation-specific attributes
    /// such as e-hailing and trucking details.
    /// </summary>
    [Table("Vehicle")]
    public class VehicleEntity : BaseEntity
    {
        /// <summary>
        /// Vehicle registration / license plate number.
        /// </summary>
        public required string LicensePlate { get; set; }

        /// <summary>
        /// Transmission type of the vehicle (Manual or Automatic).
        /// </summary>
        public required TransmissionType Transmission { get; set; }

        /// <summary>
        /// Exterior colour of the vehicle.
        /// </summary>
        public required string Color { get; set; }

        /// <summary>
        /// Current odometer reading in kilometres.
        /// </summary>
        public required long Mileage { get; set; }

        /// <summary>
        /// Foreign key to the vehicle manufacturer.
        /// </summary>
        public required int VehicleManufacturerId { get; set; }

        /// <summary>
        /// Foreign key to the vehicle model.
        /// </summary>
        public required int VehicleModelId { get; set; }

        /// <summary>
        /// Model year of the vehicle.
        /// </summary>
        public required int Year { get; set; }

        /// <summary>
        /// Foreign key to the employer profile that owns this vehicle; null if worker-owned.
        /// </summary>
        public int? EmployerProfileId { get; set; }

        /// <summary>
        /// Occupation-specific usage type (e.g. "e-hailing", "trucking", "delivery").
        /// </summary>
        public string? UsageType { get; set; }

        // E-Hailing fields
        /// <summary>Name of the e-hailing platform the vehicle is registered on (e.g. "Uber", "Bolt").</summary>
        public string? EHailingPlatform { get; set; }

        /// <summary>Monthly rental amount charged to the driver for use of this vehicle.</summary>
        public decimal? RentalAmount { get; set; }

        /// <summary>Whether a security deposit is required from the driver.</summary>
        public bool DepositRequired { get; set; }

        // Trucking fields
        /// <summary>Type of truck (e.g. "Rigid", "Articulated", "Flatbed").</summary>
        public string? TruckType { get; set; }

        /// <summary>Cargo load capacity description (e.g. "1 Ton", "10 Ton").</summary>
        public string? LoadCapacity { get; set; }

        /// <summary>License code required to operate this vehicle (e.g. "C", "EC").</summary>
        public string? RequiredLicenseCode { get; set; }

        /// <summary>Whether a Professional Driving Permit (PDP) is required for this vehicle.</summary>
        public bool PdpRequired { get; set; }

        /// <summary>Whether this vehicle is used for long-distance hauls.</summary>
        public bool LongDistance { get; set; }

        // Document readiness flags
        /// <summary>Whether the vehicle has a valid insurance document on file.</summary>
        public bool HasInsuranceDoc { get; set; }

        /// <summary>Whether the vehicle has a valid licence disk on file.</summary>
        public bool HasLicenseDisk { get; set; }

        /// <summary>Whether the vehicle has a valid roadworthy certificate on file.</summary>
        public bool HasRoadworthyCert { get; set; }

        /// <summary>Whether vehicle photographs have been uploaded.</summary>
        public bool HasVehiclePhotos { get; set; }

        /// <summary>
        /// Navigation property to the vehicle manufacturer.
        /// </summary>
        [ForeignKey(nameof(VehicleManufacturerId))]
        public virtual required VehicleManufacturerEntity VehicleManufacturer { get; set; }

        /// <summary>
        /// Navigation property to the vehicle model.
        /// </summary>
        [ForeignKey(nameof(VehicleModelId))]
        public virtual required VehicleModelEntity VehicleModel { get; set; }

        /// <summary>
        /// Navigation property to the employer profile that owns this vehicle, if applicable.
        /// </summary>
        [ForeignKey(nameof(EmployerProfileId))]
        public virtual EmployerProfileEntity? EmployerProfile { get; set; }

        /// <summary>
        /// Worker profile-occupation records that reference this vehicle.
        /// </summary>
        public virtual ICollection<ProfileOccupationEntity> ProfileOccupations { get; set; } = [];

        /// <summary>
        /// Verification documents associated with this vehicle (e.g. insurance, roadworthy).
        /// </summary>
        public virtual ICollection<VehicleDocumentEntity> Documents { get; set; } = [];
    }
}
