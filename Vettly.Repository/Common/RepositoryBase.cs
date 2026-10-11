// <copyright file="RepositoryBase.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository.Common
{
    using System.Linq.Expressions;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Query;
    using Vettly.Data.Context;
    using Vettly.Interface.Common;

    /// <inheritdoc cref="IRepositoryBase{TEntity}"/>
    internal class RepositoryBase<TEntity> : IRepositoryBase<TEntity>
        where TEntity : class
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RepositoryBase{TEntity}"/> class using the provided VettlyContext.
        /// </summary>
        /// <remarks>Stores the provided context and initializes TableSet by calling
        /// context.Set<TEntity>().</remarks>
        /// <param name="context">The VettlyContext used to access the database and to obtain the DbSet for TEntity.</param>
        public RepositoryBase(VettlyContext context)
        {
            this.Context = context;
            this.TableSet = this.Context.Set<TEntity>();
        }

        /// <summary>
        /// Gets the VettlyContext database context used to access and manipulate the application's persistent data.
        /// </summary>
        /// <remarks>Assigned in the constructor or provided by dependency injection. It is not intended
        /// to be reassigned; disposal is managed externally (for example, by the DI container).</remarks>
        protected VettlyContext Context { get; }

        /// <summary>
        /// Gets the DbSet<TEntity> that provides access to the entity set managed by the underlying DbContext.
        /// </summary>
        /// <remarks>Intended for use by the class and its derived types. The setter is private; override
        /// the property to replace the DbSet in subclasses. The DbSet instance is owned by the DbContext and must not
        /// be disposed by callers.</remarks>
        protected virtual DbSet<TEntity> TableSet { get; private set; }

        /// <inheritdoc/>
        public async Task CreateAsync(TEntity entity, int id, CancellationToken cancellationToken = default)
        {
            if (id > 0)
            {
                this.TableSet.Update(entity);
            }
            else
            {
                await this.TableSet.AddAsync(entity, cancellationToken);
            }
        }

        /// <inheritdoc/>
        public async Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
        {
            await this.TableSet.AddRangeAsync(entities, cancellationToken);
        }

        /// <inheritdoc/>
        public void Remove(TEntity entity)
        {
            this.TableSet.Remove(entity);
        }

        /// <inheritdoc/>
        public void RemoveRange(IEnumerable<TEntity> entities)
        {
            this.TableSet.RemoveRange(entities);
        }

        /// <inheritdoc/>
        public async Task CreateAsync(TEntity entity, string id, CancellationToken cancellationToken = default)
        {
            if (!string.IsNullOrEmpty(id))
            {
                this.TableSet.Update(entity);
            }
            else
            {
                await this.TableSet.AddAsync(entity, cancellationToken);
            }
        }

        /// <inheritdoc/>
        public async virtual Task<List<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>> predicate = null!, Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object?>> include = null!, bool asNoTracking = false, bool asSplitQuery = false)
        {
            return await this.GetQueryable(predicate, include, asNoTracking, asSplitQuery).ToListAsync();
        }

        /// <inheritdoc/>
        public async virtual Task<TEntity?> GetAsync(Expression<Func<TEntity, bool>> predicate = null!, Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object?>> include = null!, bool asNoTracking = false, bool asSplitQuery = false)
        {
            return await this.GetQueryable(predicate, include, asNoTracking, asSplitQuery).FirstOrDefaultAsync();
        }

        private IQueryable<TEntity> GetQueryable(
            Expression<Func<TEntity, bool>> predicate = null!,
            Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object?>> include = null!,
            bool asNoTracking = false,
            bool asSplitQuery = false)
        {
            IQueryable<TEntity> query = this.TableSet;

            if (predicate != null)
            {
                query = query.Where(predicate);
            }

            if (include != null)
            {
                query = include(query);
            }

            if (asNoTracking)
            {
                query = query.AsNoTracking();
            }

            if (asSplitQuery)
            {
                query = query.AsSplitQuery();
            }

            return query;
        }
    }
}
