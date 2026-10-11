// <copyright file="IRepositoryBase.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Common
{
    using System.Linq.Expressions;
    using Microsoft.EntityFrameworkCore.Query;

    /// <summary>
    /// Represents a generic repository that provides basic create, add, remove, and query operations for entity types,
    /// with support for asynchronous execution, eager loading, and tracking options.
    /// </summary>
    /// <remarks>Implementations typically interact with a data store (for example, an ORM) and should honor
    /// cancellation tokens, include expressions, and tracking behavior exposed by the query methods.</remarks>
    /// <typeparam name="TEntity">The entity type managed by the repository; must be a reference type that represents a persistence model.</typeparam>
    public interface IRepositoryBase<TEntity>
        where TEntity : class
    {
        /// <summary>
        /// Asynchronously creates the specified entity using the provided identifier.
        /// </summary>
        /// <remarks>Implementations should validate inputs, honor the cancellation token, and surface
        /// errors for conflicts or validation failures.</remarks>
        /// <param name="entity">The entity to create.</param>
        /// <param name="id">The identifier to assign to the created entity.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation.</param>
        /// <returns>A Task that represents the asynchronous create operation.</returns>
        Task CreateAsync(TEntity entity, int id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Creates an entity with the specified identifier asynchronously.
        /// </summary>
        /// <param name="entity">The entity to create.</param>
        /// <param name="id">The identifier to assign to the entity.</param>
        /// <param name="cancellationToken">A cancellation token to observe while creating the entity.</param>
        /// <returns>A task that represents the asynchronous create operation.</returns>
        Task CreateAsync(TEntity entity, string id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Adds the specified entities to the underlying store asynchronously.
        /// </summary>
        /// <param name="entities">The entities to add.</param>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A task that represents the asynchronous add operation.</returns>
        Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);

        /// <summary>
        /// Removes the specified entity from the repository or context.
        /// </summary>
        /// <param name="entity">The entity to remove.</param>
        void Remove(TEntity entity);

        /// <summary>
        /// Removes the specified entities from the underlying set or context.
        /// </summary>
        /// <remarks>Changes are applied to the in-memory collection; persistence depends on the
        /// repository or context (for example, by calling SaveChanges). Implementations may optimize removal as a bulk
        /// operation.</remarks>
        /// <param name="entities">The entities to remove.</param>
        void RemoveRange(IEnumerable<TEntity> entities);

        /// <summary>
        /// Asynchronously retrieves entities matching an optional filter with optional eager-loading and query behavior
        /// controls.
        /// </summary>
        /// <remarks>Query execution occurs when the returned task is awaited. Exceptions from the
        /// underlying data provider are propagated through the task.</remarks>
        /// <param name="predicate">Filter expression to apply to the query; when null, no filtering is applied.</param>
        /// <param name="include">Function that configures related entities to include in the query; when null, related data is not included.</param>
        /// <param name="asNoTracking">If true, the query is executed without change tracking.</param>
        /// <param name="asSplitQuery">If true, executes the query as split queries to avoid cartesian explosion when including related
        /// collections.</param>
        /// <returns>A task that represents the asynchronous operation and contains a list of matching entities.</returns>
        Task<List<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>> predicate = null!, Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object?>> include = null!, bool asNoTracking = false, bool asSplitQuery = false);

        /// <summary>
        /// Retrieves a single entity that matches the specified predicate.
        /// </summary>
        /// <remarks>Execution is performed by the underlying data provider (for example, Entity Framework
        /// Core); include and tracking options affect query behavior and performance.</remarks>
        /// <param name="predicate">Filter expression used to locate the entity; null to apply no filter.</param>
        /// <param name="include">Function that configures related entities to include in the query.</param>
        /// <param name="asNoTracking">When true, disables change tracking for the returned entity (optimized for read-only scenarios).</param>
        /// <param name="asSplitQuery">When true, loads related collections using split queries to reduce cartesian-product issues.</param>
        /// <returns>A task that resolves to the matched entity, or null if no entity satisfies the predicate.</returns>
        Task<TEntity?> GetAsync(Expression<Func<TEntity, bool>> predicate = null!, Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object?>> include = null!, bool asNoTracking = false, bool asSplitQuery = false);
    }
}
