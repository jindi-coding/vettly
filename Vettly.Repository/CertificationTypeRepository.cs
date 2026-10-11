// <copyright file="CertificationTypeRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository
{
    using Microsoft.EntityFrameworkCore;
    using Vettly.Data.Context;
    using Vettly.Entities;
    using Vettly.Interface.Repositories;
    using Vettly.Repository.Common;

    /// <inheritdoc cref="ICertificationTypeRepository"/>
    internal class CertificationTypeRepository(VettlyContext context)
        : RepositoryBase<CertificationTypeEntity>(context), ICertificationTypeRepository
    {
        /// <inheritdoc/>
        public async Task<List<CertificationTypeEntity>> GetByCategoryAsync(int categoryId)
        {
            return await this.Context.CertificationTypes
                .AsNoTracking()
                .Where(ct => ct.OccupationCategoryId == categoryId && ct.IsActive)
                .OrderBy(ct => ct.DisplayOrder)
                .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<List<CertificationTypeEntity>> GetByOccupationAsync(int occupationId)
        {
            return await this.Context.CertificationTypes
                .AsNoTracking()
                .Where(ct => ct.OccupationId == occupationId && ct.IsActive)
                .OrderBy(ct => ct.DisplayOrder)
                .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<List<CertificationTypeEntity>> GetForWorkerAsync(
            int categoryId,
            List<int> occupationIds)
        {
            return await this.Context.CertificationTypes
                .AsNoTracking()
                .Where(ct => ct.IsActive &&
                    ((ct.OccupationCategoryId == null && ct.OccupationId == null) ||
                     ct.OccupationCategoryId == categoryId ||
                     (ct.OccupationId != null && occupationIds.Contains(ct.OccupationId.Value))))
                .OrderBy(ct => ct.DisplayOrder)
                .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<CertificationTypeEntity?> GetByCodeAsync(string code)
        {
            return await this.GetAsync(ct => ct.Code == code && ct.IsActive, asNoTracking: true);
        }
    }
}
