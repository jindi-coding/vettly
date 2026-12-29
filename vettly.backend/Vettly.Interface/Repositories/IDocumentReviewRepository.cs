// <copyright file="IDocumentReviewRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories
{
    using Vettly.Entities;
    using Vettly.Interface.Common;

    /// <summary>
    /// Provides persistence operations for document review records.
    /// </summary>
    public interface IDocumentReviewRepository : IRepositoryBase<DocumentReviewEntity>
    {
    }
}
