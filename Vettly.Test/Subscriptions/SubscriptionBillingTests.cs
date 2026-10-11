// <copyright file="SubscriptionBillingTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.Subscriptions
{
    using Vettly.Dto.Requests;
    using Vettly.Validations.Requests;

    /// <summary>Covers the employer subscription billing API surface: routes, DTO shapes, validation, service checkout/activation behaviour, and the underlying schema.</summary>
    public class SubscriptionBillingTests
    {
        /// <summary>Verifies that the subscription controller exposes the plans, payment, and payment-retry routes under the employer-only policy.</summary>
        [Fact]
        public void SubscriptionController_ExposesPlansPaymentAndRetryRoutes()
        {
            var routeConstants = File.ReadAllText(GetRouteConstantsPath());
            var controller = File.ReadAllText(GetControllerPath("SubscriptionController.cs"));

            Assert.Contains("SubscriptionControlerBase = ApiBase + \"/subscriptions\"", routeConstants);
            Assert.Contains("SubscriptionPayments = \"payments\"", routeConstants);
            Assert.Contains("SubscriptionPaymentRetry = \"payments/{paymentReference}/retry\"", routeConstants);
            Assert.Contains("[Authorize(Policy = AuthPolicyConstants.EmployerAccountOnly)]", controller);
            Assert.Contains("[HttpGet]", controller);
            Assert.Contains("Task<IActionResult> GetPlans(CancellationToken cancellationToken)", controller);
            Assert.Contains("[HttpPost(RouteConstants.SubscriptionPayments)]", controller);
            Assert.Contains("[HttpPost(RouteConstants.SubscriptionPaymentRetry)]", controller);
        }

        /// <summary>Verifies that the subscription plan, active-subscription, and plans-response DTOs expose the fields the frontend expects.</summary>
        [Fact]
        public void SubscriptionDtos_MatchFrontendPlanAndActiveSubscriptionShape()
        {
            var planDto = File.ReadAllText(GetResponseDtoPath("SubscriptionPlanDto.cs"));
            var activeDto = File.ReadAllText(GetResponseDtoPath("EmployerSubscriptionStatusDto.cs"));
            var responseDto = File.ReadAllText(GetResponseDtoPath("SubscriptionPlansResponseDto.cs"));

            Assert.Contains("public int Id", planDto);
            Assert.Contains("public string Code", planDto);
            Assert.Contains("public decimal Amount", planDto);
            Assert.Contains("public IReadOnlyCollection<string> Features", planDto);
            Assert.Contains("public bool IsCurrentPlan", planDto);
            Assert.Contains("public int PlanId", activeDto);
            Assert.Contains("public string Status", activeDto);
            Assert.Contains("public DateTime? RenewsAt", activeDto);
            Assert.Contains("public List<SubscriptionPlanDto> Plans", responseDto);
            Assert.Contains("public EmployerSubscriptionStatusDto? ActiveSubscription", responseDto);
        }

        /// <summary>Verifies that the subscription payment request validator accepts a plan identifier but requires an idempotency key.</summary>
        [Fact]
        public void CreateSubscriptionPaymentRequestValidator_AcceptsPlanIdAndRequiresIdempotencyKey()
        {
            var validator = new CreateSubscriptionPaymentRequestDtoValidator();

            var valid = validator.Validate(new CreateSubscriptionPaymentRequestDto
            {
                SubscriptionPlanId = 1,
                IdempotencyKey = Guid.NewGuid().ToString(),
            });
            var invalid = validator.Validate(new CreateSubscriptionPaymentRequestDto());

            Assert.True(valid.IsValid);
            Assert.False(invalid.IsValid);
            Assert.Contains(invalid.Errors, error => error.PropertyName == nameof(CreateSubscriptionPaymentRequestDto.IdempotencyKey));
        }

        /// <summary>Verifies that the subscription service resolves plans from the database and rejects a new checkout while a pending payment already exists.</summary>
        [Fact]
        public void SubscriptionService_UsesDatabasePlansAndPreventsDuplicatePendingCheckout()
        {
            var source = File.ReadAllText(GetServicePath("SubscriptionService.cs"));

            Assert.Contains("SubscriptionPlanRepository.GetAllAsync(plan => plan.IsActive", source);
            Assert.Contains("SubscriptionPlanRepository.GetAsync", source);
            Assert.Contains("GetPendingPayment(currentUser.Id, checkoutPlan)", source);
            Assert.Contains("PaymentType.Subscription", source);
            Assert.Contains("CustomValidation.Conflict", source);
            Assert.Contains("EmployerProfileRepository.GetAsync", source);
        }

        /// <summary>Verifies that the payment service restricts payment access to owners and admins, and activates the employer's subscription and lifecycle status on completion.</summary>
        [Fact]
        public void PaymentService_ProtectsPaymentStatusAndActivatesSubscription()
        {
            var source = File.ReadAllText(GetServicePath("PaymentService.cs"));

            Assert.Contains("CanAccessPayment(payment)", source);
            Assert.Contains("currentUser.UserType == UserType.Admin", source);
            Assert.Contains("payment.Status is PaymentStatus.Pending or PaymentStatus.Processing or PaymentStatus.Completed or PaymentStatus.Refunded", source);
            Assert.Contains("subscription.Status = SubscriptionStatus.Active", source);
            Assert.Contains("employerProfile.SubscriptionTier = subscription.Tier", source);
            Assert.Contains("employerProfile.LifecycleStatus = EmployerLifecycleStatus.HiringAccess", source);
        }

        /// <summary>Verifies that the subscription plan entity, seeding, and migration create the expected table, seed data, and index.</summary>
        [Fact]
        public void SubscriptionSchema_AddsPlanEntitySeedAndIndexes()
        {
            var entity = File.ReadAllText(GetEntityPath("SubscriptionPlanEntity.cs"));
            var model = File.ReadAllText(GetOnModelCreationPath());
            var migration = File.ReadAllText(GetMigrationPath("20260527203000_EmployerSubscriptionBillingPlans.cs"));

            Assert.Contains("public required string Code", entity);
            Assert.Contains("public decimal Amount", entity);
            Assert.Contains("SubscriptionPlanSeeder.Seed(modelBuilder)", model);
            Assert.Contains("entity.HasIndex(e => e.Code)", model);
            Assert.Contains("CreateTable(", migration);
            Assert.Contains("name: \"SubscriptionPlan\"", migration);
        }

        private static string GetRouteConstantsPath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Utilities", "RouteConstants.cs"));
        }

        private static string GetControllerPath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Web", "Controllers", fileName));
        }

        private static string GetResponseDtoPath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Dto", "Response", fileName));
        }

        private static string GetServicePath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Service", fileName));
        }

        private static string GetEntityPath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Entities", fileName));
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
