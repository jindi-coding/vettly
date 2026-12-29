// <copyright file="BillingPlanSeeder.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Data.Context.Extension;

using Microsoft.EntityFrameworkCore;
using Vettly.Entities;
using Vettly.Enums;

internal static class BillingPlanSeeder
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        var createdDate = new DateTime(2026, 05, 31);

#pragma warning disable SA1115, SA1114 // Blank line + comment groups the entries below into sections; more readable than removing the blank line.
        modelBuilder.Entity<BillingPlanEntity>().HasData(

            // ── Employer Access Packages ─────────────────────────────────────────
            // 6-month access with bundled unlock credits. Manual renewal only.
            new BillingPlanEntity
            {
                Id = 1,
                Code = "EMPLOYER_ACCESS",
                Name = "Employer Access",
                Description = "6 months of employer platform access with 1000 included profile view credits. Ideal for occasional hiring.",
                PlanType = BillingPlanType.EmployerAccess,
                DurationDays = 180,
                CreditAmount = 1000,
                ViewCreditAmount = 1000,
                HireCreditAmount = 15,
                Price = 99.00m,
                Currency = "ZAR",
                IsRecurring = false,
                DisplayOrder = 1,
                CreatedUser = "Vettly",
                CreatedDate = createdDate,
                IsActive = true,
            },
            new BillingPlanEntity
            {
                Id = 2,
                Code = "EMPLOYER_GROWTH",
                Name = "Employer Growth",
                Description = "6 months of employer platform access with 1500 included profile view credits. Built for growing SMEs.",
                PlanType = BillingPlanType.EmployerAccess,
                DurationDays = 180,
                CreditAmount = 1500,
                ViewCreditAmount = 1500,
                HireCreditAmount = 50,
                Price = 299.00m,
                Currency = "ZAR",
                IsRecurring = false,
                DisplayOrder = 2,
                CreatedUser = "Vettly",
                CreatedDate = createdDate,
                IsActive = true,
            },
            new BillingPlanEntity
            {
                Id = 7,
                Code = "EMPLOYER_PRO",
                Name = "Employer Pro",
                Description = "6 months of employer platform access with 3000 included profile view credits. For recruitment firms and high-volume hiring.",
                PlanType = BillingPlanType.EmployerAccess,
                DurationDays = 180,
                CreditAmount = 3000,
                ViewCreditAmount = 3000,
                HireCreditAmount = 100,
                Price = 999.00m,
                Currency = "ZAR",
                IsRecurring = false,
                DisplayOrder = 3,
                CreatedUser = "Vettly",
                CreatedDate = createdDate,
                IsActive = true,
            },

            // ── Standalone Unlock Credit Packages ────────────────────────────────
            // Purchased independently of access packages. 1 credit = 1 worker profile unlocked for 30 days.
            new BillingPlanEntity
            {
                Id = 3,
                Code = "UNLOCK_PACK_5",
                Name = "5 Profile View Credits",
                Description = "One-time purchase of 5 profile view credits. Each credit reveals a worker's contact details.",
                PlanType = BillingPlanType.UnlockPackage,
                CreditAmount = 5,
                ViewCreditAmount = 5,
                HireCreditAmount = 0,
                Price = 1.40m,
                Currency = "ZAR",
                IsRecurring = false,
                DisplayOrder = 4,
                CreatedUser = "Vettly",
                CreatedDate = createdDate,
                IsActive = true,
            },
            new BillingPlanEntity
            {
                Id = 4,
                Code = "UNLOCK_PACK_10",
                Name = "10 Profile View Credits",
                Description = "One-time purchase of 10 profile view credits.",
                PlanType = BillingPlanType.UnlockPackage,
                CreditAmount = 10,
                ViewCreditAmount = 10,
                HireCreditAmount = 0,
                Price = 2.79m,
                Currency = "ZAR",
                IsRecurring = false,
                DisplayOrder = 5,
                CreatedUser = "Vettly",
                CreatedDate = createdDate,
                IsActive = true,
            },
            new BillingPlanEntity
            {
                Id = 8,
                Code = "UNLOCK_PACK_20",
                Name = "20 Profile View Credits",
                Description = "One-time purchase of 20 profile view credits.",
                PlanType = BillingPlanType.UnlockPackage,
                CreditAmount = 20,
                ViewCreditAmount = 20,
                HireCreditAmount = 0,
                Price = 5.59m,
                Currency = "ZAR",
                IsRecurring = false,
                DisplayOrder = 6,
                CreatedUser = "Vettly",
                CreatedDate = createdDate,
                IsActive = true,
            },
            new BillingPlanEntity
            {
                Id = 9,
                Code = "UNLOCK_PACK_30",
                Name = "30 Profile View Credits",
                Description = "One-time purchase of 30 profile view credits. Best value for high-volume profile review.",
                PlanType = BillingPlanType.UnlockPackage,
                CreditAmount = 30,
                ViewCreditAmount = 30,
                HireCreditAmount = 0,
                Price = 8.38m,
                Currency = "ZAR",
                IsRecurring = false,
                DisplayOrder = 7,
                CreatedUser = "Vettly",
                CreatedDate = createdDate,
                IsActive = true,
            },

            // ── Standalone Hire Credit Packages ──────────────────────────────────
            // Purchased independently. 1 hire credit = 1 hire request to a worker.
            new BillingPlanEntity
            {
                Id = 10,
                Code = "HIRE_CREDITS_5",
                Name = "5 Hire Credits",
                Description = "One-time purchase of 5 hire credits. Each credit lets you send one hire request to a worker.",
                PlanType = BillingPlanType.HireCreditsPackage,
                CreditAmount = 0,
                ViewCreditAmount = 0,
                HireCreditAmount = 5,
                Price = 199.00m,
                Currency = "ZAR",
                IsRecurring = false,
                DisplayOrder = 10,
                CreatedUser = "Vettly",
                CreatedDate = createdDate,
                IsActive = true,
            },
            new BillingPlanEntity
            {
                Id = 11,
                Code = "HIRE_CREDITS_10",
                Name = "10 Hire Credits",
                Description = "One-time purchase of 10 hire credits.",
                PlanType = BillingPlanType.HireCreditsPackage,
                CreditAmount = 0,
                ViewCreditAmount = 0,
                HireCreditAmount = 10,
                Price = 549.00m,
                Currency = "ZAR",
                IsRecurring = false,
                DisplayOrder = 11,
                CreatedUser = "Vettly",
                CreatedDate = createdDate,
                IsActive = true,
            },
            new BillingPlanEntity
            {
                Id = 12,
                Code = "HIRE_CREDITS_25",
                Name = "25 Hire Credits",
                Description = "One-time purchase of 25 hire credits. Best value for high-volume hiring.",
                PlanType = BillingPlanType.HireCreditsPackage,
                CreditAmount = 0,
                ViewCreditAmount = 0,
                HireCreditAmount = 25,
                Price = 1099.00m,
                Currency = "ZAR",
                IsRecurring = false,
                DisplayOrder = 12,
                CreatedUser = "Vettly",
                CreatedDate = createdDate,
                IsActive = true,
            },

            // ── Worker Verification Access ────────────────────────────────────────
            // Workers pay once for 6 months of verified marketplace visibility. No auto-renewal.
            new BillingPlanEntity
            {
                Id = 5,
                Code = "WORKER_VERIFICATION",
                Name = "Worker Verification Access",
                Description = "6 months of verified worker visibility on the Vettly marketplace. Manual renewal required before expiry.",
                PlanType = BillingPlanType.WorkerVerification,
                DurationDays = 180,
                Price = 199.00m,
                Currency = "ZAR",
                IsRecurring = false,
                DisplayOrder = 8,
                CreatedUser = "Vettly",
                CreatedDate = createdDate,
                IsActive = true,
            },

            // ── Premium Support Add-on ────────────────────────────────────────────
            // Priority hiring support, valid for the same 6-month window as the access package.
            new BillingPlanEntity
            {
                Id = 6,
                Code = "PRIORITY_HIRING_SUPPORT",
                Name = "Priority Hiring Support",
                Description = "6 months of priority employer support: accelerated verification, dedicated hiring assistance, and employer priority queue.",
                PlanType = BillingPlanType.PremiumSupport,
                DurationDays = 180,
                Price = 499.00m,
                Currency = "ZAR",
                IsRecurring = false,
                DisplayOrder = 9,
                CreatedUser = "Vettly",
                CreatedDate = createdDate,
                IsActive = true,
            });
#pragma warning restore SA1115, SA1114
    }
}
