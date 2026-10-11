// <copyright file="ILookupService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Response;

    public interface ILookupService
    {
        Task<ResponseDto<List<CountryLookupDto>>> GetCountries(CancellationToken cancellationToken = default);

        Task<ResponseDto<List<OccupationLookupDto>>> GetOccupations(CancellationToken cancellationToken = default);

        Task<ResponseDto<List<ProvinceLookupDto>>> GetProvinces(int? countryId = null, CancellationToken cancellationToken = default);

        Task<ResponseDto<List<DocumentRequirementLookupDto>>> GetDocumentRequirements(CancellationToken cancellationToken = default);

        Task<ResponseDto<List<VehicleManufacturerLookupDto>>> GetVehicleManufacturers(CancellationToken cancellationToken = default);

        Task<ResponseDto<List<VehicleModelLookupDto>>> GetVehicleModels(int? manufacturerId = null, CancellationToken cancellationToken = default);

        Task<ResponseDto<List<BudgetTypeLookupDto>>> GetBudgetTypes(CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns the ordered capability field definitions for a specific occupation.
        /// Used by the frontend to dynamically render the worker capability form.
        /// </summary>
        Task<ResponseDto<List<OccupationCapabilityFieldDto>>> GetCapabilityFields(int occupationId, CancellationToken cancellationToken = default);
    }
}
