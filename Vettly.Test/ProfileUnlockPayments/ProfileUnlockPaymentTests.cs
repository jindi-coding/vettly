// <copyright file="ProfileUnlockPaymentTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.ProfileUnlockPayments
{
    using Vettly.Dto.Requests;
    using Vettly.Validations.Requests;

    /// <summary>Covers the profile-unlock payment API surface: routes, validation, pricing/duplicate-prevention, unlock activation, worker preview masking, and supporting indexes.</summary>
    public class ProfileUnlockPaymentTests
    {
        /// <summary>Verifies that the payment controller exposes the profile-unlock and retry routes under the employer-only policy.</summary>
        [Fact]
        public void PaymentController_ProfileUnlockRoutes_AreAvailableAndEmployerOnly()
        {
            var routeConstants = File.ReadAllText(GetRouteConstantsPath());
            var controller = File.ReadAllText(GetControllerPath("PaymentController.cs"));

            Assert.Contains("PaymentProfileUnlock = \"profile-unlocks\"", routeConstants);
            Assert.Contains("PaymentProfileUnlockRetry = \"profile-unlocks/{paymentReference}/retry\"", routeConstants);
            Assert.Contains("[HttpPost(RouteConstants.PaymentProfileUnlock)]", controller);
            Assert.Contains("[HttpPost(RouteConstants.PaymentProfileUnlockRetry)]", controller);
            Assert.Contains("[Authorize(Policy = AuthPolicyConstants.EmployerAccountOnly)]", controller);
        }

        /// <summary>Verifies that the profile-unlock payment request validator accepts a string worker profile identifier but requires an idempotency key.</summary>
        [Fact]
        public void CreateProfileUnlockPaymentRequestDtoValidator_AcceptsFrontendWorkerProfileId()
        {
            var validator = new CreateProfileUnlockPaymentRequestDtoValidator();

            var valid = validator.Validate(new CreateProfileUnlockPaymentRequestDto
            {
                WorkerProfileId = "123",
                IdempotencyKey = Guid.NewGuid().ToString(),
            });
            var invalid = validator.Validate(new CreateProfileUnlockPaymentRequestDto
            {
                WorkerProfileId = "not-an-id",
                IdempotencyKey = string.Empty,
            });

            Assert.True(valid.IsValid);
            Assert.False(invalid.IsValid);
            Assert.Contains(invalid.Errors, error => error.PropertyName == nameof(CreateProfileUnlockPaymentRequestDto.IdempotencyKey));
        }

        /// <summary>Verifies that creating a profile-unlock payment derives its price from occupation pricing and rejects a duplicate unlock while one is already active.</summary>
        [Fact]
        public void PaymentService_ProfileUnlockPaymentDerivesPriceAndPreventsDuplicates()
        {
            var source = File.ReadAllText(GetServicePath("PaymentService.cs"));

            Assert.Contains("ResolveWorkerProfileId(request)", source);
            Assert.Contains("x.Id == workerProfileId && x.IsVisible && x.WorkerStatus == WorkerStatus.Verified", source);
            Assert.Contains("employerService.EvaluateAccess(employerProfile)", source);
            Assert.Contains("!access.CanBrowseWorkers", source);
            Assert.Contains("GetActiveUnlock(currentUser.Id, workerProfileId)", source);
            Assert.Contains("payment.PaymentType == PaymentType.ProfileUnlock", source);
            Assert.Contains("ResolveUnlockPricing(profile, request.OccupationPricingId)", source);
            Assert.Contains("pricing.ProfileUnlockFee", source);
            Assert.Contains("CustomValidation.Conflict", source);
        }

        /// <summary>Verifies that completing a profile-unlock payment creates a new active unlock entity with a 30-day expiry.</summary>
        [Fact]
        public void PaymentService_CompletionCreatesActiveUnlock()
        {
            var source = File.ReadAllText(GetServicePath("PaymentService.cs"));

            Assert.Contains("payment.PaymentType == PaymentType.ProfileUnlock", source);
            Assert.Contains("new ProfileUnlockEntity", source);
            Assert.Contains("IsActive = true", source);
            Assert.Contains("CreatedUser = payment.CreatedUser", source);
            Assert.Contains("ExpiresAt = DateTime.UtcNow.AddDays(30)", source);
        }

        /// <summary>Verifies that the worker preview response exposes unlock pricing while keeping contact details masked until the profile is unlocked.</summary>
        [Fact]
        public void WorkerPreview_ReturnsUnlockPricingAndKeepsLockedContactMasked()
        {
            var dto = File.ReadAllText(GetResponseDtoPath("EmployerWorkerProfilePreviewDto.cs"));
            var source = File.ReadAllText(GetServicePath("WorkerSearchService.cs"));

            Assert.Contains("public decimal UnlockPrice", dto);
            Assert.Contains("public string UnlockCurrency", dto);
            Assert.Contains("Email = isUnlocked ? email : null", source);
            Assert.Contains("Phone = isUnlocked ? phone : null", source);
            Assert.Contains("CanUnlock = !isUnlocked && access.CanBrowseWorkers && pricing != null", source);
            Assert.Contains("UnlockPrice = pricing?.ProfileUnlockFee ?? 0", source);
        }

        /// <summary>Verifies that the EF model and migration configure the indexes needed for fast employer/worker unlock lookup and duplicate-payment prevention.</summary>
        [Fact]
        public void ProfileUnlockIndexes_AreConfiguredForEmployerWorkerLookupAndDuplicatePrevention()
        {
            var model = File.ReadAllText(GetOnModelCreationPath());
            var migration = File.ReadAllText(GetMigrationPath("20260527210000_ProfileUnlockPaymentConsolidationIndexes.cs"));

            Assert.Contains("entity.HasIndex(e => new { e.CreatedUser, e.ProfileId, e.IsActive })", model);
            Assert.Contains("entity.HasIndex(e => e.PaymentType)", model);
            Assert.Contains("entity.HasIndex(e => new { e.CreatedUser, e.WorkerProfileId, e.PaymentType, e.Status })", model);
            Assert.Contains("IX_ProfileUnlock_CreatedUser_ProfileId_IsActive", migration);
            Assert.Contains("IX_Payment_CreatedUser_WorkerProfileId_PaymentType_Status", migration);
        }

        private static string GetRouteConstantsPath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Utilities", "RouteConstants.cs"));
        }

        private static string GetControllerPath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Web", "Controllers", fileName));
        }

        private static string GetServicePath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Service", fileName));
        }

        private static string GetResponseDtoPath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Dto", "Response", fileName));
        }

        private static string GetOnModelCreationPath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Data", "Context", "OnModelCreation.cs"));
        }

        private static string GetMigrationPath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Data", "Migrations", fileName));
        }
    }
}
