// <copyright file="CertificationVerificationRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository
{
    using Microsoft.EntityFrameworkCore;
    using Vettly.Data.Context;
    using Vettly.Entities;
    using Vettly.Interface.Repositories;
    using Vettly.Repository.Common;

    /// <inheritdoc cref="ICertificationVerificationRepository"/>
    internal class CertificationVerificationRepository(VettlyContext context)
        : RepositoryBase<CertificationVerificationEntity>(context), ICertificationVerificationRepository
    {
        /// <inheritdoc/>
        public async Task<List<CertificationVerificationEntity>> GetByCertificationAsync(int workerCertificationId)
        {
            return await this.Context.CertificationVerifications
                .AsNoTracking()
                .Where(v => v.WorkerCertificationId == workerCertificationId && v.IsActive)
                .OrderByDescending(v => v.CreatedDate)
                .ToListAsync();
        }
    }
}
