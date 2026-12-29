// <copyright file="RepositoryEntitiesServiceExtension.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository.Extensions
{
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Vettly.Entities;
    using Vettly.Entities.Account;
    using Vettly.Interface.Common;
    using Vettly.Repository.Common;

    /// <summary>
    /// Provides an extension method that registers generic <c>RepositoryBase&lt;TEntity&gt;</c>
    /// implementations for core application entities with the DI container.
    /// </summary>
    public static class RepositoryEntitiesServiceExtension
    {
        /// <summary>
        /// Registers scoped <see cref="Vettly.Repository.Common.RepositoryBase{TEntity}"/> bindings
        /// for all core application entity types so they can be resolved as
        /// <see cref="Vettly.Interface.Common.IRepositoryBase{TEntity}"/>.
        /// </summary>
        /// <param name="services">The <see cref="IServiceCollection"/> to add the registrations to.</param>
        /// <param name="configuration">The application configuration (reserved for future use).</param>
        public static void AddRepositoryEntitiesServiceExtension(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IRepositoryBase<OccupationEntity>, RepositoryBase<OccupationEntity>>();
            services.AddScoped<IRepositoryBase<AttachmentsEntity>, RepositoryBase<AttachmentsEntity>>();
            services.AddScoped<IRepositoryBase<CountryEntity>, RepositoryBase<CountryEntity>>();
            services.AddScoped<IRepositoryBase<ProvinceEntity>, RepositoryBase<ProvinceEntity>>();
            services.AddScoped<IRepositoryBase<OccupationDocumentRequirementEntity>, RepositoryBase<OccupationDocumentRequirementEntity>>();
            services.AddScoped<IRepositoryBase<OccupationPricingEntity>, RepositoryBase<OccupationPricingEntity>>();
            services.AddScoped<IRepositoryBase<ProfileDocumentEntity>, RepositoryBase<ProfileDocumentEntity>>();
            services.AddScoped<IRepositoryBase<VerificationEntity>, RepositoryBase<VerificationEntity>>();
            services.AddScoped<IRepositoryBase<VerificationDisclosureEntity>, RepositoryBase<VerificationDisclosureEntity>>();
            services.AddScoped<IRepositoryBase<SensitiveDataAccessLogEntity>, RepositoryBase<SensitiveDataAccessLogEntity>>();
            services.AddScoped<IRepositoryBase<VerificationHistoryEntity>, RepositoryBase<VerificationHistoryEntity>>();
            services.AddScoped<IRepositoryBase<DocumentReviewEntity>, RepositoryBase<DocumentReviewEntity>>();
            services.AddScoped<IRepositoryBase<EmployerProfileEntity>, RepositoryBase<EmployerProfileEntity>>();
            services.AddScoped<IRepositoryBase<PaymentEntity>, RepositoryBase<PaymentEntity>>();
            services.AddScoped<IRepositoryBase<SubscriptionEntity>, RepositoryBase<SubscriptionEntity>>();
            services.AddScoped<IRepositoryBase<SubscriptionPlanEntity>, RepositoryBase<SubscriptionPlanEntity>>();
            services.AddScoped<IRepositoryBase<ProfileUnlockEntity>, RepositoryBase<ProfileUnlockEntity>>();
            services.AddScoped<IRepositoryBase<ProfileViewEntity>, RepositoryBase<ProfileViewEntity>>();
            services.AddScoped<IRepositoryBase<PaymentAuditEntity>, RepositoryBase<PaymentAuditEntity>>();
            services.AddScoped<IRepositoryBase<PaymentWebhookEventEntity>, RepositoryBase<PaymentWebhookEventEntity>>();
            services.AddScoped<IRepositoryBase<DemandScoreEntity>, RepositoryBase<DemandScoreEntity>>();
            services.AddScoped<IRepositoryBase<DemandScoreHistoryEntity>, RepositoryBase<DemandScoreHistoryEntity>>();
            services.AddScoped<IRepositoryBase<HireRequestEntity>, RepositoryBase<HireRequestEntity>>();
            services.AddScoped<IRepositoryBase<HireContractEntity>, RepositoryBase<HireContractEntity>>();
            services.AddScoped<IRepositoryBase<HireStatusHistoryEntity>, RepositoryBase<HireStatusHistoryEntity>>();
            services.AddScoped<IRepositoryBase<HireCreditPoolEntity>, RepositoryBase<HireCreditPoolEntity>>();
            services.AddScoped<IRepositoryBase<HireCreditTransactionEntity>, RepositoryBase<HireCreditTransactionEntity>>();
            services.AddScoped<IRepositoryBase<NotificationEntity>, RepositoryBase<NotificationEntity>>();
        }
    }
}
