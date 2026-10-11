// <copyright file="BillingTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.Billing;

/// <summary>Covers the overall billing feature: controller routes, entitlement-driven entities, manual-renewal service rules, schema, and dependency injection wiring.</summary>
public class BillingTests
{
    /// <summary>Verifies that the billing, employer billing, and worker billing controllers expose their plan, dashboard, and purchase routes under the correct policies.</summary>
    [Fact]
    public void BillingControllers_ExposePlanAndDashboardRoutes()
    {
        var billingController = File.ReadAllText(GetControllerPath("Billing", "BillingController.cs"));
        var employerController = File.ReadAllText(GetControllerPath("Billing", "EmployerBillingController.cs"));
        var workerController = File.ReadAllText(GetControllerPath("Billing", "WorkerBillingController.cs"));

        Assert.Contains("[HttpGet(RouteConstants.BillingPlans)]", billingController);
        Assert.Contains("[HttpGet(RouteConstants.BillingPlansEmployer)]", billingController);
        Assert.Contains("[HttpGet(RouteConstants.BillingPlansWorker)]", billingController);
        Assert.Contains("[Authorize(Policy = AuthPolicyConstants.EmployerAccountOnly)]", employerController);
        Assert.Contains("[Authorize(Policy = AuthPolicyConstants.WorkerOnly)]", workerController);
        Assert.Contains("[HttpGet(RouteConstants.EmployerBillingDashboard)]", employerController);
        Assert.Contains("[HttpPost(RouteConstants.EmployerBillingSubscription)]", employerController);
        Assert.Contains("[HttpPost(RouteConstants.EmployerBillingUnlockCredits)]", employerController);
        Assert.Contains("[HttpPost(RouteConstants.EmployerBillingUnlockWorker)]", employerController);
        Assert.Contains("[HttpPost(RouteConstants.WorkerBillingVerificationAccess)]", workerController);
        Assert.Contains("StatusCode(result.Validation.Code, result)", employerController);
    }

    /// <summary>Verifies that the billing plan, subscription, worker access, unlock credit, and entitlement entities expose the fields needed to drive entitlement-based access.</summary>
    [Fact]
    public void BillingEntities_DefineEntitlementDrivenPlansAndAccess()
    {
        var billingPlan = File.ReadAllText(GetEntityPath("BillingPlanEntity.cs"));
        var employerSubscription = File.ReadAllText(GetEntityPath("EmployerSubscriptionEntity.cs"));
        var workerAccess = File.ReadAllText(GetEntityPath("WorkerAccessEntity.cs"));
        var unlockCredit = File.ReadAllText(GetEntityPath("ProfileUnlockCreditEntity.cs"));
        var entitlement = File.ReadAllText(GetEntityPath("BillingEntitlementEntity.cs"));

        Assert.Contains("public required BillingPlanType PlanType", billingPlan);
        Assert.Contains("public int RemainingUnlockCredits", employerSubscription);
        Assert.Contains("public bool RenewalReminderSent", employerSubscription);
        Assert.Contains("public required DateTime AccessExpiryDate", workerAccess);
        Assert.Contains("RemainingCredits", unlockCredit);
        Assert.Contains("public required EntitlementStatus Status", entitlement);
    }

