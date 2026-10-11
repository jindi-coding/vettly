// <copyright file="LookupsController.cs" company="Vettly Powered by Jindi Holdings">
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
    /// Exposes read-only lookup endpoints for reference data used across the application.
    /// </summary>
    [ApiController]
    [Route(RouteConstants.LookupControllerBase)]
    public class LookupsController(ILookupService lookupService) : ControllerBase
    {
        /// <summary>
        /// Returns the list of countries.
        /// </summary>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The available countries.</returns>
        [HttpGet(RouteConstants.LookupCountries)]
        [Authorize]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<CountryLookupDto>>))]
        public async Task<IActionResult> GetCountries(CancellationToken cancellationToken)
        {
            var response = await lookupService.GetCountries(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns the list of occupations.
        /// </summary>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The available occupations.</returns>
        [HttpGet(RouteConstants.LookupOccupations)]
        [Authorize]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<OccupationLookupDto>>))]
        public async Task<IActionResult> GetOccupations(CancellationToken cancellationToken)
        {
            var response = await lookupService.GetOccupations(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns the list of provinces, optionally filtered by country.
        /// </summary>
        /// <param name="countryId">The country to filter provinces by, if any.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The matching provinces.</returns>
        [HttpGet(RouteConstants.LookupProvinces)]
        [Authorize]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<ProvinceLookupDto>>))]
        public async Task<IActionResult> GetProvinces([FromQuery] int? countryId, CancellationToken cancellationToken)
        {
            var response = await lookupService.GetProvinces(countryId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns the list of document requirements for workers.
        /// </summary>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The available document requirements.</returns>
        [HttpGet(RouteConstants.LookupDocumentRequirements)]
        [Authorize(Policy = AuthPolicyConstants.WorkerOnly)]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<DocumentRequirementLookupDto>>))]
        public async Task<IActionResult> GetDocumentRequirements(CancellationToken cancellationToken)
        {
            var response = await lookupService.GetDocumentRequirements(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns the list of vehicle manufacturers.
        /// </summary>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The available vehicle manufacturers.</returns>
        [HttpGet(RouteConstants.LookupVehicleManufacturers)]
        [Authorize]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<VehicleManufacturerLookupDto>>))]
        public async Task<IActionResult> GetVehicleManufacturers(CancellationToken cancellationToken)
        {
            var response = await lookupService.GetVehicleManufacturers(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns the list of vehicle models, optionally filtered by manufacturer.
        /// </summary>
        /// <param name="manufacturerId">The manufacturer to filter models by, if any.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The matching vehicle models.</returns>
        [HttpGet(RouteConstants.LookupVehicleModels)]
        [Authorize]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<VehicleModelLookupDto>>))]
        public async Task<IActionResult> GetVehicleModels([FromQuery] int? manufacturerId, CancellationToken cancellationToken)
        {
            var response = await lookupService.GetVehicleModels(manufacturerId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns the list of budget types.
        /// </summary>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The available budget types.</returns>
        [HttpGet(RouteConstants.LookupBudgetTypes)]
        [Authorize]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<BudgetTypeLookupDto>>))]
        public async Task<IActionResult> GetBudgetTypes(CancellationToken cancellationToken)
        {
            var response = await lookupService.GetBudgetTypes(cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }

        /// <summary>
        /// Returns the capability fields defined for an occupation.
        /// </summary>
        /// <param name="occupationId">The identifier of the occupation.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The occupation's capability fields.</returns>
        [HttpGet(RouteConstants.LookupCapabilityFields)]
        [Authorize]
        [ProducesResponseType(200, Type = typeof(ResponseDto<List<OccupationCapabilityFieldDto>>))]
        public async Task<IActionResult> GetCapabilityFields([FromRoute] int occupationId, CancellationToken cancellationToken)
        {
            var response = await lookupService.GetCapabilityFields(occupationId, cancellationToken);
            return this.StatusCode(response.Validation.Code, response);
        }
    }
}
