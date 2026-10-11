// <copyright file="VerificationHistoryRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository
{
    using Vettly.Data.Context;
    using Vettly.Entities;
    using Vettly.Interface.Repositories;
    using Vettly.Repository.Common;

    /// <summary>
    /// EF Core repository implementation for worker verification history records.
    /// </summary>
    internal class VerificationHistoryRepository(VettlyContext context) : RepositoryBase<VerificationHistoryEntity>(context), IVerificationHistoryRepository
    {
    }
}
