// <copyright file="LookupService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;
    using Vettly.Dto;
    using Vettly.Dto.Response;
    using Vettly.Enums;
    using Vettly.Interface.Common;
    using Vettly.Interface.Services;
    using Vettly.Utilities;

    /// <summary>
    /// Returns reference data lookups used to populate client-side drop-downs and form controls.
    /// </summary>
    internal class LookupService(
        ILogger<LookupService> logger,
        IUnitOfWork unitOfWork) : ILookupService
    {
        /// <summary>Returns all active countries, ordered by name.</summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The list of country lookup DTOs.</returns>
        public async Task<ResponseDto<List<CountryLookupDto>>> GetCountries(CancellationToken cancellationToken = default)
        {
            try
            {
                var countries = await unitOfWork.CountryRepository.GetAllAsync(
                    country => country.IsActive,
                    asNoTracking: true);

                return new ResponseDto<List<CountryLookupDto>>
                {
                    Data = CountryLookupMapper.CreateCountryLookups(countries),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while loading country lookups.");
                return new ResponseDto<List<CountryLookupDto>> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <summary>Returns all active occupations with their category details, ordered by category then name.</summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The list of occupation lookup DTOs.</returns>
        public async Task<ResponseDto<List<OccupationLookupDto>>> GetOccupations(CancellationToken cancellationToken = default)
        {
            try
            {
                var occupations = await unitOfWork.OccupationRepository.GetAllAsync(
                    occupation => occupation.IsActive,
                    include: query => query.Include(occupation => occupation.OccupationCategory),
                    asNoTracking: true);

                return new ResponseDto<List<OccupationLookupDto>>
                {
                    Data = OccupationLookupMapper.CreateOccupationLookups(occupations),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while loading occupation lookups.");
                return new ResponseDto<List<OccupationLookupDto>> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <summary>Returns active provinces, optionally filtered to a specific country.</summary>
        /// <param name="countryId">Optional country ID to filter provinces by country.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The list of province lookup DTOs ordered by name.</returns>
        public async Task<ResponseDto<List<ProvinceLookupDto>>> GetProvinces(int? countryId = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var provinces = await unitOfWork.ProvinceRepository.GetAllAsync(
                    province => province.IsActive && (!countryId.HasValue || province.CountryId == countryId.Value),
                    asNoTracking: true);

                return new ResponseDto<List<ProvinceLookupDto>>
                {
                    Data = provinces
                        .OrderBy(province => province.Name)
                        .Select(province => new ProvinceLookupDto
                        {
                            Id = province.Id,
                            Code = province.Code,
                            Name = province.Name,
                        })
                        .ToList(),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while loading province lookups.");
                return new ResponseDto<List<ProvinceLookupDto>> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <summary>
        /// Returns document requirements for the authenticated worker based on their selected occupations.
        /// Returns base requirements when no occupations are selected.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The list of document requirement DTOs sorted by required status then name.</returns>
        public async Task<ResponseDto<List<DocumentRequirementLookupDto>>> GetDocumentRequirements(CancellationToken cancellationToken = default)
        {
            try
            {
                var currentUser = await unitOfWork.ApplicationUserRepository.GetLoggedInUser();

                if (currentUser == null || currentUser.UserType != UserType.Worker)
                {
                    return new ResponseDto<List<DocumentRequirementLookupDto>> { Validation = CustomValidation.Unauthorized };
                }

                var profile = await unitOfWork.ProfileRepository.GetAsync(
                    profile => profile.UserId == currentUser.Id,
                    include: query => query
                        .Include(profile => profile.Occupations)
                        .ThenInclude(profileOccupation => profileOccupation.Occupation)
                        .ThenInclude(occupation => occupation.OccupationCategory)
                        .Include(profile => profile.Occupations)
                        .ThenInclude(profileOccupation => profileOccupation.Occupation)
                        .ThenInclude(occupation => occupation.OccupationDocumentRequirements),
                    asNoTracking: true,
                    asSplitQuery: true);

                if (profile == null)
                {
                    return new ResponseDto<List<DocumentRequirementLookupDto>> { Validation = CustomValidation.NotFound };
                }

                var data = profile.Occupations.Count == 0
                    ? DocumentRequirementLookupMapper.CreateBaseRequirements()
                    : DocumentRequirementLookupMapper.CreateOccupationRequirements(
                        profile.Occupations
                            .Where(profileOccupation => profileOccupation.Occupation != null)
                            .SelectMany(profileOccupation => profileOccupation.Occupation.OccupationDocumentRequirements
                                .Select(requirement => new DocumentRequirementLookupSource(
                                    requirement.DocumentType,
                                    requirement.IsRequired,
                                    profileOccupation.Occupation.Id,
                                    profileOccupation.Occupation.Name,
                                    profileOccupation.Occupation.OccupationCategory?.Name ?? string.Empty))));

                return new ResponseDto<List<DocumentRequirementLookupDto>>
                {
                    Data = data,
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while loading document requirement lookups.");
                return new ResponseDto<List<DocumentRequirementLookupDto>> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <summary>Returns all active vehicle manufacturers, ordered by name.</summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The list of vehicle manufacturer lookup DTOs.</returns>
        public async Task<ResponseDto<List<VehicleManufacturerLookupDto>>> GetVehicleManufacturers(CancellationToken cancellationToken = default)
        {
            try
            {
                var manufacturers = await unitOfWork.VehicleManufacturerRepository.GetAllAsync(
                    manufacturer => manufacturer.IsActive,
                    asNoTracking: true);

                return new ResponseDto<List<VehicleManufacturerLookupDto>>
                {
                    Data = manufacturers
                        .OrderBy(manufacturer => manufacturer.Name)
                        .Select(manufacturer => new VehicleManufacturerLookupDto
                        {
                            Id = manufacturer.Id,
                            Name = manufacturer.Name,
                            Code = GetLookupCode(manufacturer.Code, manufacturer.Name),
                        })
                        .ToList(),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while loading vehicle manufacturer lookups.");
                return new ResponseDto<List<VehicleManufacturerLookupDto>> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <summary>Returns active vehicle models, optionally filtered to a specific manufacturer.</summary>
        /// <param name="manufacturerId">Optional manufacturer ID to filter models.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The list of vehicle model lookup DTOs ordered by manufacturer then model name.</returns>
        public async Task<ResponseDto<List<VehicleModelLookupDto>>> GetVehicleModels(int? manufacturerId = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var models = await unitOfWork.VehicleModelRepository.GetAllAsync(
                    model => model.IsActive && (!manufacturerId.HasValue || model.VehicleManufacturerId == manufacturerId.Value),
                    include: query => query.Include(model => model.VehicleManufacturer),
                    asNoTracking: true);

                return new ResponseDto<List<VehicleModelLookupDto>>
                {
                    Data = models
                        .OrderBy(model => model.VehicleManufacturer.Name)
                        .ThenBy(model => model.Name)
                        .Select(model => new VehicleModelLookupDto
                        {
                            Id = model.Id,
                            ManufacturerId = model.VehicleManufacturerId,
                            Name = model.Name,
                            Code = GetLookupCode(model.Code, model.Name),
                        })
                        .ToList(),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while loading vehicle model lookups.");
                return new ResponseDto<List<VehicleModelLookupDto>> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <summary>Returns all active budget types used for hire request rate specification, ordered by sort order.</summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The list of budget type lookup DTOs.</returns>
        public async Task<ResponseDto<List<BudgetTypeLookupDto>>> GetBudgetTypes(CancellationToken cancellationToken = default)
        {
            try
            {
                var types = await unitOfWork.BudgetTypeLookupRepository.GetAllAsync(
                    x => x.IsActive,
                    asNoTracking: true);

                return new ResponseDto<List<BudgetTypeLookupDto>>
                {
                    Data = types
                        .OrderBy(x => x.SortOrder)
                        .Select(x => new BudgetTypeLookupDto { Id = x.Id, Name = x.Name, Slug = x.Slug })
                        .ToList(),
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while loading budget type lookups.");
                return new ResponseDto<List<BudgetTypeLookupDto>> { Validation = CustomValidation.InternalServerError };
            }
        }

        /// <summary>
        /// Returns the ordered capability field definitions for a specific occupation.
        /// Merges category-wide fields (OccupationId IS NULL) with occupation-specific ones.
        /// </summary>
        public async Task<ResponseDto<List<OccupationCapabilityFieldDto>>> GetCapabilityFields(
            int occupationId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var occupation = await unitOfWork.OccupationRepository.GetAsync(
                    o => o.Id == occupationId && o.IsActive,
                    asNoTracking: true);

                if (occupation == null)
                {
                    return new ResponseDto<List<OccupationCapabilityFieldDto>> { Validation = CustomValidation.NotFound };
                }

                var fields = await unitOfWork.OccupationCapabilityFields.GetByOccupationAsync(
                    occupationId, occupation.OccupationCategoryId);

                var dtos = fields
                    .OrderBy(f => f.DisplayOrder)
                    .Select(f => new OccupationCapabilityFieldDto
                    {
                        Id = f.Id,
                        OccupationCategoryId = f.OccupationCategoryId,
                        OccupationId = f.OccupationId,
                        FieldKey = f.FieldKey,
                        Label = f.Label,
                        FieldType = f.FieldType,
                        Options = f.Options is not null
                            ? System.Text.Json.JsonSerializer.Deserialize<List<string>>(f.Options)
                            : null,
                        GroupName = f.GroupName,
                        DisplayOrder = f.DisplayOrder,
                    })
                    .ToList();

                return new ResponseDto<List<OccupationCapabilityFieldDto>>
                {
                    Data = dtos,
                    Validation = CustomValidation.Successful,
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while loading capability fields for occupation {OccupationId}.", occupationId);
                return new ResponseDto<List<OccupationCapabilityFieldDto>> { Validation = CustomValidation.InternalServerError };
            }
        }

        private static string GetLookupCode(string code, string name)
        {
            return string.IsNullOrWhiteSpace(code)
                ? new string(name.ToUpperInvariant().Select(character => char.IsLetterOrDigit(character) ? character : '_').ToArray()).Trim('_')
                : code;
        }
    }
}
