// <copyright file="HireRequestDraftRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository;

using Vettly.Data.Context;
using Vettly.Entities;
using Vettly.Interface.Repositories;
using Vettly.Repository.Common;

/// <summary>
/// EF Core repository implementation for hire request draft entities, supporting upsert
/// and deletion of in-progress hire request drafts.
/// </summary>
internal class HireRequestDraftRepository(VettlyContext context)
    : RepositoryBase<HireRequestDraftEntity>(context), IHireRequestDraftRepository
{
    /// <summary>
    /// Returns the hire request draft for the specified employer and worker pair, or <c>null</c>
    /// if no draft exists.
    /// </summary>
    /// <param name="employerProfileId">The employer profile identifier.</param>
    /// <param name="workerProfileId">The worker profile identifier.</param>
    /// <returns>The matching draft entity, or <c>null</c>.</returns>
    public async Task<HireRequestDraftEntity?> GetByEmployerAndWorkerAsync(int employerProfileId, int workerProfileId)
    {
        return await this.GetAsync(
            x => x.EmployerProfileId == employerProfileId && x.WorkerProfileId == workerProfileId,
            asNoTracking: false);
    }

    /// <summary>
    /// Inserts <paramref name="draft"/> if no draft exists for the same employer/worker pair,
    /// or updates the relevant fields on the existing draft record.
    /// </summary>
    /// <param name="draft">The draft entity containing the values to persist.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    public async Task UpsertAsync(HireRequestDraftEntity draft, CancellationToken cancellationToken = default)
    {
        var existing = await this.GetAsync(
            x => x.EmployerProfileId == draft.EmployerProfileId && x.WorkerProfileId == draft.WorkerProfileId);

        if (existing == null)
        {
            await this.TableSet.AddAsync(draft, cancellationToken);
        }
        else
        {
            existing.ProfileOccupationId = draft.ProfileOccupationId;
            existing.OccupationCategoryId = draft.OccupationCategoryId;
            existing.OccupationSlug = draft.OccupationSlug;
            existing.DraftJson = draft.DraftJson;
            existing.CurrentStep = draft.CurrentStep;
            existing.ExpiresAt = draft.ExpiresAt;
            existing.UpdatedUser = draft.UpdatedUser;
            existing.UpdatedDate = draft.UpdatedDate;
        }
    }

    /// <summary>
    /// Marks <paramref name="draft"/> for deletion from the database.
    /// </summary>
    /// <param name="draft">The draft entity to remove.</param>
    public void DeleteDraft(HireRequestDraftEntity draft)
    {
        this.TableSet.Remove(draft);
    }
}
