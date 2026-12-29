// <copyright file="IUnitOfWork.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Common
{
    using Vettly.Interface.Repositories;

    /// <summary>
    /// Coordinates repository instances and database transaction operations, providing commit and transactional
    /// execution helpers.
    /// </summary>
    /// <remarks>Implements IDisposable to allow releasing underlying resources (for example a DbContext).
    /// Commit returns the number of state entries written to the underlying store. ExecuteInTransactionAsync and its
    /// generic overload execute the provided delegate within a transaction, committing on success and rolling back on
    /// failure. CancellationToken parameters are observed. Implementations are not guaranteed to be thread‑safe; create
    /// a separate unit of work per logical operation.</remarks>
    public interface IUnitOfWork : IDisposable
    {
        /// <summary>
        /// Gets the repository for occupation entities.
        /// </summary>
        /// <remarks>Provides create, read, update, delete and query operations for occupation data.
        /// Implementations are typically resolved via dependency injection.</remarks>
        IOccupationRepository OccupationRepository { get; }

        /// <summary>
        /// Gets the repository used to store and retrieve attachments.
        /// </summary>
        IAttachmentsRepository AttachmentsRepository { get; }

        /// <summary>
        /// Gets the repository that manages profile occupation entities.
        /// </summary>
        IProfileOccupationRepository ProfileOccupationRepository { get; }

        /// <summary>
        /// Gets the vehicle repository.
        /// </summary>
        IVehicleRepository VehicleRepository { get; }

        /// <summary>
        /// Gets the repository that provides access to vehicle manufacturer data.
        /// </summary>
        IVehicleManufacturerRepository VehicleManufacturerRepository { get; }

        /// <summary>
        /// Gets the <see cref="ICountryRepository"/> used for country-related data operations.
        /// </summary>
        ICountryRepository CountryRepository { get; }

        IProvinceRepository ProvinceRepository { get; }

        /// <summary>
        /// Gets the repository for occupation document requirement entities.
        /// </summary>
        /// <remarks>Provides data access and persistence operations for occupation document requirement
        /// entities.</remarks>
        IOccupationDocumentRequirementRepository OccupationDocumentRequirementRepository { get; }

        /// <summary>
        /// Gets the repository for accessing and managing occupation pricing requirements.
        /// </summary>
        /// <remarks>Concrete lifetime and thread-safety depend on the implementation; typically provided
        /// via dependency injection.</remarks>
        IOccupationPricingRequirementRepository OccupationPricingRequirementRepository { get; }

        /// <summary>
        /// Gets the repository that provides access to profile documents.
        /// </summary>
        IProfileDocumentRepository ProfileDocumentRepository { get; }

        /// <summary>
        /// Gets the repository used to create, retrieve, and manage verification records.
        /// </summary>
        IVerificationRepository VerificationRepository { get; }

        IVerificationRequestRepository VerificationRequestRepository { get; }

        IVerificationCheckRepository VerificationCheckRepository { get; }

        IVerificationConsentRepository VerificationConsentRepository { get; }

        IVerificationAuditLogRepository VerificationAuditLogRepository { get; }

        IVerificationProviderLogRepository VerificationProviderLogRepository { get; }

        IManualVerificationReviewRepository ManualVerificationReviewRepository { get; }

        IVerificationDocumentRepository VerificationDocumentRepository { get; }

        /// <summary>
        /// Gets the repository used to persist verification moderation audit entries.
        /// </summary>
        IVerificationHistoryRepository VerificationHistoryRepository { get; }

        /// <summary>
        /// Gets the repository used to persist document review actions.
        /// </summary>
        IDocumentReviewRepository DocumentReviewRepository { get; }

        /// <summary>
        /// Gets the repository for vehicle model data.
        /// </summary>
        /// <remarks>Implementations should return a non-null repository instance; thread-safety depends
        /// on the implementation.</remarks>
        IVehicleModelRepository VehicleModelRepository { get; }

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        IApplicationUserRepository ApplicationUserRepository { get; }

        /// <summary>
        /// Gets the repository for worker profiles.
        /// </summary>
        IWorkerProfileRepository ProfileRepository { get; }

        /// <summary>
        /// Gets the repository for employer company profiles.
        /// </summary>
        IEmployerProfileRepository EmployerProfileRepository { get; }

        /// <summary>
        /// Gets the repository for refresh tokens.
        /// </summary>
        IRefreshTokenRepository RefreshTokenRepository { get; }

        /// <summary>
        /// Gets the repository for worker addresses.
        /// </summary>
        IAddressRepository AddressRepository { get; }

        IPaymentRepository PaymentRepository { get; }

        ISubscriptionRepository SubscriptionRepository { get; }

        ISubscriptionPlanRepository SubscriptionPlanRepository { get; }

        IProfileUnlockRepository ProfileUnlockRepository { get; }

        IProfileViewRepository ProfileViewRepository { get; }

        IPaymentAuditRepository PaymentAuditRepository { get; }

        IPaymentWebhookEventRepository PaymentWebhookEventRepository { get; }

        IDemandScoreRepository DemandScoreRepository { get; }

        IDemandScoreHistoryRepository DemandScoreHistoryRepository { get; }

        IHireRequestRepository HireRequestRepository { get; }

        IHireContractRepository HireContractRepository { get; }

        IHireStatusHistoryRepository HireStatusHistoryRepository { get; }

        INotificationRepository NotificationRepository { get; }

        IAdminAccessRepository AdminAccessRepository { get; }

        IAdminAuditLogRepository AdminAuditLogRepository { get; }

        IAdminProfileRepository AdminProfileRepository { get; }

        IBillingPlanRepository BillingPlanRepository { get; }

        IEmployerSubscriptionRepository EmployerSubscriptionRepository { get; }

        IWorkerAccessRepository WorkerAccessRepository { get; }

        IProfileUnlockCreditRepository ProfileUnlockCreditRepository { get; }

        IProfileUnlockTransactionRepository ProfileUnlockTransactionRepository { get; }

        IHireCreditPoolRepository HireCreditPoolRepository { get; }

        IHireCreditTransactionRepository HireCreditTransactionRepository { get; }

        IBillingEntitlementRepository BillingEntitlementRepository { get; }

        IRatingRepository RatingRepository { get; }

        IReviewRepository ReviewRepository { get; }

        IRatingCriteriaScoreRepository RatingCriteriaScoreRepository { get; }

        IReputationProfileRepository ReputationProfileRepository { get; }

        IReputationSnapshotRepository ReputationSnapshotRepository { get; }

        IReviewDisputeRepository ReviewDisputeRepository { get; }

        IEngagementReviewCycleRepository EngagementReviewCycleRepository { get; }

        IEmployerTrustScoreRepository EmployerTrustScoreRepository { get; }

        IHireRequestDraftRepository HireRequestDraftRepository { get; }

        IHireOccupationRequirementsRepository HireOccupationRequirementsRepository { get; }

        /// <summary>
        /// Gets the repository for vehicle document entities.
        /// </summary>
        IVehicleDocumentRepository VehicleDocumentRepository { get; }

        /// <summary>
        /// Gets the repository for employer document entities.
        /// </summary>
        IEmployerDocumentRepository EmployerDocumentRepository { get; }

        // Phase 12 — Technical Capability & Certifications

        /// <summary>
        /// Gets the repository for worker technical capability profile entities.
        /// </summary>
        IWorkerCapabilityRepository WorkerCapabilityRepository { get; }

        /// <summary>
        /// Gets the repository for worker certification document entities.
        /// </summary>
        IWorkerCertificationRepository WorkerCertificationRepository { get; }

        // Phase 13 — Occupation Requirements & Certification Types

        /// <summary>
        /// Gets the repository for occupation verification requirement definitions.
        /// </summary>
        IOccupationVerificationRequirementRepository OccupationVerificationRequirements { get; }

        // Sprint 4 — Verification Check Pricing

        /// <summary>
        /// Gets the repository for occupation-level automated check configurations and their per-check fees.
        /// </summary>
        IOccupationVerificationCheckConfigRepository OccupationVerificationCheckConfigs { get; }

        /// <summary>
        /// Gets the repository for certification type definitions.
        /// </summary>
        ICertificationTypeRepository CertificationTypes { get; }

        /// <summary>
        /// Gets the repository for occupation capability field definitions.
        /// </summary>
        IOccupationCapabilityFieldRepository OccupationCapabilityFields { get; }

        /// <summary>
        /// Gets the repository for certification verification audit records.
        /// </summary>
        ICertificationVerificationRepository CertificationVerifications { get; }

        IBudgetTypeLookupRepository BudgetTypeLookupRepository { get; }

        /// <summary>
        /// Gets the repository for transactional email send log entries.
        /// </summary>
        IEmailLogRepository EmailLogRepository { get; }

        /// <summary>
        /// Commits pending changes and persists them to the underlying store.
        /// </summary>
        /// <remarks>May throw OperationCanceledException if cancellation is requested.</remarks>
        /// <param name="cancellationToken">Cancellation token to observe while waiting for the commit to complete.</param>
        /// <returns>A task whose result is the number of affected records.</returns>
        Task<int> Commit(CancellationToken cancellationToken = default);

        /// <summary>
        /// Execute the specified asynchronous delegate within a transaction scope, committing on success and rolling
        /// back on failure.
        /// </summary>
        /// <remarks>Exceptions thrown by the delegate are propagated after the transaction has been
        /// rolled back. Implementations may create or join a transaction scope.</remarks>
        /// <param name="action">The asynchronous delegate to execute inside the transaction.</param>
        /// <param name="cancellationToken">Token to observe for cancellation; if canceled the transaction is rolled back and the operation aborts.</param>
        /// <returns>A Task that completes when the delegate has finished and the transaction has been committed or rolled back.</returns>
        Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken cancellationToken = default);

        /// <summary>
        /// Execute the specified asynchronous action within a transaction scope, committing on success and rolling back
        /// on failure.
        /// </summary>
        /// <remarks>Exceptions thrown by the action cause the transaction to be rolled back. Transaction
        /// semantics such as isolation level and ambient propagation depend on the implementation.</remarks>
        /// <typeparam name="TResult">The result type produced by the action.</typeparam>
        /// <param name="action">An asynchronous function that produces the result and is executed inside the transaction.</param>
        /// <param name="cancellationToken">A token to observe for cancellation while executing the action and managing the transaction.</param>
        /// <returns>A task that completes with the action's result after the transaction has been committed.</returns>
        Task<TResult> ExecuteInTransactionAsync<TResult>(Func<Task<TResult>> action, CancellationToken cancellationToken = default);
    }
}
