// <copyright file="IVehicleDocumentRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories
{
    using Vettly.Entities;
    using Vettly.Interface.Common;

    /// <summary>
    /// Provides persistence operations for vehicle documents.
    /// </summary>
    public interface IVehicleDocumentRepository : IRepositoryBase<VehicleDocumentEntity>
    {
        /// <summary>
        /// Returns all active documents for the specified vehicle, including their attachment data.
        /// </summary>
        /// <param name="vehicleId">The identifier of the vehicle whose documents to retrieve.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>A list of active vehicle documents, or an empty list if none exist.</returns>
        Task<List<VehicleDocumentEntity>> GetByVehicleAsync(int vehicleId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns a single active document by its identifier, including attachment data.
        /// </summary>
        /// <param name="documentId">The identifier of the document to retrieve.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The document entity, or null if no active record exists with the given ID.</returns>
        Task<VehicleDocumentEntity?> GetByIdAsync(int documentId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Stages a new vehicle document entity for insertion.
        /// </summary>
        /// <param name="document">The document entity to add.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task AddAsync(VehicleDocumentEntity document, CancellationToken cancellationToken = default);

        /// <summary>
        /// Soft-deletes a vehicle document by marking it inactive.
        /// </summary>
        /// <param name="document">The document entity to soft-delete.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task DeleteAsync(VehicleDocumentEntity document, CancellationToken cancellationToken = default);
    }
}