    /// <summary>Verifies that the billing services require manual renewal and payment for subscriptions and worker access, with no auto-renew logic present.</summary>
    [Fact]
    public void BillingServices_EnforceManualRenewalAndNoAutoRenew()
    {
        var employerService = File.ReadAllText(GetServicePath("EmployerBillingService.cs"));
        var workerService = File.ReadAllText(GetWorkerBillingServicePath());
        var billingService = File.ReadAllText(GetServicePath("BillingService.cs"));

        Assert.Contains("SubscriptionStatus.PendingPayment", employerService);
        Assert.Contains("PaymentType.UnlockCredits", employerService);
        Assert.Contains("EmployerSubscriptionId", employerService);
        Assert.Contains("BillingPlanType.WorkerVerification", workerService);
        Assert.Contains("EntitlementStatus.Pending", workerService);
        Assert.Contains("GetEmployerBillingDashboardAsync", billingService);
        Assert.Contains("GetWorkerBillingDashboardAsync", billingService);
        Assert.False(employerService.Contains("AutoRenew", StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Verifies that the billing entities are registered on the EF model and DbContext, seeded with plan data, and backed by a migration creating the expected tables.</summary>
    [Fact]
    public void BillingSchema_AddsPlanSeederIndexesAndMigration()
    {
        var model = File.ReadAllText(GetOnModelCreationPath());
        var context = File.ReadAllText(GetContextPath());
        var migration = File.ReadAllText(GetMigrationPath("20260531053625_Sprint3BillingMonetization.cs"));

        Assert.Contains("BillingPlanSeeder.Seed(modelBuilder)", model);
        Assert.Contains("modelBuilder.Entity<BillingPlanEntity>", model);
        Assert.Contains("modelBuilder.Entity<EmployerSubscriptionEntity>", model);
        Assert.Contains("modelBuilder.Entity<WorkerAccessEntity>", model);
        Assert.Contains("modelBuilder.Entity<ProfileUnlockCreditEntity>", model);
        Assert.Contains("DbSet<BillingPlanEntity> BillingPlans", context);
        Assert.Contains("DbSet<EmployerSubscriptionEntity> EmployerSubscriptions", context);
        Assert.Contains("DbSet<PaymentTransactionEntity> PaymentTransactions", context);
        Assert.Contains("CreateTable(", migration);
        Assert.Contains("name: \"BillingPlan\"", migration);
        Assert.Contains("EmployerSubscriptionId", migration);
        Assert.Contains("WorkerAccessId", migration);
    }

    /// <summary>Verifies that the billing repositories and services are registered in dependency injection.</summary>
    [Fact]
    public void BillingDi_RegistersRepositoriesAndServices()
    {
        var repositoryExtensions = File.ReadAllText(GetRepositoryExtensionsPath());
        var serviceExtensions = File.ReadAllText(GetServiceExtensionsPath());

        Assert.Contains("IBillingPlanRepository, BillingPlanRepository", repositoryExtensions);
        Assert.Contains("IEmployerSubscriptionRepository, EmployerSubscriptionRepository", repositoryExtensions);
        Assert.Contains("IWorkerAccessRepository, WorkerAccessRepository", repositoryExtensions);
        Assert.Contains("IProfileUnlockCreditRepository, ProfileUnlockCreditRepository", repositoryExtensions);
        Assert.Contains("IBillingEntitlementRepository, BillingEntitlementRepository", repositoryExtensions);
        Assert.Contains("IBillingService, BillingService", serviceExtensions);
        Assert.Contains("IEmployerBillingService, EmployerBillingService", serviceExtensions);
        Assert.Contains("IWorkerBillingService, WorkerBillingService", serviceExtensions);
        Assert.Contains("IBillingEntitlementService, BillingEntitlementService", serviceExtensions);
    }

    private static string GetControllerPath(string folder, string fileName)
    {
        return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Web", "Controllers", folder, fileName));
    }

    private static string GetEntityPath(string fileName)
    {
        return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Entities", fileName));
    }

    private static string GetServicePath(string fileName)
    {
        return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Service", fileName));
    }

    private static string GetWorkerBillingServicePath()
    {
        return GetServicePath("WorkerBillingService.cs");
    }

    private static string GetOnModelCreationPath()
    {
        return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Data", "Context", "OnModelCreation.cs"));
    }

    private static string GetContextPath()
    {
        return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Data", "Context", "VettlyContext.cs"));
    }

    private static string GetRepositoryExtensionsPath()
    {
        return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Repository", "Extensions", "RepositoryServiceExtensions.cs"));
    }

    private static string GetServiceExtensionsPath()
    {
        return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Service", "Extensions", "ServiceExtensions.cs"));
    }

    private static string GetMigrationPath(string fileName)
    {
        return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Data", "Migrations", fileName));
    }
}
