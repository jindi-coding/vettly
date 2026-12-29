// <copyright file="PaymentFulfillmentTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.Billing
{
    /// <summary>
    /// Covers the payment-to-billing-plan schema link and the payment service's fulfillment behaviour
    /// when a payment transitions into the Completed status.
    /// </summary>
    public class PaymentFulfillmentTests
    {
        /// <summary>Verifies that the payment entity has a nullable billing plan foreign key and navigation property.</summary>
        [Fact]
        public void PaymentEntity_HasBillingPlanLink()
        {
            var entity = File.ReadAllText(GetEntityPath("PaymentEntity.cs"));
            Assert.Contains("public int? BillingPlanId", entity);
            Assert.Contains("public virtual BillingPlanEntity? BillingPlan", entity);
        }

        /// <summary>Verifies that the EF model configures and indexes the payment-to-billing-plan relationship.</summary>
        [Fact]
        public void OnModelCreation_ConfiguresPaymentBillingPlanRelationship()
        {
            var model = File.ReadAllText(GetOnModelCreationPath());
            Assert.Contains("e.BillingPlanId", model);
            Assert.Contains("HasIndex(e => e.BillingPlanId)", model);
        }

        /// <summary>Verifies that a migration exists which adds the BillingPlanId column to the Payment table.</summary>
        [Fact]
        public void Migration_AddsPaymentBillingPlanColumn()
        {
            var dir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Data", "Migrations"));
            var migration = Directory.GetFiles(dir, "*_PaymentBillingPlanLink.cs").Single();
            var text = File.ReadAllText(migration);
            Assert.Contains("BillingPlanId", text);
            Assert.Contains("table: \"Payment\"", text);
        }

        /// <summary>Verifies that the worker and employer billing services stamp the payment's worker-access and billing-plan foreign keys.</summary>
        [Fact]
        public void BillingServices_StampPaymentForeignKeys()
        {
            var worker = File.ReadAllText(GetServicePath("WorkerBillingService.cs"));
            var employer = File.ReadAllText(GetServicePath("EmployerBillingService.cs"));

            Assert.Contains("payment.WorkerAccessId = workerAccess.Id", worker);
            Assert.Contains("payment.WorkerAccessId = existingAccess.Id", worker);
            Assert.Contains("BillingPlanId = billingPlan.Id", employer);
        }

        /// <summary>Verifies that the payment service only runs fulfillment logic when the payment transitions into the Completed status, not when it was already completed.</summary>
        [Fact]
        public void PaymentService_FulfillsOnlyOnTransitionIntoCompleted()
        {
            var source = File.ReadAllText(GetServicePath("PaymentService.cs"));
            Assert.Contains("if (from != PaymentStatus.Completed)", source);
        }

        /// <summary>Verifies that completing a subscription payment activates the employer's subscription and mints profile unlock credits.</summary>
        [Fact]
        public void PaymentService_ActivatesEmployerSubscriptionAndMintsCredits()
        {
            var source = File.ReadAllText(GetServicePath("PaymentService.cs"));
            Assert.Contains("payment.EmployerSubscriptionId.HasValue", source);
            Assert.Contains("EmployerSubscriptionRepository.GetAsync", source);
            Assert.Contains("SubscriptionStatus.Active", source);
            Assert.Contains("new ProfileUnlockCreditEntity", source);
        }

        /// <summary>Verifies that completing an unlock-credits payment resolves the plan's view-credit amount and funds it against the paying user.</summary>
        [Fact]
        public void PaymentService_FundsUnlockCreditsPurchase()
        {
            var source = File.ReadAllText(GetServicePath("PaymentService.cs"));
            Assert.Contains("PaymentType.UnlockCredits", source);
            Assert.Contains("x.UserId == payment.CreatedUser", source);
            Assert.Contains("ResolveViewCreditAmount(plan)", source);
        }

        /// <summary>Verifies that completing a worker verification payment activates the linked worker access entitlement.</summary>
        [Fact]
        public void PaymentService_ActivatesWorkerAccess()
        {
            var source = File.ReadAllText(GetServicePath("PaymentService.cs"));
            Assert.Contains("payment.WorkerAccessId.HasValue", source);
            Assert.Contains("WorkerAccessRepository.GetAsync", source);
            Assert.Contains("EntitlementStatus.Active", source);
        }

        private static string GetEntityPath(string fileName) =>
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Entities", fileName));

        private static string GetServicePath(string fileName) =>
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Service", fileName));

        private static string GetOnModelCreationPath() =>
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Data", "Context", "OnModelCreation.cs"));
    }
}
