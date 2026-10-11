// <copyright file="ManualVerificationReviewRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository
{
    using Vettly.Data.Context;
    using Vettly.Entities;
    using Vettly.Interface.Repositories;
    using Vettly.Repository.Common;

    internal class ManualVerificationReviewRepository(VettlyContext context)
        : RepositoryBase<ManualVerificationReviewEntity>(context), IManualVerificationReviewRepository
    {
    }
}
