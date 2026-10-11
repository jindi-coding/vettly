// <copyright file="VehicleDocumentRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository
{
    using Microsoft.EntityFrameworkCore;
    using Vettly.Data.Context;
    using Vettly.Entities;
    using Vettly.Interface.Repositories;
    using Vettly.Repository.Common;

    /// <inheritdoc cref="IVehicleDocumentRepository"/>
    internal class VehicleDocumentRepository(VettlyContext context)
        : RepositoryBase<VehicleDocumentEntity>(context), IVehicleDocumentRepository
    {
        /// <inheritdoc/>
        public async Task<List<VehicleDocumentEntity>> GetByVehicleAsync(int vehicleId, CancellationToken cancellationToken = default)
        {
            return await this.GetAllAsync(
                d => d.VehicleId == vehicleId && d.IsActive,
                include: q => q.Include(d => d.Attachment),
                asNoTracking: true);
        }

        /// <inheritdoc/>
        public async Task<VehicleDocumentEntity?> GetByIdAsync(int documentId, CancellationToken cancellationToken = default)
        {
            return await this.GetAsync(
                d => d.Id == documentId && d.IsActive,
                include: q => q.Include(d => d.Attachment));
        }

        /// <inheritdoc/>
        public async Task AddAsync(VehicleDocumentEntity document, CancellationToken cancellationToken = default)
        {
            await this.CreateAsync(document, 0, cancellationToken);
        }

        /// <inheritdoc/>
        public async Task DeleteAsync(VehicleDocumentEntity document, CancellationToken cancellationToken = default)
        {
            await this.CreateAsync(document, document.Id, cancellationToken);
        }
    }
}
