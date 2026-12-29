// <copyright file="IPaymentAuditRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories
{
    using Vettly.Entities;
    using Vettly.Interface.Common;

    /// <summary>
    /// Provides persistence operations for payment audit log entries.
    /// </summary>
    public interface IPaymentAuditRepository : IRepositoryBase<PaymentAuditEntity>
    {
    }
}
