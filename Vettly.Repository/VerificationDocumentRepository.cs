// <copyright file="VerificationDocumentRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository
{
    using Vettly.Data.Context;
    using Vettly.Entities;
    using Vettly.Interface.Repositories;
    using Vettly.Repository.Common;

    internal class VerificationDocumentRepository(VettlyContext context)
        : RepositoryBase<VerificationDocumentEntity>(context), IVerificationDocumentRepository
    {
    }
}
