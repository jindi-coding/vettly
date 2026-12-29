// <copyright file="ServiceExtensions.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service.Extensions
{
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Vettly.Dto.Configuration;
    using Vettly.Enums;
    using Vettly.Interface.Services;
    using Vettly.Interface.Services.Verification;
    using Vettly.Service.DemandScoreRules;
    using Vettly.Service.Storage;

    /// <summary>
    /// Extension methods for registering all Vettly application services with the DI container.
    /// </summary>
    public static class ServiceExtensions
    {
        /// <summary>
        /// Registers all scoped services, payment providers, demand score rules, and background services.
        /// </summary>
        /// <param name="services">The service collection to add registrations to.</param>
        /// <returns>The same <see cref="IServiceCollection"/> for chaining.</returns>
        public static IServiceCollection AddCustomServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddStorageBackend(configuration);
            services.AddSingleton<IBlobStorageService, AzureBlobStorageService>();

            services.AddScoped<IVehicleService, VehicleService>();
            services.AddScoped<IGoogleAuthenticationService, GoogleAuthenticationService>();
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IAdminAccessService, AdminAccessService>();
            services.AddScoped<IWorkerProfileService, WorkerProfileService>();
            services.AddScoped<IWorkerOccupationService, WorkerOccupationService>();
            services.AddScoped<IWorkerWorkflowService, WorkerWorkflowService>();
            services.AddScoped<ISouthAfricanIdValidator, SouthAfricanIdValidator>();
            services.AddScoped<IDocumentStorageService, DocumentStorageService>();
            services.AddScoped<IVerificationWorkflowService, VerificationWorkflowService>();
            services.AddScoped<ITransactionalEmailService, TransactionalEmailService>();
            services.AddScoped<IWorkerVerificationService, WorkerVerificationService>();
            services.AddScoped<IVerificationDisclosureService, VerificationDisclosureService>();
            services.AddScoped<IVerificationAuditService, VerificationAuditService>();
            services.AddScoped<IVerificationConsentService, VerificationConsentService>();
            services.AddScoped<IVerificationService, VerificationService>();
            services.AddScoped<IVerificationCheckConfigurationService, VerificationCheckConfigurationService>();
            services.Configure<VerifyNowOptions>(configuration.GetSection("Values:VerifyNow"));
            services.AddHttpClient<VerifyNowClient>((serviceProvider, client) =>
            {
                var options = serviceProvider.GetRequiredService<Microsoft.Extensions.Options.IOptions<VerifyNowOptions>>().Value;
                var baseUrl = string.IsNullOrWhiteSpace(options.BaseUrl)
                    ? "https://www.verifynow.co.za/api/external"
                    : options.BaseUrl.TrimEnd('/');
                client.BaseAddress = new Uri($"{baseUrl}/");
                client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds <= 0 ? 60 : options.TimeoutSeconds);
            });
            services.AddScoped<IVerifyNowClient>(serviceProvider => serviceProvider.GetRequiredService<VerifyNowClient>());
            services.AddScoped<IVerificationProvider>(serviceProvider => serviceProvider.GetRequiredService<VerifyNowClient>());
            services.AddScoped<IWorkerIdentityVerificationService, WorkerIdentityVerificationService>();
            services.AddScoped<IVerifyNowVerificationService, VerifyNowVerificationService>();
            services.AddSingleton<IVerificationRetryScheduler, InProcessVerificationRetryScheduler>();
            services.AddScoped<IIdentityVerificationProvider, SmileIdIdentityVerificationProvider>();
            services.AddScoped<IAMLProvider, SmileIdIdentityVerificationProvider>();
            services.AddScoped<IEmployerService, EmployerService>();
            services.AddScoped<IEmployerProfileService, EmployerProfileService>();
            services.AddScoped<IWorkerSearchService, WorkerSearchService>();
            services.AddScoped<ILookupService, LookupService>();
            services.AddScoped<IPaymentProvider, PaystackPaymentProvider>();
            services.AddScoped<IPaymentProvider, ManualPaymentProvider>();
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped<ISubscriptionService, SubscriptionService>();
            services.AddScoped<IDemandScoreRule, ProfileCompletenessDemandScoreRule>();
            services.AddScoped<IDemandScoreRule, VerificationDemandScoreRule>();
            services.AddScoped<IDemandScoreRule, ExperienceDemandScoreRule>();
            services.AddScoped<IDemandScoreRule, ProfileViewsDemandScoreRule>();
            services.AddScoped<IDemandScoreRule, LocationDemandScoreRule>();
            services.AddScoped<IDemandScoreRule, ActiveRequestsDemandScoreRule>();
            services.AddScoped<IDemandScoreRule, ReputationDemandScoreRule>();
            services.AddScoped<IDemandScoreService, DemandScoreService>();
            services.AddHostedService<DemandScoreBackgroundService>();
            services.AddScoped<IHireWorkflowService, HireWorkflowService>();
            services.AddScoped<IHiringService, HiringService>();
            services.AddScoped<IHireRequestDraftService, HireRequestDraftService>();

            // Sprint 7 — Ratings & Reputation
            services.AddScoped<IRatingEligibilityService, RatingEligibilityService>();
            services.AddScoped<IReputationScoreService, ReputationScoreService>();
            services.AddScoped<IReputationService, ReputationService>();
            services.AddScoped<IEmployerTrustScoreService, EmployerTrustScoreService>();
            services.AddScoped<IRatingService, RatingService>();
            services.AddScoped<IReviewDisputeService, ReviewDisputeService>();
            services.AddScoped<IEngagementReviewCycleService, EngagementReviewCycleService>();

            // Phase 11 — Vehicle & Employer Documents
            services.AddScoped<IVehicleDocumentService, VehicleDocumentService>();
            services.AddScoped<IEmployerDocumentService, EmployerDocumentService>();
            services.AddScoped<IAdminEmployerDocumentService, AdminEmployerDocumentService>();

            // Phase 12 — Technical Capability & Certifications
            services.AddScoped<ITechnicalCapabilityService, TechnicalCapabilityService>();

            // Phase 13 — Occupation Requirements & Certification Types
            services.AddScoped<IWorkerReadinessService, WorkerReadinessService>();
            services.AddScoped<IOccupationRequirementService, OccupationRequirementService>();
            services.AddScoped<IAdminCertificationService, AdminCertificationService>();
            services.AddScoped<IAdminWorkerService, AdminWorkerService>();
            services.AddScoped<IBillingService, BillingService>();
            services.AddScoped<IEmployerBillingService, EmployerBillingService>();
            services.AddScoped<IWorkerBillingService, WorkerBillingService>();
            services.AddScoped<IBillingEntitlementService, BillingEntitlementService>();
            services.AddScoped<IAdminBillingService, AdminBillingService>();
            services.AddScoped<IAdminEmailLogService, AdminEmailLogService>();
            services.AddScoped<IBillingMaintenanceService, BillingMaintenanceService>();
            services.AddHostedService<BillingMaintenanceBackgroundService>();

            return services;
        }

        /// <summary>
        /// Registers the file blob store backend selected by <c>Values:Storage:Provider</c>:
        /// MinIO in production, database Base64 otherwise (the local/dev default).
        /// </summary>
        /// <param name="services">The service collection to add registrations to.</param>
        /// <param name="configuration">The application configuration.</param>
        private static void AddStorageBackend(this IServiceCollection services, IConfiguration configuration)
        {
            var storage = configuration.GetSection("Values:Storage").Get<StorageSettings>() ?? new StorageSettings();

            if (storage.Provider == StorageProvider.Minio)
            {
                services.AddSingleton<IFileBlobStore, MinioBlobStore>();
            }
            else
            {
                services.AddSingleton<IFileBlobStore, DatabaseBlobStore>();
            }
        }
    }
}
