// <copyright file="HireOccupationRequirementsRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository;

using Vettly.Data.Context;
using Vettly.Entities;
using Vettly.Interface.Repositories;
using Vettly.Repository.Common;

/// <summary>
/// EF Core repository implementation for hire occupation requirement records.
/// </summary>
internal class HireOccupationRequirementsRepository(VettlyContext context)
    : RepositoryBase<HireOccupationRequirementsEntity>(context), IHireOccupationRequirementsRepository
{
}
