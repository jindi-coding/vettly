// <copyright file="IOccupationVerificationRequirementRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories
{
    using Vettly.Entities;
    using Vettly.Interface.Common;

    /// <summary>
    /// Provides persistence operations for occupation verification requirement definitions.
    /// </summary>
    public interface IOccupationVerificationRequirementRepository : IRepositoryBase<OccupationVerificationRequirementEntity>
    {
        /// <summary>
        /// Returns all active requirements associated with the given occupation category.
        /// </summary>
        /// <param name="categoryId">The occupation category identifier.</param>
        /// <returns>All active requirements for the category, ordered by DisplayOrder.</returns>
        Task<List<OccupationVerificationRequirementEntity>> GetByCategoryAsync(int categoryId);

        /// <summary>
        /// Returns all active requirements associated with the given occupation.
        /// </summary>
        /// <param name="occupationId">The occupation identifier.</param>
        /// <returns>All active requirements for the occupation, ordered by DisplayOrder.</returns>
        Task<List<OccupationVerificationRequirementEntity>> GetByOccupationAsync(int occupationId);

        /// <summary>
        /// Returns all active requirements applicable to a worker based on their category and specific occupations.
        /// Includes category-level requirements (OccupationId IS NULL) and occupation-specific rows.
        /// </summary>
        /// <param name="categoryId">The worker's occupation category identifier.</param>
        /// <param name="occupationIds">The worker's specific occupation identifiers.</param>
        /// <returns>All matching requirements ordered by DisplayOrder.</returns>
        Task<List<OccupationVerificationRequirementEntity>> GetForWorkerAsync(int categoryId, List<int> occupationIds);
    }
}
