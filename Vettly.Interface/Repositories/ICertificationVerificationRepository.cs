// <copyright file="ICertificationVerificationRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories
{
    using Vettly.Entities;
    using Vettly.Interface.Common;

    /// <summary>
    /// Provides persistence operations for certification verification audit records.
    /// </summary>
    public interface ICertificationVerificationRepository : IRepositoryBase<CertificationVerificationEntity>
    {
        /// <summary>
        /// Returns all audit records for the given worker certification, ordered by creation date descending.
        /// </summary>
        /// <param name="workerCertificationId">The worker certification identifier.</param>
        /// <returns>All audit entries for the certification.</returns>
        Task<List<CertificationVerificationEntity>> GetByCertificationAsync(int workerCertificationId);
    }
}
