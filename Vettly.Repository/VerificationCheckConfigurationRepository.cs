// <copyright file="VerificationCheckConfigurationRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository
{
    using Microsoft.EntityFrameworkCore;
    using Vettly.Data.Context;
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Repositories;
    using Vettly.Repository.Common;

    internal class VerificationCheckConfigurationRepository(VettlyContext context)
        : RepositoryBase<VerificationCheckConfigurationEntity>(context), IVerificationCheckConfigurationRepository
    {
        public async Task<List<VerificationCheckConfigurationEntity>> GetEnabledBySubjectTypesAsync(
            IReadOnlyCollection<VerificationSubjectType> subjectTypes,
            CancellationToken cancellationToken = default)
        {
            return await this.Context.Set<VerificationCheckConfigurationEntity>()
                .Where(config => config.IsActive && config.IsEnabled && subjectTypes.Contains(config.SubjectType))
                .OrderBy(config => config.DisplayOrder)
                .ThenBy(config => config.DisplayLabel)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task<VerificationCheckConfigurationEntity?> GetBySubjectAndCheckAsync(
            VerificationSubjectType subjectType,
            VerificationCheckType checkType,
            CancellationToken cancellationToken = default)
        {
            return await this.Context.Set<VerificationCheckConfigurationEntity>()
                .FirstOrDefaultAsync(
                    config => config.SubjectType == subjectType &&
                        config.CheckType == checkType,
                    cancellationToken);
        }
    }
}
