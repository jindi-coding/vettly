// <copyright file="IAdminAuditLogRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories
{
    using Vettly.Entities;
    using Vettly.Interface.Common;

    /// <summary>
    /// Provides persistence operations for admin audit log entries.
    /// </summary>
    public interface IAdminAuditLogRepository : IRepositoryBase<AdminAuditLogEntity>
    {
    }
}
