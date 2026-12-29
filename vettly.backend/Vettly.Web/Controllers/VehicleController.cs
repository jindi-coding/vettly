// <copyright file="VehicleController.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Web.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Swashbuckle.AspNetCore.Annotations;
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Exposes employer vehicle management endpoints.
    /// </summary>
    [ApiController]
    [Authorize(Policy = AuthPolicyConstants.EmployerOnly)]
    [Route(RouteConstants.VehicleControlerBase)]
    public class VehicleController(IVehicleService vehicleService) : ControllerBase
    {
        /// <summary>
        /// Adds a new vehicle to the authenticated employer's fleet.
        /// </summary>
        /// <param name="model">Vehicle details including manufacturer, model, year, and usage configuration.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The created vehicle record.</returns>
        /// <response code="201">Vehicle created successfully.</response>
        /// <response code="400">Validation failed or license plate already registered.</response>
        [HttpPost(RouteConstants.AddVehicle)]
        [ProducesResponseType(201, Type = typeof(ResponseDto<VehicleResponseDto>))]
        [ProducesResponseType(400, Type = typeof(ResponseDto<VehicleResponseDto>))]
        [SwaggerOperation(SwaggerOperationConstants.ADDVEHICLEOPERATION, OperationId = nameof(CreateVehicle))]
        public async Task<IActionResult> CreateVehicle(AddVehicleRequestDto model, CancellationToken cancellationToken)
        {
            var response = await vehicleService.AddVehicle(model, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns all active vehicles owned by the authenticated employer.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>List of vehicle records with document readiness scores.</returns>
        /// <response code="200">Vehicles returned successfully.</response>
        [HttpGet(RouteConstants.EmployerVehicles)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<VehicleResponseDto>>))]
        public async Task<IActionResult> GetEmployerVehicles(CancellationToken cancellationToken)
        {
            var response = await vehicleService.GetEmployerVehicles(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns a single vehicle by ID, scoped to the authenticated employer.
        /// </summary>
        /// <param name="vehicleId">The unique identifier of the vehicle to retrieve.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The vehicle record, or not-found if it does not exist or is not owned by the caller.</returns>
        /// <response code="200">Vehicle returned successfully.</response>
        /// <response code="404">Vehicle not found or not owned by this employer.</response>
        [HttpGet(RouteConstants.VehicleById)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<VehicleResponseDto>))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetVehicle(int vehicleId, CancellationToken cancellationToken)
        {
            var response = await vehicleService.GetVehicle(vehicleId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Updates an existing vehicle owned by the authenticated employer.
        /// </summary>
        /// <param name="vehicleId">The unique identifier of the vehicle to update; must match the ID in the request body.</param>
        /// <param name="model">Updated vehicle details.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The updated vehicle record.</returns>
        /// <response code="200">Vehicle updated successfully.</response>
        /// <response code="400">Validation failed, ID mismatch, or license plate conflict.</response>
        [HttpPut(RouteConstants.VehicleById)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<VehicleResponseDto>))]
        [ProducesResponseType(400, Type = typeof(ResponseDto<VehicleResponseDto>))]
        public async Task<IActionResult> UpdateVehicle(int vehicleId, UpdateVehicleRequestDto model, CancellationToken cancellationToken)
        {
            if (vehicleId != model.Id)
            {
                return this.StatusCode(400, new ResponseDto<VehicleResponseDto> { Validation = CustomValidation.BadRequest });
            }

            var response = await vehicleService.UpdateVehicle(vehicleId, model, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Soft-deletes a vehicle owned by the authenticated employer.
        /// </summary>
        /// <param name="vehicleId">The unique identifier of the vehicle to delete.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The deactivated vehicle record.</returns>
        /// <response code="200">Vehicle deleted successfully.</response>
        /// <response code="404">Vehicle not found or not owned by this employer.</response>
        [HttpDelete(RouteConstants.VehicleById)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<VehicleResponseDto>))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteVehicle(int vehicleId, CancellationToken cancellationToken)
        {
            var response = await vehicleService.DeleteVehicle(vehicleId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }
    }
}
