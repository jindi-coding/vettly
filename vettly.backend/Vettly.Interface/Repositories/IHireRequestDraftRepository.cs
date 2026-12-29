// <copyright file="IHireRequestDraftRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories;

using Vettly.Entities;
using Vettly.Interface.Common;

/// <summary>
/// Provides persistence operations for hire request draft entities.
/// </summary>
public interface IHireRequestDraftRepository : IRepositoryBase<HireRequestDraftEntity>
{
    /// <summary>
    /// Returns the active draft for the given employer and worker combination, or null if none exists.
    /// </summary>
    /// <param name="employerProfileId">The numeric ID of the employer profile.</param>
    /// <param name="workerProfileId">The numeric ID of the worker profile.</param>
    /// <returns>The matching draft entity, or null.</returns>
    Task<HireRequestDraftEntity?> GetByEmployerAndWorkerAsync(int employerProfileId, int workerProfileId);

    /// <summary>
    /// Inserts a new draft or replaces the existing one for the same employer-worker pair.
    /// </summary>
    /// <param name="draft">The draft entity to persist.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task UpsertAsync(HireRequestDraftEntity draft, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes the draft with the given ID from the store.
    /// </summary>
    /// <param name="draft">The draft entity to delete.</param>
    void DeleteDraft(HireRequestDraftEntity draft);
}
