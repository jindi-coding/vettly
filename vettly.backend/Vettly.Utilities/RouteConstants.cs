// <copyright file="RouteConstants.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Utilities
{
    public static class RouteConstants
    {
        // VehicleController
        public const string VehicleControlerBase = ApiBase + "/vehicle";
        public const string AddVehicle = "add-vehicle";
        public const string EmployerVehicles = "employer-vehicles";
        public const string VehicleById = "{vehicleId:int}";

        // VehicleDocumentController
        public const string VehicleDocumentControllerBase = ApiBase + "/vehicle/{vehicleId:int}/documents";
        public const string VehicleDocumentById = "{documentId:int}";
        public const string VehicleDocumentContent = "{documentId:int}/content";
        public const string VehicleDocumentUploadUrl = "upload-url";
        public const string VehicleDocumentComplete = "{documentId:int}/complete";
        public const string VehicleDocumentDownloadUrl = "{documentId:int}/download-url";
        public const string VehicleReadiness = "{vehicleId:int}/readiness";

        // EmployerDocumentController
        public const string EmployerDocumentControllerBase = ApiBase + "/employers/documents";
        public const string EmployerDocumentById = "{documentId:int}";
        public const string EmployerDocumentContent = "{documentId:int}/content";
        public const string EmployerDocumentUploadUrl = "upload-url";
        public const string EmployerDocumentComplete = "{documentId:int}/complete";
        public const string EmployerDocumentDownloadUrl = "{documentId:int}/download-url";

        // AccountController
        public const string AccountControlerBase = ApiBase + "/account";
        public const string AddAccount = "add-account";
        public const string CreateProfile = "create-profile";

        // AuthController
        public const string AuthControlerBase = ApiBase + "/auth";
        public const string GoogleLogin = "google";
        public const string PasswordLogin = "login";
        public const string RegisterWorker = "register/worker";
        public const string RegisterIndividualEmployer = "register/individual-employer";
        public const string CurrentUser = "me";
        public const string RefreshToken = "refresh-token";
        public const string RevokeRefreshToken = "revoke-refresh-token";

        // LookupController
        public const string LookupControllerBase = ApiBase + "/lookups";
        public const string LookupCountries = "countries";
        public const string LookupDocumentRequirements = "document-requirements";
        public const string LookupOccupations = "occupations";
        public const string LookupProvinces = "provinces";
        public const string LookupVehicleManufacturers = "vehicle-manufacturers";
        public const string LookupVehicleModels = "vehicle-models";
        public const string LookupBudgetTypes = "budget-types";
        public const string LookupCapabilityFields = "capability-fields/{occupationId:int}";

        // WorkerController
        public const string WorkerControlerBase = ApiBase + "/workers";
        public const string WorkerProfile = "profile";
        public const string WorkerOccupations = "occupations";
        public const string WorkerAddress = "address";
        public const string WorkerRequiredInformation = "required-information";
        public const string WorkerOnboardingSubmit = "onboarding/submit";
        public const string WorkerOnboardingProgress = "onboarding/progress";
        public const string WorkerDemandScore = "demand-score";
        public const string WorkerDocuments = "documents";
        public const string WorkerDocumentUploadUrl = "documents/upload-url";
        public const string WorkerDocumentComplete = "documents/{documentId:int}/complete";
        public const string WorkerDocumentDownloadUrl = "documents/{documentId:int}/download-url";
        public const string WorkerDocumentById = "documents/{documentId:int}";

        // TechnicalCapabilityController
        public const string TechnicalCapabilityControllerBase = ApiBase + "/workers/me/capability";
        public const string TechnicalCapabilityBySlug = "{slug}";

        // WorkerCertificationsController
        public const string WorkerCertificationsControllerBase = ApiBase + "/workers/me/certifications";
        public const string WorkerCertificationById = "{certificationId:int}";
        public const string WorkerCertificationUploadUrl = "upload-url";
        public const string WorkerCertificationComplete = "{certificationId:int}/complete";
        public const string WorkerCertificationDownloadUrl = "{certificationId:int}/download-url";

        // OccupationRequirementsController
        public const string OccupationRequirementsControllerBase = ApiBase + "/occupation-requirements";
        public const string OccupationRequirementsByCategory = "category/{categoryId:int}";
        public const string OccupationRequirementsByOccupation = "occupation/{occupationId:int}";
        public const string OccupationRequirementsWorkerMe = "worker/me";

        // AdminCertificationController
        public const string AdminCertificationControllerBase = ApiBase + "/admin/certifications";
        public const string AdminCertificationPending = "pending";
        public const string AdminCertificationReview = "{certificationId:int}/review";

        // EmployerController
        public const string EmployerControlerBase = ApiBase + "/employers";
        public const string EmployerProfile = "profile";
        public const string EmployerCompanyProfile = "company-profile";
        public const string EmployerAccess = "access";
        public const string EmployerVisibleWorkers = "workers/visible";
        public const string EmployerWorkerSearch = "workers/search";
        public const string EmployerWorkerProfile = "workers/{workerProfileId:int}";
        public const string EmployerWorkerUnlock = "workers/{workerProfileId:int}/unlock";
        public const string EmployerWorkerHireRequests = "workers/{workerProfileId:int}/hire-requests";
        public const string EmployerWorkerCapability = "workers/{workerProfileId:int}/capability";
        public const string EmployerWorkerCertificationFile = "workers/{workerProfileId:int}/certifications/{certificationId:int}/file";
        public const string EmployerWorkerDocuments = "workers/{workerProfileId:int}/documents";
        public const string EmployerWorkerVerificationEvidence = "workers/{workerProfileId:int}/verification-evidence";

        // VerificationController
        public const string VerificationControlerBase = ApiBase + "/verification";
        public const string VerificationDocumentsQueue = "documents";
        public const string VerificationDocumentReview = "documents/{profileDocumentId:int}/review";
        public const string VerificationDocumentHistory = "documents/{profileDocumentId:int}/history";
        public const string VerificationReview = "{verificationId:int}/review";

        // AdminController
        public const string AdminControlerBase = ApiBase + "/admin";
        public const string AdminUsers = "users";
        public const string AdminPlatformUsers = "platform-users";
        public const string AdminUserById = "users/{adminAccessId:int}";
        public const string AdminUserRevoke = "users/{adminAccessId:int}/revoke";

        // PaymentController
        public const string PaymentControlerBase = ApiBase + "/payments";
        public const string PaymentProfileUnlock = "profile-unlocks";
        public const string PaymentProfileUnlockRetry = "profile-unlocks/{paymentReference}/retry";
        public const string PaymentVerification = "verification";
        public const string PaymentByReference = "{paymentReference}";
        public const string PaymentRetry = "{paymentReference}/retry";
        public const string PaymentRetryQueue = "retries";
        public const string PaymentWebhook = "webhooks/{provider}";
        public const string PaymentVerify = "{paymentReference}/verify";
        public const string PaymentDevVerify = "{paymentReference}/dev-verify";

        // SubscriptionController
        public const string SubscriptionControlerBase = ApiBase + "/subscriptions";
        public const string SubscriptionPayments = "payments";
        public const string SubscriptionPaymentRetry = "payments/{paymentReference}/retry";
        public const string SubscriptionChange = "change";

        // DemandScoreController
        public const string DemandScoreControlerBase = ApiBase + "/demand-scores";
        public const string DemandScoreRecalculate = "recalculate";
        public const string DemandScoreSearch = "search";
        public const string DemandScoreProfileRecalculate = "profiles/{profileId:int}/recalculate";
        public const string DemandScoreProfileOccupationRecalculate = "profile-occupations/{profileOccupationId:int}/recalculate";
        public const string DemandScoreProfileOccupationHistory = "profile-occupations/{profileOccupationId:int}/history";

        // HiringController
        public const string HiringControlerBase = ApiBase + "/hiring";
        public const string HiringEmployerRequests = "employer/requests";
        public const string HiringWorkerRequests = "worker/requests";
        public const string HiringAcceptRequest = "requests/{hireRequestId:int}/accept";
        public const string HiringRejectRequest = "requests/{hireRequestId:int}/reject";
        public const string HiringStart = "requests/{hireRequestId:int}/start";
        public const string HiringComplete = "requests/{hireRequestId:int}/complete";
        public const string HiringExpireRequests = "requests/expire";
        public const string HiringReviewCycles = "requests/{hireRequestId:int}/review-cycles";
        public const string HiringEmployerDrafts = "employer/drafts";
        public const string HiringEmployerDraftByWorker = "employer/drafts/{workerProfileId}";
        public const string HiringEmployerDraftDelete = "employer/drafts/{draftId}";

        // RatingController
        public const string RatingControllerBase = ApiBase + "/ratings";
        public const string RatingEligibility = "eligibility/{hireRequestId:int}";
        public const string RatingHireRequest = "hire-request/{hireRequestId:int}";
        public const string RatingWorker = "worker/{workerProfileId:int}";
        public const string RatingWorkerMe = "worker/me";
        public const string RatingEmployer = "employer/{employerProfileId:int}";
        public const string RatingEmployerMe = "employer/me";

        // ReputationController
        public const string ReputationControllerBase = ApiBase + "/reputation";
        public const string ReputationWorker = "worker/{workerProfileId:int}";
        public const string ReputationWorkerMe = "worker/me";
        public const string ReputationEmployer = "employer/{employerProfileId:int}";
        public const string ReputationEmployerMe = "employer/me";
        public const string ReputationRecalculateWorker = "worker/{workerProfileId:int}/recalculate";
        public const string ReputationRecalculateEmployer = "employer/{employerProfileId:int}/recalculate";

        // EmployerTrustScoreController
        public const string EmployerTrustControllerBase = ApiBase + "/employer-trust-scores";
        public const string EmployerTrustByProfile = "{employerProfileId:int}";
        public const string EmployerTrustRecalculate = "{employerProfileId:int}/recalculate";

        // ReviewDisputeController
        public const string ReviewDisputeControllerBase = ApiBase + "/review-disputes";
        public const string ReviewDisputeMy = "my";
        public const string ReviewDisputeAdminAll = "admin/all";
        public const string ReviewDisputeAdminResolve = "{disputeId:int}/resolve";

        // EngagementReviewCycleController (admin)
        public const string ReviewCycleAdminGenerate = ApiBase + "/admin/review-cycles/generate";

        // BillingController
        public const string BillingControllerBase = ApiBase + "/Billing";
        public const string BillingPlans = "plans";
        public const string BillingPlansEmployer = "plans/employer";
        public const string BillingPlansWorker = "plans/worker";
        public const string BillingPlansUnlockPackages = "plans/unlock-packages";
        public const string BillingPlansPremiumSupport = "plans/premium-support";

        // EmployerBillingController
        public const string EmployerBillingControllerBase = ApiBase + "/EmployerBilling";
        public const string EmployerBillingDashboard = "dashboard";
        public const string EmployerBillingSubscription = "subscription";
        public const string EmployerBillingSubscriptionRenew = "subscription/renew";
        public const string EmployerBillingUnlockCredits = "unlock-credits";
        public const string EmployerBillingHireCredits = "hire-credits";
        public const string EmployerBillingUnlockWorker = "unlock-worker";
        public const string EmployerBillingCanUnlock = "can-unlock/{workerProfileId:int}";
        public const string EmployerBillingCanUnlockDetails = "can-unlock-details/{workerProfileId:int}";
        public const string EmployerBillingSubscriptions = "subscriptions";
        public const string EmployerBillingUnlockHistory = "unlock-history";
        public const string EmployerBillingSubscriptionPendingPayment = "subscription/pending-payment";

        // WorkerBillingController
        public const string WorkerBillingControllerBase = ApiBase + "/WorkerBilling";
        public const string WorkerBillingDashboard = "dashboard";
        public const string WorkerBillingVerificationAccess = "verification-access";
        public const string WorkerBillingRenewAccess = "renew-access";
        public const string WorkerBillingAccessHistory = "access-history";
        public const string WorkerBillingHasActiveAccess = "has-active-access";
        public const string WorkerBillingVerificationPricing = "verification-pricing";

        // AdminWorkerController
        public const string AdminWorkerControllerBase = ApiBase + "/admin/workers";
        public const string AdminWorkerPendingApproval = "pending-approval";
        public const string AdminWorkerApprove = "{workerProfileId:int}/approve";

        // AdminBillingController
        public const string AdminBillingControllerBase = ApiBase + "/admin/billing";
        public const string AdminBillingDashboard = "dashboard";
        public const string AdminBillingPlans = "plans";
        public const string AdminBillingPlanById = "plans/{planId:int}";
        public const string AdminBillingPlanActivate = "plans/{planId:int}/activate";
        public const string AdminBillingPlanDeactivate = "plans/{planId:int}/deactivate";
        public const string AdminBillingEmployerSubscriptions = "subscriptions/employers";
        public const string AdminBillingWorkerAccess = "subscriptions/workers";

        // AdminEmailLogController
        public const string AdminEmailLogControllerBase = ApiBase + "/admin/email-logs";

        private const string ApiBase = "api/v1";
    }
}
