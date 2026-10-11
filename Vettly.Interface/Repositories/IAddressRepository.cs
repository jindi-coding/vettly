// <copyright file="IAddressRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories
{
    using Vettly.Entities;
    using Vettly.Interface.Common;

    /// <summary>
    /// Repository abstraction for worker address persistence.
    /// </summary>
    public interface IAddressRepository : IRepositoryBase<AddressEntity>
    {
    }
}
