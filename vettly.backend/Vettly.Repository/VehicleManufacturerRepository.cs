// <copyright file="VehicleManufacturerRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository
{
    using Vettly.Data.Context;
    using Vettly.Entities;
    using Vettly.Interface.Repositories;
    using Vettly.Repository.Common;

    /// <summary>
    /// EF Core repository implementation for vehicle manufacturer reference data.
    /// </summary>
    internal class VehicleManufacturerRepository(VettlyContext context) : RepositoryBase<VehicleManufacturerEntity>(context), IVehicleManufacturerRepository
    {
    }
}
