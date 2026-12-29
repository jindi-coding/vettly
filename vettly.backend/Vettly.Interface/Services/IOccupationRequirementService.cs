// <copyright file="IOccupationRequirementService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Response;

    /// <summary>
    /// Provides occupation verification requirement lookups for the worker and public endpoints.
    /// </summary>
    public interface IOccupationRequirementService
    {
        /// <summary>
        /// Returns all requirements for the given occupation category.
        /// </summary>
        /// <param name="categoryId">The occupation category identifier.</param>
        /// <returns>A list of requirement DTOs for the category.</returns>
        Task<ResponseDto<List<OccupationRequirementResponseDto>>> GetByCategoryAsync(int categoryId);

        /// <summary>
        /// Returns all requirements for the given occupation.
        /// </summary>
        /// <param name="occupationId">The occupation identifier.</param>
        /// <returns>A list of requirement DTOs for the occupation.</returns>
        Task<ResponseDto<List<OccupationRequirementResponseDto>>> GetByOccupationAsync(int occupationId);

        /// <summary>
        /// Returns all requirements applicable to the authenticated worker, including which are missing.
        /// </summary>
        /// <returns>A consolidated requirements response including missing mandatory items.</returns>
        Task<ResponseDto<WorkerRequirementsResponseDto>> GetForWorkerAsync();
    }
}
