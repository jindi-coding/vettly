// <copyright file="SubscriptionPlanSeeder.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Data.Context.Extension
{
    using Microsoft.EntityFrameworkCore;
    using Vettly.Entities;
    using Vettly.Enums;

    internal static class SubscriptionPlanSeeder
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            var createdDate = new DateTime(2026, 05, 27);

            modelBuilder.Entity<SubscriptionPlanEntity>().HasData(
                new SubscriptionPlanEntity
                {
                    Id = 1,
                    Code = "STARTER",
                    Name = "Starter",
                    Description = "Basic verified worker discovery.",
                    Amount = 299.00m,
                    Currency = "ZAR",
                    BillingInterval = "Monthly",
                    Tier = SubscriptionTier.Basic,
                    DisplayOrder = 1,
                    Features = "Search verified workers|Unlock limited profiles",
                    CreatedUser = "Vettly",
                    CreatedDate = createdDate,
                    IsActive = true,
                },
                new SubscriptionPlanEntity
                {
                    Id = 2,
                    Code = "PROFESSIONAL",
                    Name = "Professional",
                    Description = "Expanded worker discovery and hiring access.",
                    Amount = 599.00m,
                    Currency = "ZAR",
                    BillingInterval = "Monthly",
                    Tier = SubscriptionTier.Professional,
                    DisplayOrder = 2,
                    Features = "Search verified workers|Unlock more profiles|Send hire requests",
                    CreatedUser = "Vettly",
                    CreatedDate = createdDate,
                    IsActive = true,
                },
                new SubscriptionPlanEntity
                {
                    Id = 3,
                    Code = "ENTERPRISE",
                    Name = "Enterprise",
                    Description = "High-volume worker access for larger teams.",
                    Amount = 1299.00m,
                    Currency = "ZAR",
                    BillingInterval = "Monthly",
                    Tier = SubscriptionTier.Enterprise,
                    DisplayOrder = 3,
                    Features = "Search verified workers|Unlimited profile unlocks|Priority hiring support",
                    CreatedUser = "Vettly",
                    CreatedDate = createdDate,
                    IsActive = true,
                });
        }
    }
}
