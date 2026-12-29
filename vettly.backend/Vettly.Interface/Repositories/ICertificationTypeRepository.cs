// <copyright file="ICertificationTypeRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories
{
    using Vettly.Entities;
    using Vettly.Interface.Common;

    /// <summary>
    /// Provides persistence operations for certification type definitions.
    /// </summary>
    public interface ICertificationTypeRepository : IRepositoryBase<CertificationTypeEntity>
    {
        /// <summary>
        /// Returns all active certification types associated with the given occupation category.
        /// </summary>
        /// <param name="categoryId">The occupation category identifier.</param>
        /// <returns>All active certification types for the category, ordered by DisplayOrder.</returns>
        Task<List<CertificationTypeEntity>> GetByCategoryAsync(int categoryId);

        /// <summary>
        /// Returns all active certification types associated with the given occupation.
        /// </summary>
        /// <param name="occupationId">The occupation identifier.</param>
        /// <returns>All active certification types for the occupation, ordered by DisplayOrder.</returns>
        Task<List<CertificationTypeEntity>> GetByOccupationAsync(int occupationId);

        /// <summary>
        /// Returns all active certification types applicable to a worker based on their category and specific occupations.
        /// Includes category-level types (OccupationId IS NULL) and occupation-specific rows.
        /// </summary>
        /// <param name="categoryId">The worker's occupation category identifier.</param>
        /// <param name="occupationIds">The worker's specific occupation identifiers.</param>
        /// <returns>All matching certification types ordered by DisplayOrder.</returns>
        Task<List<CertificationTypeEntity>> GetForWorkerAsync(int categoryId, List<int> occupationIds);

        /// <summary>
        /// Returns the certification type with the given code, or null if not found.
        /// </summary>
        /// <param name="code">The unique certification type code.</param>
        /// <returns>The matching certification type, or null.</returns>
        Task<CertificationTypeEntity?> GetByCodeAsync(string code);
    }
}
