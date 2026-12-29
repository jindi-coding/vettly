// <copyright file="OccupationPricingRequirementRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository
{
    using Vettly.Data.Context;
    using Vettly.Entities;
    using Vettly.Interface.Repositories;
    using Vettly.Repository.Common;

    /// <summary>
    /// EF Core repository implementation for occupation pricing requirement records.
    /// </summary>
    internal class OccupationPricingRequirementRepository(VettlyContext context) : RepositoryBase<OccupationPricingEntity>(context), IOccupationPricingRequirementRepository
    {
    }
}
