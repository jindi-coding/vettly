// <copyright file="IVerificationCheckConfigurationRepository.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Repositories
{
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Common;

    public interface IVerificationCheckConfigurationRepository : IRepositoryBase<VerificationCheckConfigurationEntity>
    {
        Task<List<VerificationCheckConfigurationEntity>> GetEnabledBySubjectTypesAsync(
            IReadOnlyCollection<VerificationSubjectType> subjectTypes,
            CancellationToken cancellationToken = default);

        Task<VerificationCheckConfigurationEntity?> GetBySubjectAndCheckAsync(
            VerificationSubjectType subjectType,
            VerificationCheckType checkType,
            CancellationToken cancellationToken = default);
    }
}
