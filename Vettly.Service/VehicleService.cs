// <copyright file="VehicleService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Mapster;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;
    using Vettly.Entities;
    using Vettly.Entities.Account;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Manages employer vehicle creation, retrieval, update, and deletion.
    /// </summary>
    internal class VehicleService(IUnitOfWork unitOfWork, ILogger<VehicleService> logger) : IVehicleService
    {
        /// <summary>
        /// Adds a new vehicle to the authenticated employer's fleet, validating manufacturer, model, and license plate uniqueness.
        /// </summary>
        /// <param name="model">Vehicle details including manufacturer, model, year, and usage configuration.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The created vehicle record, or an error response on validation failure.</returns>
        public async Task<ResponseDto<VehicleResponseDto>> AddVehicle(AddVehicleRequestDto model, CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await this.GetCurrentEmployerUser();
                if (currentUser == null)
                {
                    return new ResponseDto<VehicleResponseDto> { Validation = CustomValidation.Unauthorized };
                }

                var employerProfile = await this.GetEmployerProfile(currentUser.Id);
                if (employerProfile == null)
                {
                    return new ResponseDto<VehicleResponseDto> { Validation = CustomValidation.NotFound };
                }

                var validation = await this.ValidateVehicleInput(model.ManufacturerId, model.ModelId, employerProfile.Id, model.LicensePlate);
                if (validation != null)
                {
                    return new ResponseDto<VehicleResponseDto> { Validation = validation };
                }

                var manufacturer = await unitOfWork.VehicleManufacturerRepository.GetAsync(manufacturer => manufacturer.Id == model.ManufacturerId && manufacturer.IsActive);
                var vehicleModel = await unitOfWork.VehicleModelRepository.GetAsync(vehicleModel => vehicleModel.Id == model.ModelId && vehicleModel.IsActive);
                var licensePlate = NormalizeLicensePlate(model.LicensePlate);

                var vehicle = new VehicleEntity
                {
                    EmployerProfileId = employerProfile.Id,
                    EmployerProfile = employerProfile,
                    VehicleManufacturerId = manufacturer!.Id,
                    VehicleManufacturer = manufacturer,
                    VehicleModelId = vehicleModel!.Id,
                    VehicleModel = vehicleModel,
                    Year = model.Year,
                    LicensePlate = licensePlate,
                    Transmission = TransmissionType.Automatic,
                    Color = string.Empty,
                    Mileage = 0,
                    UsageType = model.UsageType?.Trim(),
                    EHailingPlatform = model.EHailingPlatform?.Trim(),
                    RentalAmount = model.RentalAmount,
                    DepositRequired = model.DepositRequired,
                    TruckType = model.TruckType?.Trim(),
                    LoadCapacity = model.LoadCapacity?.Trim(),
                    RequiredLicenseCode = model.RequiredLicenseCode?.Trim(),
                    PdpRequired = model.PdpRequired,
                    LongDistance = model.LongDistance,
                    HasInsuranceDoc = model.HasInsuranceDoc,
                    HasLicenseDisk = model.HasLicenseDisk,
                    HasRoadworthyCert = model.HasRoadworthyCert,
                    HasVehiclePhotos = model.HasVehiclePhotos,
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow,
                    CreatedUser = employerProfile.UserId,
                };

                await unitOfWork.VehicleRepository.CreateAsync(vehicle, 0, cancellationToken);
                await unitOfWork.Commit(cancellationToken);

                return new ResponseDto<VehicleResponseDto>
                {
                    Data = vehicle.Adapt<VehicleResponseDto>(),
                    Validation = CustomValidation.Created,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while adding an employer vehicle.");
                return new ResponseDto<VehicleResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <summary>
        /// Returns all active vehicles owned by the authenticated employer, ordered by manufacturer, model, and license plate.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>List of vehicle records with document readiness scores.</returns>
        public async Task<ResponseDto<List<VehicleResponseDto>>> GetEmployerVehicles(CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await this.GetCurrentEmployerUser();
                if (currentUser == null)
                {
                    return new ResponseDto<List<VehicleResponseDto>> { Validation = CustomValidation.Unauthorized };
                }

                var employerProfile = await this.GetEmployerProfile(currentUser.Id);
                if (employerProfile == null)
                {
                    return new ResponseDto<List<VehicleResponseDto>> { Data = [], Validation = CustomValidation.Successful };
                }

                var vehicles = await unitOfWork.VehicleRepository.GetAllAsync(
                    vehicle => vehicle.EmployerProfileId == employerProfile.Id && vehicle.IsActive,
                    include: query => query
                        .Include(vehicle => vehicle.VehicleManufacturer)
                        .Include(vehicle => vehicle.VehicleModel)
                        .Include(vehicle => vehicle.Documents.Where(d => d.IsActive))
                            .ThenInclude(d => d.Attachment),
                    asNoTracking: true,
                    asSplitQuery: true);

                return new ResponseDto<List<VehicleResponseDto>>
                {
                    Data = vehicles
                        .OrderBy(vehicle => vehicle.VehicleManufacturer.Name)
                        .ThenBy(vehicle => vehicle.VehicleModel.Name)
                        .ThenBy(vehicle => vehicle.LicensePlate)
                        .Select(v => v.Adapt<VehicleResponseDto>())
                        .ToList(),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while loading employer vehicles.");
                return new ResponseDto<List<VehicleResponseDto>> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <summary>
        /// Returns a single vehicle by ID, enforcing ownership to the authenticated employer.
        /// </summary>
        /// <param name="vehicleId">The unique identifier of the vehicle to retrieve.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The vehicle record, or not-found if the vehicle does not exist or is not owned by the caller.</returns>
        public async Task<ResponseDto<VehicleResponseDto>> GetVehicle(int vehicleId, CancellationToken cancellationToken = default)
        {
            try
            {
                var vehicle = await this.GetScopedVehicle(vehicleId, asNoTracking: true);
                if (vehicle == null)
                {
                    return new ResponseDto<VehicleResponseDto> { Validation = CustomValidation.NotFound };
                }

                return new ResponseDto<VehicleResponseDto>
                {
                    Data = vehicle.Adapt<VehicleResponseDto>(),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (UnauthorizedAccessException)
            {
                return new ResponseDto<VehicleResponseDto> { Validation = CustomValidation.Unauthorized };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while loading employer vehicle {VehicleId}.", vehicleId);
                return new ResponseDto<VehicleResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <summary>
        /// Updates an existing vehicle's details, validating ownership and license plate uniqueness.
        /// </summary>
        /// <param name="vehicleId">The unique identifier of the vehicle to update.</param>
        /// <param name="model">Updated vehicle details.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated vehicle record, or an error response on validation failure.</returns>
        public async Task<ResponseDto<VehicleResponseDto>> UpdateVehicle(int vehicleId, UpdateVehicleRequestDto model, CancellationToken cancellationToken = default)
        {
            try
            {
                var vehicle = await this.GetScopedVehicle(vehicleId);
                if (vehicle == null)
                {
                    return new ResponseDto<VehicleResponseDto> { Validation = CustomValidation.NotFound };
                }

                var validation = await this.ValidateVehicleInput(model.ManufacturerId, model.ModelId, vehicle.EmployerProfileId!.Value, model.LicensePlate, vehicle.Id);
                if (validation != null)
                {
                    return new ResponseDto<VehicleResponseDto> { Validation = validation };
                }

                var manufacturer = await unitOfWork.VehicleManufacturerRepository.GetAsync(manufacturer => manufacturer.Id == model.ManufacturerId && manufacturer.IsActive);
                var vehicleModel = await unitOfWork.VehicleModelRepository.GetAsync(vehicleModel => vehicleModel.Id == model.ModelId && vehicleModel.IsActive);

                vehicle.VehicleManufacturerId = manufacturer!.Id;
                vehicle.VehicleManufacturer = manufacturer;
                vehicle.VehicleModelId = vehicleModel!.Id;
                vehicle.VehicleModel = vehicleModel;
                vehicle.Year = model.Year;
                vehicle.LicensePlate = NormalizeLicensePlate(model.LicensePlate);
                vehicle.UsageType = model.UsageType?.Trim();
                vehicle.EHailingPlatform = model.EHailingPlatform?.Trim();
                vehicle.RentalAmount = model.RentalAmount;
                vehicle.DepositRequired = model.DepositRequired;
                vehicle.TruckType = model.TruckType?.Trim();
                vehicle.LoadCapacity = model.LoadCapacity?.Trim();
                vehicle.RequiredLicenseCode = model.RequiredLicenseCode?.Trim();
                vehicle.PdpRequired = model.PdpRequired;
                vehicle.LongDistance = model.LongDistance;
                vehicle.HasInsuranceDoc = model.HasInsuranceDoc;
                vehicle.HasLicenseDisk = model.HasLicenseDisk;
                vehicle.HasRoadworthyCert = model.HasRoadworthyCert;
                vehicle.HasVehiclePhotos = model.HasVehiclePhotos;
                vehicle.UpdatedDate = DateTime.UtcNow;
                vehicle.UpdatedUser = vehicle.EmployerProfile?.UserId ?? string.Empty;

                await unitOfWork.VehicleRepository.CreateAsync(vehicle, vehicle.Id, cancellationToken);
                await unitOfWork.Commit(cancellationToken);

                return new ResponseDto<VehicleResponseDto>
                {
                    Data = vehicle.Adapt<VehicleResponseDto>(),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (UnauthorizedAccessException)
            {
                return new ResponseDto<VehicleResponseDto> { Validation = CustomValidation.Unauthorized };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while updating employer vehicle {VehicleId}.", vehicleId);
                return new ResponseDto<VehicleResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <summary>
        /// Soft-deletes a vehicle owned by the authenticated employer, enforcing ownership before marking it inactive.
        /// </summary>
        /// <param name="vehicleId">The unique identifier of the vehicle to delete.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The deactivated vehicle record, or not-found if the vehicle does not exist or is not owned by the caller.</returns>
        public async Task<ResponseDto<VehicleResponseDto>> DeleteVehicle(int vehicleId, CancellationToken cancellationToken = default)
        {
            try
            {
                var vehicle = await this.GetScopedVehicle(vehicleId);
                if (vehicle == null)
                {
                    return new ResponseDto<VehicleResponseDto> { Validation = CustomValidation.NotFound };
                }

                vehicle.IsActive = false;
                vehicle.UpdatedDate = DateTime.UtcNow;
                vehicle.UpdatedUser = vehicle.EmployerProfile?.UserId ?? string.Empty;

                await unitOfWork.VehicleRepository.CreateAsync(vehicle, vehicle.Id, cancellationToken);
                await unitOfWork.Commit(cancellationToken);

                return new ResponseDto<VehicleResponseDto>
                {
                    Data = vehicle.Adapt<VehicleResponseDto>(),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (UnauthorizedAccessException)
            {
                return new ResponseDto<VehicleResponseDto> { Validation = CustomValidation.Unauthorized };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while removing employer vehicle {VehicleId}.", vehicleId);
                return new ResponseDto<VehicleResponseDto> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <summary>
        /// Normalises a license plate string to uppercase with single spaces, for consistent storage and duplicate detection.
        /// </summary>
        /// <param name="licensePlate">The raw license plate string.</param>
        /// <returns>The normalised uppercase license plate.</returns>
        private static string NormalizeLicensePlate(string licensePlate)
        {
            return string.Join(' ', licensePlate.Trim().ToUpperInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries));
        }

        /// <summary>
        /// Retrieves the currently authenticated user, returning <c>null</c> if they are not an employer.
        /// </summary>
        /// <returns>The employer user entity, or <c>null</c>.</returns>
        private async Task<ApplicationUserEntity?> GetCurrentEmployerUser()
        {
            var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();

            if (currentUser == null || currentUser.UserType != UserType.Employer)
            {
                return null;
            }

            return currentUser;
        }

        /// <summary>
        /// Retrieves the employer profile for the given user ID.
        /// </summary>
        /// <param name="userId">The Identity user ID string.</param>
        /// <returns>The employer profile entity, or <c>null</c> if not found.</returns>
        private async Task<EmployerProfileEntity?> GetEmployerProfile(string userId)
        {
            return await unitOfWork.EmployerProfileRepository.GetAsync(profile => profile.UserId == userId);
        }

        /// <summary>
        /// Retrieves a vehicle by ID, scoped to the authenticated employer's fleet. Throws if the caller is not an employer.
        /// </summary>
        /// <param name="vehicleId">The vehicle ID to retrieve.</param>
        /// <param name="asNoTracking">Whether to load the entity without EF change tracking.</param>
        /// <returns>The vehicle entity, or <c>null</c> if not found or not owned by the caller.</returns>
        /// <exception cref="UnauthorizedAccessException">Thrown when the caller is not an employer.</exception>
        private async Task<VehicleEntity?> GetScopedVehicle(int vehicleId, bool asNoTracking = false)
        {
            var currentUser = await this.GetCurrentEmployerUser();
            if (currentUser == null)
            {
                throw new UnauthorizedAccessException();
            }

            var employerProfile = await this.GetEmployerProfile(currentUser.Id);
            if (employerProfile == null)
            {
                return null;
            }

            return await unitOfWork.VehicleRepository.GetAsync(
                vehicle => vehicle.Id == vehicleId && vehicle.EmployerProfileId == employerProfile.Id,
                include: query => query
                    .Include(vehicle => vehicle.VehicleManufacturer)
                    .Include(vehicle => vehicle.VehicleModel)
                    .Include(vehicle => vehicle.EmployerProfile)
                    .Include(vehicle => vehicle.Documents.Where(d => d.IsActive))
                        .ThenInclude(d => d.Attachment),
                asNoTracking: asNoTracking,
                asSplitQuery: true);
        }

        /// <summary>
        /// Validates manufacturer existence, model existence, model-manufacturer consistency, and license plate uniqueness for the employer fleet.
        /// </summary>
        /// <param name="manufacturerId">The vehicle manufacturer ID to validate.</param>
        /// <param name="modelId">The vehicle model ID to validate.</param>
        /// <param name="employerProfileId">The employer profile whose fleet is checked for duplicate plates.</param>
        /// <param name="licensePlate">The license plate to check for uniqueness.</param>
        /// <param name="existingVehicleId">When updating, the current vehicle ID is excluded from the duplicate check.</param>
        /// <returns>A validation message on failure, or <c>null</c> when all inputs are valid.</returns>
        private async Task<ValidationMessage?> ValidateVehicleInput(int manufacturerId, int modelId, int employerProfileId, string licensePlate, int? existingVehicleId = null)
        {
            var manufacturer = await unitOfWork.VehicleManufacturerRepository.GetAsync(vehicleManufacturer => vehicleManufacturer.Id == manufacturerId && vehicleManufacturer.IsActive, asNoTracking: true);
            if (manufacturer == null)
            {
                return CustomValidation.NotFound;
            }

            var vehicleModel = await unitOfWork.VehicleModelRepository.GetAsync(model => model.Id == modelId && model.IsActive, asNoTracking: true);
            if (vehicleModel == null)
            {
                return CustomValidation.NotFound;
            }

            if (vehicleModel.VehicleManufacturerId != manufacturerId)
            {
                return CustomValidation.BadRequest;
            }

            var normalizedPlate = NormalizeLicensePlate(licensePlate);
            var duplicate = await unitOfWork.VehicleRepository.GetAsync(
                vehicle => vehicle.EmployerProfileId == employerProfileId
                    && vehicle.IsActive
                    && vehicle.LicensePlate == normalizedPlate
                    && (!existingVehicleId.HasValue || vehicle.Id != existingVehicleId.Value),
                asNoTracking: true);

            return duplicate == null ? null : CustomValidation.Conflict;
        }
    }
}
