// <copyright file="EmployerDocumentRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository
{
    using Microsoft.EntityFrameworkCore;
    using Vettly.Data.Context;
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Repositories;
    using Vettly.Repository.Common;

    /// <inheritdoc cref="IEmployerDocumentRepository"/>
    internal class EmployerDocumentRepository(VettlyContext context)
        : RepositoryBase<EmployerDocumentEntity>(context), IEmployerDocumentRepository
    {
        /// <inheritdoc/>
        public async Task<List<EmployerDocumentEntity>> GetByEmployerAsync(int employerProfileId, CancellationToken cancellationToken = default)
        {
            return await this.GetAllAsync(
                d => d.EmployerProfileId == employerProfileId && d.IsActive,
                include: q => q.Include(d => d.Attachment),
                asNoTracking: true);
        }

        /// <inheritdoc/>
        public async Task<EmployerDocumentEntity?> GetByIdAsync(int documentId, CancellationToken cancellationToken = default)
        {
            return await this.GetAsync(
                d => d.Id == documentId && d.IsActive,
                include: q => q.Include(d => d.Attachment));
        }

        /// <inheritdoc/>
        public async Task<EmployerDocumentEntity?> GetByIdForAdminAsync(int documentId, CancellationToken cancellationToken = default)
        {
            return await this.GetAsync(
                d => d.Id == documentId && d.IsActive,
                include: q => q
                    .Include(d => d.Attachment)
                    .Include(d => d.EmployerProfile)
                        .ThenInclude(ep => ep.User));
        }

        /// <inheritdoc/>
        public async Task<List<EmployerDocumentEntity>> GetAllForAdminAsync(
            VerificationStatus? status,
            int? employerProfileId,
            CancellationToken cancellationToken = default)
        {
            return await this.GetAllAsync(
                d => d.IsActive &&
                     (!status.HasValue || d.Status == status.Value) &&
                     (!employerProfileId.HasValue || d.EmployerProfileId == employerProfileId.Value),
                include: q => q
                    .Include(d => d.Attachment)
                    .Include(d => d.EmployerProfile),
                asNoTracking: true);
        }

        /// <inheritdoc/>
        public async Task AddAsync(EmployerDocumentEntity document, CancellationToken cancellationToken = default)
        {
            await this.CreateAsync(document, 0, cancellationToken);
        }

        /// <inheritdoc/>
        public async Task DeleteAsync(EmployerDocumentEntity document, CancellationToken cancellationToken = default)
        {
            await this.CreateAsync(document, document.Id, cancellationToken);
        }
    }
}
