// <copyright file="IEmployerDocumentRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories
{
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Common;

    /// <summary>
    /// Provides persistence operations for employer business verification documents.
    /// </summary>
    public interface IEmployerDocumentRepository : IRepositoryBase<EmployerDocumentEntity>
    {
        /// <summary>
        /// Returns all active documents for the specified employer profile, including their attachment data.
        /// </summary>
        /// <param name="employerProfileId">The integer identifier of the employer profile.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>A list of active employer documents, or an empty list if none exist.</returns>
        Task<List<EmployerDocumentEntity>> GetByEmployerAsync(int employerProfileId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns a single active employer document by its identifier, including attachment data.
        /// </summary>
        /// <param name="documentId">The identifier of the document to retrieve.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        /// <returns>The document entity, or null if no active record exists with the given ID.</returns>
        Task<EmployerDocumentEntity?> GetByIdAsync(int documentId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns a single active employer document by its identifier for admin review, including attachment
        /// and employer profile navigation properties.
        /// </summary>
        Task<EmployerDocumentEntity?> GetByIdForAdminAsync(int documentId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns all active employer documents for admin review, optionally filtered by status and employer.
        /// Includes attachment and employer profile navigation properties.
        /// </summary>
        Task<List<EmployerDocumentEntity>> GetAllForAdminAsync(
            VerificationStatus? status,
            int? employerProfileId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Stages a new employer document entity for insertion.
        /// </summary>
        /// <param name="document">The document entity to add.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task AddAsync(EmployerDocumentEntity document, CancellationToken cancellationToken = default);

        /// <summary>
        /// Soft-deletes an employer document by marking it inactive.
        /// </summary>
        /// <param name="document">The document entity to soft-delete.</param>
        /// <param name="cancellationToken">Token to observe for cancellation.</param>
        Task DeleteAsync(EmployerDocumentEntity document, CancellationToken cancellationToken = default);
    }
}
