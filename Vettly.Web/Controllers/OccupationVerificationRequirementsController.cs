// <copyright file="OccupationVerificationRequirementsController.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Web.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using Vettly.Dto.Response;
    using Vettly.Interface.Services;

    /// <summary>
    /// Exposes endpoints for retrieving occupation verification requirements.
    /// </summary>
    [ApiController]
    [Route("api/v1/occupation-verification-requirements")]
    public class OccupationVerificationRequirementsController(IOccupationRequirementService occupationRequirementService) : ControllerBase
    {
        /// <summary>
        /// Returns the verification requirements for occupations in a category.
        /// </summary>
        /// <param name="categoryId">The identifier of the occupation category.</param>
        /// <returns>The matching occupation verification requirements.</returns>
        [HttpGet("category/{categoryId:int}")]
        [ProducesResponseType(200, Type = typeof(List<OccupationRequirementResponseDto>))]
        public async Task<IActionResult> GetByCategory(int categoryId)
        {
            var response = await occupationRequirementService.GetByCategoryAsync(categoryId);
            return this.StatusCode(response.Validation.Code, response.Data);
        }

        /// <summary>
        /// Returns the verification requirements for a specific occupation.
        /// </summary>
        /// <param name="occupationId">The identifier of the occupation.</param>
        /// <returns>The occupation's verification requirements.</returns>
        [HttpGet("occupation/{occupationId:int}")]
        [ProducesResponseType(200, Type = typeof(List<OccupationRequirementResponseDto>))]
        public async Task<IActionResult> GetByOccupation(int occupationId)
        {
            var response = await occupationRequirementService.GetByOccupationAsync(occupationId);
            return this.StatusCode(response.Validation.Code, response.Data);
        }
    }
}
