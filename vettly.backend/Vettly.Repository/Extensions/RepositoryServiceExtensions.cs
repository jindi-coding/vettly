// <copyright file="RepositoryServiceExtensions.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository.Extensions
{
    using Microsoft.Extensions.DependencyInjection;
    using Vettly.Interface.Common;
    using Vettly.Interface.Repositories;
    using Vettly.Repository.Common;

    /// <summary>
    /// Provides an extension method that registers all concrete repository implementations and
    /// the <see cref="Vettly.Interface.Common.IUnitOfWork"/> with the DI container.
    /// </summary>
    public static class RepositoryServiceExtensions
    {
        /// <summary>
        /// Registers every application repository as a scoped service, mapping each interface to
        /// its concrete implementation, and also registers <see cref="Vettly.Interface.Common.IUnitOfWork"/>.
        /// </summary>
        /// <param name="services">The <see cref="IServiceCollection"/> to add the registrations to.</param>
        /// <returns>The same <paramref name="services"/> instance so calls can be chained.</returns>
        public static IServiceCollection AddCustomRepositories(this IServiceCollection services)
        {
            services.AddScoped<IOccupationRepository, OccupationRepository>();
            services.AddScoped<IAttachmentsRepository, AttachmentsRepository>();
            services.AddScoped<IProfileOccupationRepository, ProfileOccupationRepository>();
            services.AddScoped<IVehicleRepository, VehicleRepository>();
            services.AddScoped<IVehicleManufacturerRepository, VehicleManufacturerRepository>();
            services.AddScoped<IProvinceRepository, ProvinceRepository>();
            services.AddScoped<ICountryRepository, CountryRepository>();
            services.AddScoped<IOccupationDocumentRequirementRepository, OccupationDocumentRequirementRepository>();
            services.AddScoped<IOccupationPricingRequirementRepository, OccupationPricingRequirementRepository>();
            services.AddScoped<IProfileDocumentRepository, ProfileDocumentRepository>();
            services.AddScoped<IVerificationRepository, VerificationRepository>();
            services.AddScoped<IVerificationRequestRepository, VerificationRequestRepository>();
            services.AddScoped<IVerificationCheckRepository, VerificationCheckRepository>();
            services.AddScoped<IVerificationConsentRepository, VerificationConsentRepository>();
            services.AddScoped<IVerificationAuditLogRepository, VerificationAuditLogRepository>();
            services.AddScoped<IVerificationProviderLogRepository, VerificationProviderLogRepository>();
            services.AddScoped<IVerificationCheckConfigurationRepository, VerificationCheckConfigurationRepository>();
            services.AddScoped<IManualVerificationReviewRepository, ManualVerificationReviewRepository>();
            services.AddScoped<IVerificationDocumentRepository, VerificationDocumentRepository>();
            services.AddScoped<IVerificationHistoryRepository, VerificationHistoryRepository>();
            services.AddScoped<IDocumentReviewRepository, DocumentReviewRepository>();
            services.AddScoped<IVehicleModelRepository, VehicleModelRepository>();
            services.AddScoped<IApplicationUserRepository, ApplicationUserRepository>();
            services.AddScoped<IWorkerProfileRepository, WorkerProfileRepository>();
            services.AddScoped<IEmployerProfileRepository, EmployerProfileRepository>();
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
            services.AddScoped<IAddressRepository, AddressRepository>();
            services.AddScoped<IPaymentRepository, PaymentRepository>();
            services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
            services.AddScoped<ISubscriptionPlanRepository, SubscriptionPlanRepository>();
            services.AddScoped<IProfileUnlockRepository, ProfileUnlockRepository>();
            services.AddScoped<IProfileViewRepository, ProfileViewRepository>();
            services.AddScoped<IPaymentAuditRepository, PaymentAuditRepository>();
            services.AddScoped<IPaymentWebhookEventRepository, PaymentWebhookEventRepository>();
            services.AddScoped<IDemandScoreRepository, DemandScoreRepository>();
            services.AddScoped<IDemandScoreHistoryRepository, DemandScoreHistoryRepository>();
            services.AddScoped<IHireRequestRepository, HireRequestRepository>();
            services.AddScoped<IHireContractRepository, HireContractRepository>();
            services.AddScoped<IHireStatusHistoryRepository, HireStatusHistoryRepository>();
            services.AddScoped<INotificationRepository, NotificationRepository>();
            services.AddScoped<IAdminAccessRepository, AdminAccessRepository>();
            services.AddScoped<IAdminAuditLogRepository, AdminAuditLogRepository>();
            services.AddScoped<IAdminProfileRepository, AdminProfileRepository>();
            services.AddScoped<IBillingPlanRepository, BillingPlanRepository>();
            services.AddScoped<IEmployerSubscriptionRepository, EmployerSubscriptionRepository>();
            services.AddScoped<IWorkerAccessRepository, WorkerAccessRepository>();
            services.AddScoped<IProfileUnlockCreditRepository, ProfileUnlockCreditRepository>();
            services.AddScoped<IProfileUnlockTransactionRepository, ProfileUnlockTransactionRepository>();
            services.AddScoped<IHireCreditPoolRepository, HireCreditPoolRepository>();
            services.AddScoped<IHireCreditTransactionRepository, HireCreditTransactionRepository>();
            services.AddScoped<IBillingEntitlementRepository, BillingEntitlementRepository>();

            // Sprint 7 — Ratings & Reputation
            services.AddScoped<IRatingRepository, RatingRepository>();
            services.AddScoped<IReviewRepository, ReviewRepository>();
            services.AddScoped<IRatingCriteriaScoreRepository, RatingCriteriaScoreRepository>();
            services.AddScoped<IReputationProfileRepository, ReputationProfileRepository>();
            services.AddScoped<IReputationSnapshotRepository, ReputationSnapshotRepository>();
            services.AddScoped<IReviewDisputeRepository, ReviewDisputeRepository>();
            services.AddScoped<IEngagementReviewCycleRepository, EngagementReviewCycleRepository>();
            services.AddScoped<IEmployerTrustScoreRepository, EmployerTrustScoreRepository>();

            // Phase 10 — Hire Request Drafts & Occupation Requirements
            services.AddScoped<IHireRequestDraftRepository, HireRequestDraftRepository>();
            services.AddScoped<IHireOccupationRequirementsRepository, HireOccupationRequirementsRepository>();

            // Phase 11 — Vehicle & Employer Documents
            services.AddScoped<IVehicleDocumentRepository, VehicleDocumentRepository>();
            services.AddScoped<IEmployerDocumentRepository, EmployerDocumentRepository>();

            // Phase 12 — Technical Capability & Certifications
            services.AddScoped<IWorkerCapabilityRepository, WorkerCapabilityRepository>();
            services.AddScoped<IWorkerCertificationRepository, WorkerCertificationRepository>();

            // Phase 13 — Occupation Requirements & Certification Types
            services.AddScoped<IOccupationVerificationRequirementRepository, OccupationVerificationRequirementRepository>();
            services.AddScoped<ICertificationTypeRepository, CertificationTypeRepository>();
            services.AddScoped<ICertificationVerificationRepository, CertificationVerificationRepository>();

            // Sprint 4 — Verification Check Pricing
            services.AddScoped<IOccupationVerificationCheckConfigRepository, OccupationVerificationCheckConfigRepository>();

            // Phase 14 — Occupation Capability Fields
            services.AddScoped<IOccupationCapabilityFieldRepository, OccupationCapabilityFieldRepository>();

            services.AddScoped<IBudgetTypeLookupRepository, BudgetTypeLookupRepository>();
            services.AddScoped<IEmailLogRepository, EmailLogRepository>();

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            return services;
        }
    }
}
