// <copyright file="BudgetTypeLookupSeeder.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Data.Context.Extension
{
    using Microsoft.EntityFrameworkCore;
    using Vettly.Entities;

    internal static class BudgetTypeLookupSeeder
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            var now = default(DateTime);
            modelBuilder.Entity<BudgetTypeLookupEntity>().HasData(
                new BudgetTypeLookupEntity { Id = 1, Name = "Per Week", Slug = "per-week", SortOrder = 1, IsActive = true, CreatedUser = "Vettly", CreatedDate = now },
                new BudgetTypeLookupEntity { Id = 2, Name = "Per Month", Slug = "per-month", SortOrder = 2, IsActive = true, CreatedUser = "Vettly", CreatedDate = now },
                new BudgetTypeLookupEntity { Id = 3, Name = "Once Off", Slug = "once-off", SortOrder = 3, IsActive = true, CreatedUser = "Vettly", CreatedDate = now });
        }
    }
}
