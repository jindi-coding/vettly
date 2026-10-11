// <copyright file="VettlyContext.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Data.Context
{
    using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore;
    using Vettly.Data.Context.Extension;
    using Vettly.Entities;
    using Vettly.Entities.Account;
    using Vettly.Entities.Common;

    public sealed class VettlyContext(DbContextOptions<VettlyContext> options) : IdentityDbContext<ApplicationUserEntity>(options)
    {
        public DbSet<AttachmentsEntity> Attachments { get; set; }

        public DbSet<CountryEntity> Countries { get; set; }

        public DbSet<OccupationDocumentRequirementEntity> OccupationDocumentRequirements { get; set; }

        public DbSet<OccupationEntity> Occupations { get; set; }

        public DbSet<OccupationPricingEntity> OccupationPricings { get; set; }

        public DbSet<ProfileDocumentEntity> ProfileDocuments { get; set; }

        public DbSet<WorkerProfileEntity> WorkerProfiles { get; set; }

        public DbSet<AdminProfileEntity> AdminProfiles { get; set; }

        public DbSet<EmployerProfileEntity> EmployerProfiles { get; set; }

        public DbSet<ProfileOccupationEntity> ProfileOccupations { get; set; }

        public DbSet<VehicleEntity> Vehicles { get; set; }

        public DbSet<VehicleManufacturerEntity> VehicleManufacturers { get; set; }

        public DbSet<BodyTypeEntity> BodyTypes { get; set; }

        public DbSet<VehicleModelBodyTypeEntity> VehicleModelBodyTypes { get; set; }

        public DbSet<VerificationEntity> Verifications { get; set; }

        public DbSet<VerificationRequestEntity> VerificationRequests { get; set; }

        public DbSet<VerificationCheckEntity> VerificationChecks { get; set; }

        public DbSet<VerificationConsentEntity> VerificationConsents { get; set; }

        public DbSet<VerificationAuditLogEntity> VerificationAuditLogs { get; set; }

        public DbSet<VerificationProviderLogEntity> VerificationProviderLogs { get; set; }

        public DbSet<VerificationCheckConfigurationEntity> VerificationCheckConfigurations { get; set; }

        public DbSet<VerificationDisclosureEntity> VerificationDisclosures { get; set; }

        public DbSet<SensitiveDataAccessLogEntity> SensitiveDataAccessLogs { get; set; }

        public DbSet<ManualVerificationReviewEntity> ManualVerificationReviews { get; set; }

        public DbSet<VerificationDocumentEntity> VerificationDocuments { get; set; }

        public DbSet<VerificationHistoryEntity> VerificationHistory { get; set; }

        public DbSet<DocumentReviewEntity> DocumentReviews { get; set; }

        public DbSet<VehicleModelEntity> VehicleModels { get; set; }

        public DbSet<ProvinceEntity> Provinces { get; set; }

        public DbSet<OccupationCategoryEntity> OccupationCategories { get; set; }

        public DbSet<AddressEntity> Addresses { get; set; }

        public DbSet<DemandScoreEntity> DemandScores { get; set; }

        public DbSet<DemandScoreHistoryEntity> DemandScoreHistory { get; set; }

        public DbSet<ProfileViewEntity> ProfileViews { get; set; }

        public DbSet<ProfileUnlockEntity> ProfileUnlocks { get; set; }

        public DbSet<SubscriptionEntity> Subscriptions { get; set; }

        public DbSet<SubscriptionPlanEntity> SubscriptionPlans { get; set; }

        public DbSet<PaymentEntity> Payments { get; set; }

        public DbSet<PaymentAuditEntity> PaymentAudits { get; set; }

        public DbSet<PaymentWebhookEventEntity> PaymentWebhookEvents { get; set; }

        public DbSet<NotificationEntity> Notifications { get; set; }

        public DbSet<HireRequestEntity> HireRequests { get; set; }

        public DbSet<HireContractEntity> HireContracts { get; set; }

        public DbSet<HireStatusHistoryEntity> HireStatusHistory { get; set; }

        public DbSet<RefreshTokenEntity> RefreshTokens { get; set; }

        public DbSet<AdminAccessEntity> AdminAccess { get; set; }

        public DbSet<AdminAuditLogEntity> AdminAuditLogs { get; set; }

        public DbSet<EmailLogEntity> EmailLogs { get; set; }

        public DbSet<BillingPlanEntity> BillingPlans { get; set; }

        public DbSet<EmployerSubscriptionEntity> EmployerSubscriptions { get; set; }

        public DbSet<WorkerAccessEntity> WorkerAccesses { get; set; }

        public DbSet<ProfileUnlockCreditEntity> ProfileUnlockCredits { get; set; }

        public DbSet<ProfileUnlockTransactionEntity> ProfileUnlockTransactions { get; set; }

        public DbSet<HireCreditPoolEntity> HireCreditPools { get; set; }

        public DbSet<HireCreditTransactionEntity> HireCreditTransactions { get; set; }

        public DbSet<BillingEntitlementEntity> BillingEntitlements { get; set; }

        public DbSet<PaymentTransactionEntity> PaymentTransactions { get; set; }

        // Sprint 7 — Ratings & Reputation
        public DbSet<RatingEntity> Ratings { get; set; }

        public DbSet<ReviewEntity> Reviews { get; set; }

        public DbSet<RatingCriteriaScoreEntity> RatingCriteriaScores { get; set; }

        public DbSet<ReputationProfileEntity> ReputationProfiles { get; set; }

        public DbSet<ReputationSnapshotEntity> ReputationSnapshots { get; set; }

        public DbSet<ReviewDisputeEntity> ReviewDisputes { get; set; }

        public DbSet<EngagementReviewCycleEntity> EngagementReviewCycles { get; set; }

        public DbSet<EmployerTrustScoreEntity> EmployerTrustScores { get; set; }

        // Phase 10 — Hire Request Drafts & Occupation Requirements
        public DbSet<HireRequestDraftEntity> HireRequestDrafts { get; set; }

        public DbSet<HireOccupationRequirementsEntity> HireOccupationRequirements { get; set; }

        // Phase 11 — Vehicle & Employer Documents
        public DbSet<VehicleDocumentEntity> VehicleDocuments { get; set; }

        public DbSet<EmployerDocumentEntity> EmployerDocuments { get; set; }

        // Phase 12 — Technical Capability & Certifications
        public DbSet<WorkerCapabilityProfileEntity> WorkerCapabilityProfiles { get; set; }

        public DbSet<WorkerCertificationEntity> WorkerCertifications { get; set; }

        // Phase 13 — Occupation Requirements & Certification Types
        public DbSet<OccupationVerificationRequirementEntity> OccupationVerificationRequirements { get; set; }

        public DbSet<CertificationTypeEntity> CertificationTypes { get; set; }

        public DbSet<CertificationVerificationEntity> CertificationVerifications { get; set; }

        // Phase 14 — Occupation Capability Fields
        public DbSet<OccupationCapabilityFieldEntity> OccupationCapabilityFields { get; set; }

        public DbSet<BudgetTypeLookupEntity> BudgetTypeLookups { get; set; }

        /// <summary>
        /// Seeds runtime data that depends on FK lookups and cannot use ModelBuilder.HasData.
        /// Called once at application startup after the database is migrated.
        /// </summary>
        public static async Task SeedAsync(VettlyContext context)
        {
            await OccupationSeeder.SeedAsync(context);
            await CertificationTypeSeeder.SeedAsync(context);
            await OccupationRequirementSeeder.SeedAsync(context);
            await OccupationCapabilityFieldSeeder.SeedAsync(context);
            await OccupationDescriptionSeeder.SeedAsync(context);
            await OccupationPricingSeeder.SeedAsync(context);
            await VerificationCheckConfigurationSeeder.SeedAsync(context);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entity in this.ChangeTracker.Entries<BaseEntity>())
            {
                switch (entity.State)
                {
                    case EntityState.Added:
                        entity.Entity.CreatedDate = DateTime.UtcNow;
                        entity.Entity.IsActive = true;
                        break;
                    case EntityState.Modified:
                        entity.Entity.UpdatedDate = DateTime.UtcNow;
                        entity.Property(x => x.CreatedDate).IsModified = false;
                        entity.Property(x => x.CreatedUser).IsModified = false;
                        break;
                    case EntityState.Detached:
                        break;
                    case EntityState.Unchanged:
                        break;
                    case EntityState.Deleted:
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            OnModelCreation.OnModelCreating(modelBuilder);
        }
    }
}
