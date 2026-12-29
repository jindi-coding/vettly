// <copyright file="OccupationVerificationRequirementRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository
{
    using Microsoft.EntityFrameworkCore;
    using Vettly.Data.Context;
    using Vettly.Entities;
    using Vettly.Interface.Repositories;
    using Vettly.Repository.Common;

    /// <inheritdoc cref="IOccupationVerificationRequirementRepository"/>
    internal class OccupationVerificationRequirementRepository(VettlyContext context)
        : RepositoryBase<OccupationVerificationRequirementEntity>(context), IOccupationVerificationRequirementRepository
    {
        /// <inheritdoc/>
        public async Task<List<OccupationVerificationRequirementEntity>> GetByCategoryAsync(int categoryId)
        {
            return await this.Context.OccupationVerificationRequirements
                .AsNoTracking()
                .Where(r => r.OccupationCategoryId == categoryId && r.IsActive)
                .OrderBy(r => r.DisplayOrder)
                .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<List<OccupationVerificationRequirementEntity>> GetByOccupationAsync(int occupationId)
        {
            return await this.Context.OccupationVerificationRequirements
                .AsNoTracking()
                .Where(r => r.OccupationId == occupationId && r.IsActive)
                .OrderBy(r => r.DisplayOrder)
                .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<List<OccupationVerificationRequirementEntity>> GetForWorkerAsync(
            int categoryId,
            List<int> occupationIds)
        {
            return await this.Context.OccupationVerificationRequirements
                .AsNoTracking()
                .Where(r => r.IsActive &&
                    ((r.OccupationCategoryId == categoryId && r.OccupationId == null) ||
                     (r.OccupationId != null && occupationIds.Contains(r.OccupationId.Value))))
                .OrderBy(r => r.DisplayOrder)
                .ToListAsync();
        }
    }
}
