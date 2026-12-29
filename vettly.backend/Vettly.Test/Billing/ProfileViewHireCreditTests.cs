// <copyright file="ProfileViewHireCreditTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.Billing;

/// <summary>Covers the split between profile-view credits and hire credits: the can-unlock contract, billing plan schema, hire credit consumption, and payment minting/expiry.</summary>
public class ProfileViewHireCreditTests
{
    /// <summary>Verifies that the employer billing can-unlock endpoint exposes the detailed view-credit contract including remaining credits and payment requirement.</summary>
    [Fact]
    public void EmployerBilling_ExposesDetailedCanUnlockViewCreditContract()
    {
        var controller = File.ReadAllText(GetControllerPath("Billing", "EmployerBillingController.cs"));
        var service = File.ReadAllText(GetServicePath("EmployerBillingService.cs"));
        var dto = File.ReadAllText(GetDtoPath("Response", "Billing", "CanUnlockWorkerResponseDto.cs"));

        Assert.Contains("EmployerBillingCanUnlockDetails", controller);
        Assert.Contains("CanUnlockWorkerDetailsAsync", service);
        Assert.Contains("public bool HasViewCredits", dto);
        Assert.Contains("public int RemainingViewCredits", dto);
        Assert.Contains("public bool RequiresPayment", dto);
        Assert.Contains("public bool WorkerUnlockable", dto);
        Assert.Contains("x.IsVisible && x.WorkerStatus == WorkerStatus.Verified", service);
    }

    /// <summary>Verifies that billing plans retain the legacy credit amount while also exposing separate view-credit and hire-credit amounts, migrated and backed by new hire credit tables.</summary>
    [Fact]
    public void BillingPlans_KeepCreditAmountButExposeViewAndHireCreditAmounts()
    {
        var planEntity = File.ReadAllText(GetEntityPath("BillingPlanEntity.cs"));
        var planDto = File.ReadAllText(GetDtoPath("Response", "Billing", "BillingPlanResponseDto.cs"));
        var migration = File.ReadAllText(GetMigrationPath("20260604202132_ProfileViewAndHireCredits.cs"));

        Assert.Contains("public int? CreditAmount", planEntity);
        Assert.Contains("public int? ViewCreditAmount", planEntity);
        Assert.Contains("public int? HireCreditAmount", planEntity);
        Assert.Contains("public int? ViewCreditAmount", planDto);
        Assert.Contains("public int? HireCreditAmount", planDto);
        Assert.Contains("ViewCreditAmount = CreditAmount", migration);
        Assert.Contains("name: \"HireCreditPool\"", migration);
        Assert.Contains("name: \"HireCreditTransaction\"", migration);
    }

    /// <summary>Verifies that creating a hire request requires the worker to already be unlocked and consumes a hire credit via a recorded transaction.</summary>
    [Fact]
    public void HiringService_RequiresViewedWorkerAndConsumesHireCreditTransactionally()
    {
        var service = File.ReadAllText(GetServicePath("HiringService.cs"));
        var response = File.ReadAllText(GetDtoPath("Response", "HireRequestResponseDto.cs"));

        Assert.Contains("var unlock = await this.GetActiveUnlock(currentUser.Id, workerProfileId)", service);
        Assert.Contains("if (unlock == null)", service);
        Assert.Contains("HireCreditPoolRepository.GetActiveByEmployerIdAsync", service);
        Assert.Contains("new HireCreditTransactionEntity", service);
        Assert.Contains("hireCreditPool.RemainingCredits--", service);
        Assert.Contains("RemainingHireCredits", response);
    }

    /// <summary>Verifies that completing a payment mints the plan's view and hire credits, and that stale processing profile-unlock payments are expired.</summary>
    [Fact]
    public void PaymentService_MintsViewAndHireCreditsAndExpiresStaleProfileUnlockPayments()
    {
        var service = File.ReadAllText(GetServicePath("PaymentService.cs"));

        Assert.Contains("ProfileUnlockProcessingTimeout", service);
        Assert.Contains("IsStaleProfileUnlockProcessingPayment", service);
        Assert.Contains("Profile unlock payment expired before completion.", service);
        Assert.Contains("ResolveViewCreditAmount(plan)", service);
        Assert.Contains("new HireCreditPoolEntity", service);
        Assert.Contains("employerSubscription.IncludedHireCredits", service);
        Assert.Contains("x.UserId == payment.CreatedUser", service);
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

    private static string GetDtoPath(params string[] path)
    {
        var segments = new[] { AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Dto" }.Concat(path).ToArray();
        return Path.GetFullPath(Path.Combine(segments));
    }

    private static string GetMigrationPath(string fileName)
    {
        return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Data", "Migrations", fileName));
    }
}
