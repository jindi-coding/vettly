// <copyright file="VehicleReadinessController.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Web.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Vettly.Dto;
    using Vettly.Dto.Response;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Exposes the vehicle document readiness score endpoint.
    /// </summary>
    [ApiController]
    [Authorize(Policy = AuthPolicyConstants.EmployerOnly)]
    [Route(RouteConstants.VehicleControlerBase)]
    public class VehicleReadinessController(IVehicleDocumentService vehicleDocumentService) : ControllerBase
    {
        /// <summary>
        /// Returns the document readiness score and badge for the specified vehicle.
        /// </summary>
        /// <param name="vehicleId">The identifier of the vehicle to assess.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The readiness score, badge, documents, and missing recommended types.</returns>
        /// <response code="200">Readiness data returned successfully.</response>
        [HttpGet(RouteConstants.VehicleReadiness)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<VehicleReadinessResponseDto>))]
        public async Task<ActionResult<ResponseDto<VehicleReadinessResponseDto>>> GetReadiness(int vehicleId, CancellationToken cancellationToken)
        {
            var response = await vehicleDocumentService.GetReadinessAsync(vehicleId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }
    }
}
