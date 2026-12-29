// <copyright file="AttachmentsRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository
{
    using Vettly.Data.Context;
    using Vettly.Entities;
    using Vettly.Interface.Repositories;
    using Vettly.Repository.Common;

    /// <summary>
    /// EF Core repository implementation for file attachment entities.
    /// </summary>
    internal class AttachmentsRepository(VettlyContext context) : RepositoryBase<AttachmentsEntity>(context), IAttachmentsRepository
    {
    }
}
