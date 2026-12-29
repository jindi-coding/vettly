// <copyright file="UnitOfWork.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Repository.Common
{
    using Microsoft.EntityFrameworkCore;
    using Vettly.Data.Context;
    using Vettly.Interface.Common;
    using Vettly.Interface.Repositories;

    /// <summary>
    /// Coordinates multiple repository operations within a single database transaction and
    /// exposes all application repositories as properties.
    /// </summary>
    internal class UnitOfWork : IUnitOfWork
    {
        private readonly VettlyContext context;

        /// <summary>
        /// Initializes a new instance of <see cref="UnitOfWork"/> by accepting all repository
        /// dependencies and the shared <see cref="VettlyContext"/>.
        /// </summary>
        /// <param name="context">The EF Core database context shared by all repositories.</param>
        /// <param name="occupationRepository">Repository for occupation entities.</param>
        /// <param name="attachmentsRepository">Repository for file attachment entities.</param>
        /// <param name="profileOccupationRepository">Repository for worker profile occupation links.</param>
        /// <param name="countryRepository">Repository for country reference data.</param>
        /// <param name="provinceRepository">Repository for province reference data.</param>
        /// <param name="occupationDocumentRequirementRepository">Repository for occupation document requirements.</param>
        /// <param name="occupationPricingRequirementRepository">Repository for occupation pricing requirements.</param>
        /// <param name="profileDocumentRepository">Repository for worker profile documents.</param>
        /// <param name="verificationRepository">Repository for verification records.</param>
        /// <param name="verificationHistoryRepository">Repository for verification history records.</param>
        /// <param name="documentReviewRepository">Repository for document review records.</param>
        /// <param name="applicationUserRepository">Repository for application user accounts.</param>
        /// <param name="vehicleRepository">Repository for vehicle entities.</param>
        /// <param name="vehicleModelRepository">Repository for vehicle model reference data.</param>
        /// <param name="vehicleManufacturerRepository">Repository for vehicle manufacturer reference data.</param>
        /// <param name="profileRepository">Repository for worker profiles.</param>
        /// <param name="employerProfileRepository">Repository for employer profiles.</param>
        /// <param name="refreshTokenRepository">Repository for refresh tokens.</param>
        /// <param name="addressRepository">Repository for address entities.</param>
        /// <param name="paymentRepository">Repository for payment records.</param>
        /// <param name="subscriptionRepository">Repository for subscription records.</param>
        /// <param name="subscriptionPlanRepository">Repository for subscription plan definitions.</param>
        /// <param name="profileUnlockRepository">Repository for profile unlock records.</param>
        /// <param name="profileViewRepository">Repository for profile view tracking records.</param>
        /// <param name="paymentAuditRepository">Repository for payment audit entries.</param>
        /// <param name="paymentWebhookEventRepository">Repository for payment webhook events.</param>
        /// <param name="demandScoreRepository">Repository for worker demand scores.</param>
        /// <param name="demandScoreHistoryRepository">Repository for demand score history.</param>
        /// <param name="hireRequestRepository">Repository for hire request records.</param>
        /// <param name="hireContractRepository">Repository for hire contract records.</param>
        /// <param name="hireStatusHistoryRepository">Repository for hire status history.</param>
        /// <param name="notificationRepository">Repository for notification entities.</param>
        /// <param name="adminAccessRepository">Repository for admin access records.</param>
        /// <param name="adminAuditLogRepository">Repository for admin audit log entries.</param>
        /// <param name="adminProfileRepository">Repository for admin profile entities.</param>
        /// <param name="billingPlanRepository">Repository for billing plan definitions.</param>
        /// <param name="employerSubscriptionRepository">Repository for employer subscription records.</param>
        /// <param name="workerAccessRepository">Repository for worker access entitlements.</param>
        /// <param name="profileUnlockCreditRepository">Repository for profile unlock credit pools.</param>
        /// <param name="profileUnlockTransactionRepository">Repository for profile unlock transactions.</param>
        /// <param name="hireCreditPoolRepository">Repository for hire credit pools.</param>
        /// <param name="hireCreditTransactionRepository">Repository for hire credit transactions.</param>
        /// <param name="billingEntitlementRepository">Repository for billing entitlement records.</param>
        /// <param name="ratingRepository">Repository for worker rating records.</param>
        /// <param name="reviewRepository">Repository for engagement review records.</param>
        /// <param name="ratingCriteriaScoreRepository">Repository for individual rating criteria scores.</param>
        /// <param name="reputationProfileRepository">Repository for worker reputation profiles.</param>
        /// <param name="reputationSnapshotRepository">Repository for reputation snapshot history.</param>
        /// <param name="reviewDisputeRepository">Repository for review dispute records.</param>
        /// <param name="engagementReviewCycleRepository">Repository for engagement review cycle records.</param>
        /// <param name="employerTrustScoreRepository">Repository for employer trust score records.</param>
        /// <param name="hireRequestDraftRepository">Repository for hire request draft entities.</param>
        /// <param name="hireOccupationRequirementsRepository">Repository for hire occupation requirement records.</param>
        /// <param name="vehicleDocumentRepository">Repository for vehicle document entities.</param>
        /// <param name="employerDocumentRepository">Repository for employer document entities.</param>
        /// <param name="workerCapabilityRepository">Repository for worker capability profiles.</param>
        /// <param name="workerCertificationRepository">Repository for worker certification records.</param>
        /// <param name="occupationVerificationRequirements">Repository for occupation verification requirements.</param>
        /// <param name="certificationTypes">Repository for certification type definitions.</param>
        /// <param name="certificationVerifications">Repository for certification verification records.</param>
        /// <param name="occupationVerificationCheckConfigs">Repository for occupation verification check configurations.</param>
        /// <param name="occupationCapabilityFields">Repository for occupation capability field definitions.</param>
        /// <param name="budgetTypeLookupRepository">Repository for budget type lookup data.</param>
        /// <param name="emailLogRepository">Repository for transactional email send log entries.</param>
        public UnitOfWork(
            VettlyContext context,
            IOccupationRepository occupationRepository,
            IAttachmentsRepository attachmentsRepository,
            IProfileOccupationRepository profileOccupationRepository,
            ICountryRepository countryRepository,
            IProvinceRepository provinceRepository,
            IOccupationDocumentRequirementRepository occupationDocumentRequirementRepository,
            IOccupationPricingRequirementRepository occupationPricingRequirementRepository,
            IProfileDocumentRepository profileDocumentRepository,
            IVerificationRepository verificationRepository,
            IVerificationRequestRepository verificationRequestRepository,
            IVerificationCheckRepository verificationCheckRepository,
            IVerificationConsentRepository verificationConsentRepository,
            IVerificationAuditLogRepository verificationAuditLogRepository,
            IVerificationProviderLogRepository verificationProviderLogRepository,
            IManualVerificationReviewRepository manualVerificationReviewRepository,
            IVerificationDocumentRepository verificationDocumentRepository,
            IVerificationHistoryRepository verificationHistoryRepository,
            IDocumentReviewRepository documentReviewRepository,
            IApplicationUserRepository applicationUserRepository,
            IVehicleRepository vehicleRepository,
            IVehicleModelRepository vehicleModelRepository,
            IVehicleManufacturerRepository vehicleManufacturerRepository,
            IWorkerProfileRepository profileRepository,
            IEmployerProfileRepository employerProfileRepository,
            IRefreshTokenRepository refreshTokenRepository,
            IAddressRepository addressRepository,
            IPaymentRepository paymentRepository,
            ISubscriptionRepository subscriptionRepository,
            ISubscriptionPlanRepository subscriptionPlanRepository,
            IProfileUnlockRepository profileUnlockRepository,
            IProfileViewRepository profileViewRepository,
            IPaymentAuditRepository paymentAuditRepository,
            IPaymentWebhookEventRepository paymentWebhookEventRepository,
            IDemandScoreRepository demandScoreRepository,
            IDemandScoreHistoryRepository demandScoreHistoryRepository,
            IHireRequestRepository hireRequestRepository,
            IHireContractRepository hireContractRepository,
            IHireStatusHistoryRepository hireStatusHistoryRepository,
            INotificationRepository notificationRepository,
            IAdminAccessRepository adminAccessRepository,
            IAdminAuditLogRepository adminAuditLogRepository,
            IAdminProfileRepository adminProfileRepository,
            IBillingPlanRepository billingPlanRepository,
            IEmployerSubscriptionRepository employerSubscriptionRepository,
            IWorkerAccessRepository workerAccessRepository,
            IProfileUnlockCreditRepository profileUnlockCreditRepository,
            IProfileUnlockTransactionRepository profileUnlockTransactionRepository,
            IHireCreditPoolRepository hireCreditPoolRepository,
            IHireCreditTransactionRepository hireCreditTransactionRepository,
            IBillingEntitlementRepository billingEntitlementRepository,
            IRatingRepository ratingRepository,
            IReviewRepository reviewRepository,
            IRatingCriteriaScoreRepository ratingCriteriaScoreRepository,
            IReputationProfileRepository reputationProfileRepository,
            IReputationSnapshotRepository reputationSnapshotRepository,
            IReviewDisputeRepository reviewDisputeRepository,
            IEngagementReviewCycleRepository engagementReviewCycleRepository,
            IEmployerTrustScoreRepository employerTrustScoreRepository,
            IHireRequestDraftRepository hireRequestDraftRepository,
            IHireOccupationRequirementsRepository hireOccupationRequirementsRepository,
            IVehicleDocumentRepository vehicleDocumentRepository,
            IEmployerDocumentRepository employerDocumentRepository,
            IWorkerCapabilityRepository workerCapabilityRepository,
            IWorkerCertificationRepository workerCertificationRepository,
            IOccupationVerificationRequirementRepository occupationVerificationRequirements,
            ICertificationTypeRepository certificationTypes,
            ICertificationVerificationRepository certificationVerifications,
            IOccupationVerificationCheckConfigRepository occupationVerificationCheckConfigs,
            IOccupationCapabilityFieldRepository occupationCapabilityFields,
            IBudgetTypeLookupRepository budgetTypeLookupRepository,
            IEmailLogRepository emailLogRepository)
        {
            this.context = context;
            this.OccupationRepository = occupationRepository;
            this.AttachmentsRepository = attachmentsRepository;
            this.ProfileOccupationRepository = profileOccupationRepository;
            this.CountryRepository = countryRepository;
            this.ProvinceRepository = provinceRepository;
            this.OccupationDocumentRequirementRepository = occupationDocumentRequirementRepository;
            this.OccupationPricingRequirementRepository = occupationPricingRequirementRepository;
            this.ProfileDocumentRepository = profileDocumentRepository;
            this.VerificationRepository = verificationRepository;
            this.VerificationRequestRepository = verificationRequestRepository;
            this.VerificationCheckRepository = verificationCheckRepository;
            this.VerificationConsentRepository = verificationConsentRepository;
            this.VerificationAuditLogRepository = verificationAuditLogRepository;
            this.VerificationProviderLogRepository = verificationProviderLogRepository;
            this.ManualVerificationReviewRepository = manualVerificationReviewRepository;
            this.VerificationDocumentRepository = verificationDocumentRepository;
            this.VerificationHistoryRepository = verificationHistoryRepository;
            this.DocumentReviewRepository = documentReviewRepository;
            this.ApplicationUserRepository = applicationUserRepository;
            this.VehicleRepository = vehicleRepository;
            this.VehicleModelRepository = vehicleModelRepository;
            this.VehicleManufacturerRepository = vehicleManufacturerRepository;
            this.ProfileRepository = profileRepository;
            this.EmployerProfileRepository = employerProfileRepository;
            this.RefreshTokenRepository = refreshTokenRepository;
            this.AddressRepository = addressRepository;
            this.PaymentRepository = paymentRepository;
            this.SubscriptionRepository = subscriptionRepository;
            this.SubscriptionPlanRepository = subscriptionPlanRepository;
            this.ProfileUnlockRepository = profileUnlockRepository;
            this.ProfileViewRepository = profileViewRepository;
            this.PaymentAuditRepository = paymentAuditRepository;
            this.PaymentWebhookEventRepository = paymentWebhookEventRepository;
            this.DemandScoreRepository = demandScoreRepository;
            this.DemandScoreHistoryRepository = demandScoreHistoryRepository;
            this.HireRequestRepository = hireRequestRepository;
            this.HireContractRepository = hireContractRepository;
            this.HireStatusHistoryRepository = hireStatusHistoryRepository;
            this.NotificationRepository = notificationRepository;
            this.AdminAccessRepository = adminAccessRepository;
            this.AdminAuditLogRepository = adminAuditLogRepository;
            this.AdminProfileRepository = adminProfileRepository;
            this.BillingPlanRepository = billingPlanRepository;
            this.EmployerSubscriptionRepository = employerSubscriptionRepository;
            this.WorkerAccessRepository = workerAccessRepository;
            this.ProfileUnlockCreditRepository = profileUnlockCreditRepository;
            this.ProfileUnlockTransactionRepository = profileUnlockTransactionRepository;
            this.HireCreditPoolRepository = hireCreditPoolRepository;
            this.HireCreditTransactionRepository = hireCreditTransactionRepository;
            this.BillingEntitlementRepository = billingEntitlementRepository;
            this.RatingRepository = ratingRepository;
            this.ReviewRepository = reviewRepository;
            this.RatingCriteriaScoreRepository = ratingCriteriaScoreRepository;
            this.ReputationProfileRepository = reputationProfileRepository;
            this.ReputationSnapshotRepository = reputationSnapshotRepository;
            this.ReviewDisputeRepository = reviewDisputeRepository;
            this.EngagementReviewCycleRepository = engagementReviewCycleRepository;
            this.EmployerTrustScoreRepository = employerTrustScoreRepository;
            this.HireRequestDraftRepository = hireRequestDraftRepository;
            this.HireOccupationRequirementsRepository = hireOccupationRequirementsRepository;
            this.VehicleDocumentRepository = vehicleDocumentRepository;
            this.EmployerDocumentRepository = employerDocumentRepository;
            this.WorkerCapabilityRepository = workerCapabilityRepository;
            this.WorkerCertificationRepository = workerCertificationRepository;
            this.OccupationVerificationRequirements = occupationVerificationRequirements;
            this.CertificationTypes = certificationTypes;
            this.CertificationVerifications = certificationVerifications;
            this.OccupationVerificationCheckConfigs = occupationVerificationCheckConfigs;
            this.OccupationCapabilityFields = occupationCapabilityFields;
            this.BudgetTypeLookupRepository = budgetTypeLookupRepository;
            this.EmailLogRepository = emailLogRepository;
        }

        /// <summary>Gets the occupation repository.</summary>
        public IOccupationRepository OccupationRepository { get; }

        /// <summary>Gets the attachments repository.</summary>
        public IAttachmentsRepository AttachmentsRepository { get; }

        /// <summary>Gets the profile occupation repository.</summary>
        public IProfileOccupationRepository ProfileOccupationRepository { get; }

        /// <summary>Gets the vehicle repository.</summary>
        public IVehicleRepository VehicleRepository { get; }

        /// <summary>Gets the vehicle manufacturer repository.</summary>
        public IVehicleManufacturerRepository VehicleManufacturerRepository { get; }

        /// <summary>Gets the country repository.</summary>
        public ICountryRepository CountryRepository { get; }

        /// <summary>Gets the province repository.</summary>
        public IProvinceRepository ProvinceRepository { get; }

        /// <summary>Gets the occupation document requirement repository.</summary>
        public IOccupationDocumentRequirementRepository OccupationDocumentRequirementRepository { get; }

        /// <summary>Gets the occupation pricing requirement repository.</summary>
        public IOccupationPricingRequirementRepository OccupationPricingRequirementRepository { get; }

        /// <summary>Gets the profile document repository.</summary>
        public IProfileDocumentRepository ProfileDocumentRepository { get; }

        /// <summary>Gets the verification repository.</summary>
        public IVerificationRepository VerificationRepository { get; }

        public IVerificationRequestRepository VerificationRequestRepository { get; }

        public IVerificationCheckRepository VerificationCheckRepository { get; }

        public IVerificationConsentRepository VerificationConsentRepository { get; }

        public IVerificationAuditLogRepository VerificationAuditLogRepository { get; }

        public IVerificationProviderLogRepository VerificationProviderLogRepository { get; }

        public IManualVerificationReviewRepository ManualVerificationReviewRepository { get; }

        public IVerificationDocumentRepository VerificationDocumentRepository { get; }

        /// <summary>Gets the verification history repository.</summary>
        public IVerificationHistoryRepository VerificationHistoryRepository { get; }

        /// <summary>Gets the document review repository.</summary>
        public IDocumentReviewRepository DocumentReviewRepository { get; }

        /// <summary>Gets the vehicle model repository.</summary>
        public IVehicleModelRepository VehicleModelRepository { get; }

        /// <summary>Gets the application user repository.</summary>
        public IApplicationUserRepository ApplicationUserRepository { get; }

        /// <summary>Gets the worker profile repository.</summary>
        public IWorkerProfileRepository ProfileRepository { get; }

        /// <summary>Gets the employer profile repository.</summary>
        public IEmployerProfileRepository EmployerProfileRepository { get; }

        /// <summary>Gets the refresh token repository.</summary>
        public IRefreshTokenRepository RefreshTokenRepository { get; }

        /// <summary>Gets the address repository.</summary>
        public IAddressRepository AddressRepository { get; }

        /// <summary>Gets the payment repository.</summary>
        public IPaymentRepository PaymentRepository { get; }

        /// <summary>Gets the subscription repository.</summary>
        public ISubscriptionRepository SubscriptionRepository { get; }

        /// <summary>Gets the subscription plan repository.</summary>
        public ISubscriptionPlanRepository SubscriptionPlanRepository { get; }

        /// <summary>Gets the profile unlock repository.</summary>
        public IProfileUnlockRepository ProfileUnlockRepository { get; }

        /// <summary>Gets the profile view repository.</summary>
        public IProfileViewRepository ProfileViewRepository { get; }

        /// <summary>Gets the payment audit repository.</summary>
        public IPaymentAuditRepository PaymentAuditRepository { get; }

        /// <summary>Gets the payment webhook event repository.</summary>
        public IPaymentWebhookEventRepository PaymentWebhookEventRepository { get; }

        /// <summary>Gets the demand score repository.</summary>
        public IDemandScoreRepository DemandScoreRepository { get; }

        /// <summary>Gets the demand score history repository.</summary>
        public IDemandScoreHistoryRepository DemandScoreHistoryRepository { get; }

        /// <summary>Gets the hire request repository.</summary>
        public IHireRequestRepository HireRequestRepository { get; }

        /// <summary>Gets the hire contract repository.</summary>
        public IHireContractRepository HireContractRepository { get; }

        /// <summary>Gets the hire status history repository.</summary>
        public IHireStatusHistoryRepository HireStatusHistoryRepository { get; }

        /// <summary>Gets the notification repository.</summary>
        public INotificationRepository NotificationRepository { get; }

        /// <summary>Gets the admin access repository.</summary>
        public IAdminAccessRepository AdminAccessRepository { get; }

        /// <summary>Gets the admin audit log repository.</summary>
        public IAdminAuditLogRepository AdminAuditLogRepository { get; }

        /// <summary>Gets the admin profile repository.</summary>
        public IAdminProfileRepository AdminProfileRepository { get; }

        /// <summary>Gets the rating repository.</summary>
        public IRatingRepository RatingRepository { get; }

        /// <summary>Gets the review repository.</summary>
        public IReviewRepository ReviewRepository { get; }

        /// <summary>Gets the rating criteria score repository.</summary>
        public IRatingCriteriaScoreRepository RatingCriteriaScoreRepository { get; }

        /// <summary>Gets the reputation profile repository.</summary>
        public IReputationProfileRepository ReputationProfileRepository { get; }

        /// <summary>Gets the reputation snapshot repository.</summary>
        public IReputationSnapshotRepository ReputationSnapshotRepository { get; }

        /// <summary>Gets the review dispute repository.</summary>
        public IReviewDisputeRepository ReviewDisputeRepository { get; }

        /// <summary>Gets the engagement review cycle repository.</summary>
        public IEngagementReviewCycleRepository EngagementReviewCycleRepository { get; }

        /// <summary>Gets the employer trust score repository.</summary>
        public IEmployerTrustScoreRepository EmployerTrustScoreRepository { get; }

        /// <summary>Gets the hire request draft repository.</summary>
        public IHireRequestDraftRepository HireRequestDraftRepository { get; }

        /// <summary>Gets the hire occupation requirements repository.</summary>
        public IHireOccupationRequirementsRepository HireOccupationRequirementsRepository { get; }

        /// <summary>Gets the vehicle document repository.</summary>
        public IVehicleDocumentRepository VehicleDocumentRepository { get; }

        /// <summary>Gets the employer document repository.</summary>
        public IEmployerDocumentRepository EmployerDocumentRepository { get; }

        /// <summary>Gets the worker capability repository.</summary>
        public IWorkerCapabilityRepository WorkerCapabilityRepository { get; }

        /// <summary>Gets the worker certification repository.</summary>
        public IWorkerCertificationRepository WorkerCertificationRepository { get; }

        /// <summary>Gets the occupation verification requirements repository.</summary>
        public IOccupationVerificationRequirementRepository OccupationVerificationRequirements { get; }

        /// <summary>Gets the certification type repository.</summary>
        public ICertificationTypeRepository CertificationTypes { get; }

        /// <summary>Gets the certification verification repository.</summary>
        public ICertificationVerificationRepository CertificationVerifications { get; }

        /// <summary>Gets the occupation verification check configuration repository.</summary>
        public IOccupationVerificationCheckConfigRepository OccupationVerificationCheckConfigs { get; }

        /// <summary>Gets the occupation capability field repository.</summary>
        public IOccupationCapabilityFieldRepository OccupationCapabilityFields { get; }

        /// <summary>Gets the billing plan repository.</summary>
        public IBillingPlanRepository BillingPlanRepository { get; }

        /// <summary>Gets the employer subscription repository.</summary>
        public IEmployerSubscriptionRepository EmployerSubscriptionRepository { get; }

        /// <summary>Gets the worker access repository.</summary>
        public IWorkerAccessRepository WorkerAccessRepository { get; }

        /// <summary>Gets the profile unlock credit repository.</summary>
        public IProfileUnlockCreditRepository ProfileUnlockCreditRepository { get; }

        /// <summary>Gets the profile unlock transaction repository.</summary>
        public IProfileUnlockTransactionRepository ProfileUnlockTransactionRepository { get; }

        /// <summary>Gets the hire credit pool repository.</summary>
        public IHireCreditPoolRepository HireCreditPoolRepository { get; }

        /// <summary>Gets the hire credit transaction repository.</summary>
        public IHireCreditTransactionRepository HireCreditTransactionRepository { get; }

        /// <summary>Gets the billing entitlement repository.</summary>
        public IBillingEntitlementRepository BillingEntitlementRepository { get; }

        /// <summary>Gets the budget type lookup repository.</summary>
        public IBudgetTypeLookupRepository BudgetTypeLookupRepository { get; }

        /// <summary>Gets the email log repository.</summary>
        public IEmailLogRepository EmailLogRepository { get; }

        /// <summary>
        /// Persists all pending changes tracked by the current <see cref="VettlyContext"/> to the database.
        /// </summary>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>The number of state entries written to the database.</returns>
        public async Task<int> Commit(CancellationToken cancellationToken = default)
        {
            return await this.context.SaveChangesAsync(cancellationToken);
        }

        /// <summary>
        /// Executes the specified <paramref name="action"/> inside a database transaction, committing
        /// on success and rolling back on failure. Uses the EF Core execution strategy to handle
        /// transient failures.
        /// </summary>
        /// <param name="action">The async work to perform within the transaction.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        public async Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken cancellationToken = default)
        {
            var strategy = this.context.Database.CreateExecutionStrategy();

            await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await this.context.Database.BeginTransactionAsync(cancellationToken);
                await action();
                await this.Commit(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
            });
        }

        /// <summary>
        /// Executes the specified <paramref name="action"/> inside a database transaction, committing
        /// on success and rolling back on failure, and returns the result produced by the action.
        /// Uses the EF Core execution strategy to handle transient failures.
        /// </summary>
        /// <typeparam name="TResult">The type of value returned by the action.</typeparam>
        /// <param name="action">The async work to perform within the transaction.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>The value returned by <paramref name="action"/>.</returns>
        public async Task<TResult> ExecuteInTransactionAsync<TResult>(Func<Task<TResult>> action, CancellationToken cancellationToken = default)
        {
            var strategy = this.context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await this.context.Database.BeginTransactionAsync(cancellationToken);
                var result = await action();
                await this.Commit(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
                return result;
            });
        }

        /// <summary>
        /// Releases the underlying <see cref="VettlyContext"/> and its associated resources.
        /// </summary>
        public void Dispose()
        {
            this.context.Dispose();
        }
    }
}
