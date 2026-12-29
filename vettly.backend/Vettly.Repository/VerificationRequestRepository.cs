// <copyright file="VerificationRequestRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository
{
    using Vettly.Data.Context;
    using Vettly.Entities;
    using Vettly.Interface.Repositories;
    using Vettly.Repository.Common;

    internal class VerificationRequestRepository(VettlyContext context)
        : RepositoryBase<VerificationRequestEntity>(context), IVerificationRequestRepository
    {
    }
}
