// <copyright file="IOccupationCapabilityFieldRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories
{
    using Vettly.Entities;
    using Vettly.Interface.Common;

    /// <summary>
    /// Provides read access to occupation capability field definitions.
    /// </summary>
    public interface IOccupationCapabilityFieldRepository : IRepositoryBase<OccupationCapabilityFieldEntity>
    {
        /// <summary>
        /// Returns all active capability fields for the given occupation, ordered by DisplayOrder.
        /// Includes both occupation-specific fields and category-wide fields (OccupationId IS NULL).
        /// </summary>
        Task<List<OccupationCapabilityFieldEntity>> GetByOccupationAsync(int occupationId, int categoryId);

        /// <summary>
        /// Returns all active capability fields scoped to an occupation category (OccupationId IS NULL).
        /// </summary>
        Task<List<OccupationCapabilityFieldEntity>> GetByCategoryAsync(int categoryId);
    }
}
