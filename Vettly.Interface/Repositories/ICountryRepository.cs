// <copyright file="ICountryRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories
{
    using Vettly.Entities;
    using Vettly.Interface.Common;

    /// <summary>
    /// Provides persistence operations for country reference data records.
    /// </summary>
    public interface ICountryRepository : IRepositoryBase<CountryEntity>
    {
    }
}
