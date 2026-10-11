// <copyright file="OccupationCapabilityFieldRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository
{
    using Microsoft.EntityFrameworkCore;
    using Vettly.Data.Context;
    using Vettly.Entities;
    using Vettly.Interface.Repositories;
    using Vettly.Repository.Common;

    /// <inheritdoc cref="IOccupationCapabilityFieldRepository"/>
    internal class OccupationCapabilityFieldRepository(VettlyContext context)
        : RepositoryBase<OccupationCapabilityFieldEntity>(context), IOccupationCapabilityFieldRepository
    {
        /// <inheritdoc/>
        public async Task<List<OccupationCapabilityFieldEntity>> GetByOccupationAsync(int occupationId, int categoryId)
        {
            var occupationFields = await this.Context.OccupationCapabilityFields
                .AsNoTracking()
                .Where(f => f.IsActive && f.OccupationId == occupationId)
                .OrderBy(f => f.DisplayOrder)
                .ToListAsync();

            if (occupationFields.Count > 0)
            {
                return occupationFields;
            }

            return await this.Context.OccupationCapabilityFields
                .AsNoTracking()
                .Where(f => f.IsActive && f.OccupationId == null && f.OccupationCategoryId == categoryId)
                .OrderBy(f => f.DisplayOrder)
                .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<List<OccupationCapabilityFieldEntity>> GetByCategoryAsync(int categoryId)
        {
            return await this.Context.OccupationCapabilityFields
                .AsNoTracking()
                .Where(f => f.IsActive && f.OccupationCategoryId == categoryId && f.OccupationId == null)
                .OrderBy(f => f.DisplayOrder)
                .ToListAsync();
        }
    }
}
