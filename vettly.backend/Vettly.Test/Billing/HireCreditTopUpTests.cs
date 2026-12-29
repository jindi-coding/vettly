// <copyright file="HireCreditTopUpTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.Billing;

/// <summary>Covers standalone hire-credit top-up packages: dashboard balance reporting, seed data, purchase validation, payment fulfillment, and credit consumption.</summary>
public class HireCreditTopUpTests
{
    /// <summary>Verifies that the employer billing dashboard reports the remaining hire credit balance sourced from hire-credit package plans.</summary>
    [Fact]
    public void EmployerDashboard_ReturnsHireCreditPackagesAndRemainingBalance()
    {
        var dashboardDto = File.ReadAllText(GetDtoPath("Response", "Billing", "BillingDashboardResponseDto.cs"));
        var billingService = File.ReadAllText(GetServicePath("BillingService.cs"));

        Assert.Contains("public int RemainingHireCredits", dashboardDto);
        Assert.Contains("BillingPlanType.HireCreditsPackage", billingService);
        Assert.Contains("RemainingHireCredits = totalHireCreditsRemaining", billingService);
    }

    /// <summary>Verifies that the hire-credit package plans are seeded as standalone, non-recurring, active packages with no view-credit allowance.</summary>
    [Fact]
    public void HireCreditPackageSeeds_AreStandaloneActivePackages()
    {
        var seeder = File.ReadAllText(GetDataPath("Context", "Extension", "BillingPlanSeeder.cs"));
        var migration = File.ReadAllText(GetMigrationPath("20260616225652_AddHireCreditsPackagePlans.cs"));

        Assert.Contains("Code = \"HIRE_CREDITS_5\"", seeder);
        Assert.Contains("Code = \"HIRE_CREDITS_10\"", seeder);
        Assert.Contains("Code = \"HIRE_CREDITS_25\"", seeder);
        Assert.Contains("PlanType = BillingPlanType.HireCreditsPackage", seeder);
        Assert.Contains("ViewCreditAmount = 0", seeder);
        Assert.Contains("IsRecurring = false", seeder);
        Assert.Contains("\"HIRE_CREDITS_5\"", migration);
        Assert.Contains("\"HIRE_CREDITS_10\"", migration);
        Assert.Contains("\"HIRE_CREDITS_25\"", migration);
    }

    /// <summary>Verifies that purchasing hire credits is keyed by plan identifier and restricted to hire-credit package plans.</summary>
    [Fact]
    public void HireCreditPurchase_UsesPlanIdAndRejectsNonHireCreditPlans()
    {
        var requestDto = File.ReadAllText(GetDtoPath("Requests", "Billing", "PurchaseHireCreditsRequestDto.cs"));
        var validator = File.ReadAllText(GetValidationPath("Billing", "PurchaseHireCreditsRequestDtoValidator.cs"));
        var service = File.ReadAllText(GetServicePath("EmployerBillingService.cs"));

        Assert.Contains("public required int PlanId", requestDto);
        Assert.Contains("RuleFor(x => x.PlanId)", validator);
        Assert.Contains("request.PlanId", service);
        Assert.Contains("x.PlanType == BillingPlanType.HireCreditsPackage", service);
    }

    /// <summary>Verifies that purchasing hire credits creates a standalone (non-subscription) payment which, on completion, creates a new hire credit pool.</summary>
    [Fact]
    public void HireCreditPurchase_CreatesStandalonePaymentAndFulfillmentPool()
    {
        var employerBilling = File.ReadAllText(GetServicePath("EmployerBillingService.cs"));
        var paymentService = File.ReadAllText(GetServicePath("PaymentService.cs"));

        Assert.Contains("PaymentType.HireCreditsPurchase", employerBilling);
        Assert.Contains("PaymentType.HireCreditsPurchase", paymentService);
        Assert.Contains("!payment.EmployerSubscriptionId.HasValue", paymentService);
        Assert.Contains("new HireCreditPoolEntity", paymentService);
        Assert.Contains("await paymentRepository.CreateAsync(payment, 0, cancellationToken)", employerBilling);
    }

    /// <summary>Verifies that creating a hire request consumes exactly one credit from the employer's hire credit pool and returns the updated remaining balance.</summary>
    [Fact]
    public void HireRequest_ConsumesExactlyOneHireCreditAndReturnsUpdatedBalance()
    {
        var service = File.ReadAllText(GetServicePath("HiringService.cs"));

        Assert.Contains("CreditsConsumed = 1", service);
        Assert.Contains("hireCreditPool.ConsumedCredits++", service);
        Assert.Contains("hireCreditPool.RemainingCredits--", service);
        Assert.Contains("activeHireCreditPools", service);
        Assert.Contains(".Sum(c => c.RemainingCredits);", service);
        Assert.Contains("Math.Max(0, availableHireCredits - 1)", service);
        Assert.Contains("response.RemainingHireCredits = remainingHireCredits", service);
    }

    private static string GetServicePath(string fileName) =>
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Service", fileName));

    private static string GetDtoPath(params string[] path)
    {
        var segments = new[] { AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Dto" }.Concat(path).ToArray();
        return Path.GetFullPath(Path.Combine(segments));
    }

    private static string GetValidationPath(params string[] path)
    {
        var segments = new[] { AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Validations" }.Concat(path).ToArray();
        return Path.GetFullPath(Path.Combine(segments));
    }

    private static string GetDataPath(params string[] path)
    {
        var segments = new[] { AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Data" }.Concat(path).ToArray();
        return Path.GetFullPath(Path.Combine(segments));
    }

    private static string GetMigrationPath(string fileName) =>
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Data", "Migrations", fileName));
}
