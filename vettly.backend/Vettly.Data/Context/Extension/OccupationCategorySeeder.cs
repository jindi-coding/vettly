// <copyright file="OccupationCategorySeeder.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Data.Context.Extension
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Microsoft.EntityFrameworkCore;
    using Vettly.Entities;

    internal class OccupationCategorySeeder
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            DateTime currentDate = default(DateTime);

            modelBuilder.Entity<OccupationCategoryEntity>().HasData(
                new OccupationCategoryEntity { Id = 1, Code = "A7K2P", Name = "Transport", CreatedUser = "Vettly", CreatedDate = currentDate, IsActive = true },
                new OccupationCategoryEntity { Id = 2, Code = "X9M4Q", Name = "Technical", CreatedUser = "Vettly", CreatedDate = currentDate, IsActive = true },
                new OccupationCategoryEntity { Id = 3, Code = "B3Z8L", Name = "Domestic Services", CreatedUser = "Vettly", CreatedDate = currentDate, IsActive = true },
                new OccupationCategoryEntity { Id = 4, Code = "L4W7D", Name = "Logistics & Warehouse", CreatedUser = "Vettly", CreatedDate = currentDate, IsActive = true },
                new OccupationCategoryEntity { Id = 5, Code = "C2S9P", Name = "Care & Support", CreatedUser = "Vettly", CreatedDate = currentDate, IsActive = true },
                new OccupationCategoryEntity { Id = 6, Code = "H1T6Y", Name = "Hospitality", CreatedUser = "Vettly", CreatedDate = currentDate, IsActive = true },
                new OccupationCategoryEntity { Id = 7, Code = "P6C4R", Name = "Personal Care", CreatedUser = "Vettly", CreatedDate = currentDate, IsActive = true });
        }
    }
}
