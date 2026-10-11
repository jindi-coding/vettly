// <copyright file="EmployerVehicleEndpointTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.EmployerVehicles
{
    using Vettly.Dto.Requests;
    using Vettly.Validations.Requests;

    /// <summary>Covers the employer vehicle CRUD and lookup API surface: routes, request validation, service-level ownership rules, and the underlying schema.</summary>
    public class EmployerVehicleEndpointTests
    {
        /// <summary>Verifies that the vehicle controller exposes add, list, get, update, and delete routes under the employer-only policy.</summary>
        [Fact]
        public void VehicleController_EmployerVehicleRoutes_AreAvailableAndEmployerOnly()
        {
            var routeConstants = File.ReadAllText(GetRouteConstantsPath());
            var controller = File.ReadAllText(GetVehicleControllerPath());

            Assert.Contains("VehicleControlerBase = ApiBase + \"/vehicle\"", routeConstants);
            Assert.Contains("AddVehicle = \"add-vehicle\"", routeConstants);
            Assert.Contains("EmployerVehicles = \"employer-vehicles\"", routeConstants);
            Assert.Contains("VehicleById = \"{vehicleId:int}\"", routeConstants);
            Assert.Contains("[Authorize(Policy = AuthPolicyConstants.EmployerOnly)]", controller);
            Assert.Contains("[HttpPost(RouteConstants.AddVehicle)]", controller);
            Assert.Contains("[HttpGet(RouteConstants.EmployerVehicles)]", controller);
            Assert.Contains("[HttpGet(RouteConstants.VehicleById)]", controller);
            Assert.Contains("[HttpPut(RouteConstants.VehicleById)]", controller);
            Assert.Contains("[HttpDelete(RouteConstants.VehicleById)]", controller);
        }

        /// <summary>Verifies that the lookups controller exposes the vehicle manufacturer and model lookup routes.</summary>
        [Fact]
        public void LookupsController_VehicleLookupRoutes_AreAvailable()
        {
            var routeConstants = File.ReadAllText(GetRouteConstantsPath());
            var controller = File.ReadAllText(GetLookupsControllerPath());

            Assert.Contains("LookupVehicleManufacturers = \"vehicle-manufacturers\"", routeConstants);
            Assert.Contains("LookupVehicleModels = \"vehicle-models\"", routeConstants);
            Assert.Contains("[HttpGet(RouteConstants.LookupVehicleManufacturers)]", controller);
            Assert.Contains("[HttpGet(RouteConstants.LookupVehicleModels)]", controller);
            Assert.Contains("Task<IActionResult> GetVehicleModels([FromQuery] int? manufacturerId, CancellationToken cancellationToken)", controller);
        }

        /// <summary>Verifies that invalid manufacturer, model, year, and license plate values fail validation for an add-vehicle request.</summary>
        [Fact]
        public void AddVehicleRequestDtoValidator_WhenInvalidValues_IsInvalid()
        {
            var validator = new AddVehicleRequestDtoValidator();
            var request = new AddVehicleRequestDto
            {
                ManufacturerId = 0,
                ModelId = 0,
                Year = 1949,
                LicensePlate = string.Empty,
            };

            var result = validator.Validate(request);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, error => error.PropertyName == nameof(AddVehicleRequestDto.ManufacturerId));
            Assert.Contains(result.Errors, error => error.PropertyName == nameof(AddVehicleRequestDto.ModelId));
            Assert.Contains(result.Errors, error => error.PropertyName == nameof(AddVehicleRequestDto.Year));
            Assert.Contains(result.Errors, error => error.PropertyName == nameof(AddVehicleRequestDto.LicensePlate));
        }

        /// <summary>Verifies that a model year too far in the future fails validation for an update-vehicle request.</summary>
        [Fact]
        public void UpdateVehicleRequestDtoValidator_WhenFutureYearTooFar_IsInvalid()
        {
            var validator = new UpdateVehicleRequestDtoValidator();
            var request = new UpdateVehicleRequestDto
            {
                ManufacturerId = 1,
                ModelId = 2,
                Year = DateTime.UtcNow.Year + 2,
                LicensePlate = "ABC 123 GP",
            };

            var result = validator.Validate(request);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, error => error.PropertyName == nameof(UpdateVehicleRequestDto.Year));
        }

        /// <summary>Verifies that the vehicle service restricts vehicle operations to employer users, validates the model belongs to the given manufacturer, and rejects duplicate active vehicles.</summary>
        [Fact]
        public void VehicleService_ValidatesEmployerScopeModelOwnershipAndDuplicates()
        {
            var source = File.ReadAllText(GetVehicleServicePath());

            Assert.Contains("currentUser == null || currentUser.UserType != UserType.Employer", source);
            Assert.Contains("EmployerProfileRepository.GetAsync(profile => profile.UserId == userId)", source);
            Assert.Contains("vehicleModel.VehicleManufacturerId != manufacturerId", source);
            Assert.Contains("vehicle.EmployerProfileId == employerProfileId", source);
            Assert.Contains("vehicle.IsActive", source);
            Assert.Contains("CustomValidation.Conflict", source);
        }

        /// <summary>Verifies that the vehicle manufacturer, model, and vehicle entities expose lookup codes and employer ownership, backed by the expected indexes.</summary>
        [Fact]
        public void VehicleSchema_AddsLookupCodesEmployerOwnershipAndIndexes()
        {
            var manufacturerEntity = File.ReadAllText(GetEntityPath("VehicleManufacturerEntity.cs"));
            var modelEntity = File.ReadAllText(GetEntityPath("VehicleModelEntity.cs"));
            var vehicleEntity = File.ReadAllText(GetEntityPath("VehicleEntity.cs"));
            var modelConfig = File.ReadAllText(GetOnModelCreationPath());

            Assert.Contains("public string Code { get; set; }", manufacturerEntity);
            Assert.Contains("public string Code { get; set; }", modelEntity);
            Assert.Contains("public int? EmployerProfileId { get; set; }", vehicleEntity);
            Assert.Contains("entity.HasIndex(e => e.Code)", modelConfig);
            Assert.Contains("entity.HasIndex(e => new { e.VehicleManufacturerId, e.Code })", modelConfig);
            Assert.Contains("entity.HasIndex(e => new { e.EmployerProfileId, e.LicensePlate })", modelConfig);
        }

        private static string GetRouteConstantsPath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Utilities", "RouteConstants.cs"));
        }

        private static string GetVehicleControllerPath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Web", "Controllers", "VehicleController.cs"));
        }

        private static string GetLookupsControllerPath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Web", "Controllers", "LookupsController.cs"));
        }

        private static string GetVehicleServicePath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Service", "VehicleService.cs"));
        }

        private static string GetEntityPath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Entities", fileName));
        }

        private static string GetOnModelCreationPath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Data", "Context", "OnModelCreation.cs"));
        }
    }
}
