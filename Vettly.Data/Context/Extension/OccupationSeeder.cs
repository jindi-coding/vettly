// <copyright file="OccupationSeeder.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Data.Context.Extension
{
    using Microsoft.EntityFrameworkCore;
    using Vettly.Entities;

    internal class OccupationSeeder
    {
        private const string SeederUser = "Vettly";

        public static void Seed(ModelBuilder modelBuilder)
        {
            DateTime currentDate = default(DateTime);

#pragma warning disable SA1115, SA1114 // Section comments group the entries below by category; keeping them adjacent (no blank line) is more readable.
            modelBuilder.Entity<OccupationEntity>().HasData(

            // TRANSPORT
            new OccupationEntity { Id = 1001, Code = "J5N0C", Name = "E-hailing Driver", OccupationCategoryId = 1, CreatedUser = "Vettly", CreatedDate = currentDate, IsActive = true },
            new OccupationEntity { Id = 1002, Code = "K8L3M", Name = "Courier Driver", OccupationCategoryId = 1, CreatedUser = "Vettly", CreatedDate = currentDate, IsActive = true },
            new OccupationEntity { Id = 1003, Code = "T4R7D", Name = "Truck Driver", OccupationCategoryId = 1, CreatedUser = "Vettly", CreatedDate = currentDate, IsActive = true },
            new OccupationEntity { Id = 1004, Code = "X1T9D", Name = "Taxi Driver", OccupationCategoryId = 1, CreatedUser = "Vettly", CreatedDate = currentDate, IsActive = true },

            // TECHNICAL
            new OccupationEntity { Id = 1101, Code = "E2L5C", Name = "Electrician", OccupationCategoryId = 2, CreatedUser = "Vettly", CreatedDate = currentDate, IsActive = true },
            new OccupationEntity { Id = 1102, Code = "P9L6B", Name = "Plumber", OccupationCategoryId = 2, CreatedUser = "Vettly", CreatedDate = currentDate, IsActive = true },
            new OccupationEntity { Id = 1103, Code = "M3C7H", Name = "Mechanic", OccupationCategoryId = 2, CreatedUser = "Vettly", CreatedDate = currentDate, IsActive = true },
            new OccupationEntity { Id = 1104, Code = "T8N4K", Name = "Technician", OccupationCategoryId = 2, CreatedUser = "Vettly", CreatedDate = currentDate, IsActive = true },

            // DOMESTIC
            new OccupationEntity { Id = 1201, Code = "D4C7L", Name = "Cleaner", OccupationCategoryId = 3, CreatedUser = "Vettly", CreatedDate = currentDate, IsActive = true },
            new OccupationEntity { Id = 1202, Code = "G8R2M", Name = "Gardener", OccupationCategoryId = 3, CreatedUser = "Vettly", CreatedDate = currentDate, IsActive = true },
            new OccupationEntity { Id = 1203, Code = "C1T5K", Name = "Caretaker", OccupationCategoryId = 3, CreatedUser = "Vettly", CreatedDate = currentDate, IsActive = true },

            // LOGISTICS
            new OccupationEntity { Id = 1301, Code = "W2H4R", Name = "Warehouse Worker", OccupationCategoryId = 4, CreatedUser = "Vettly", CreatedDate = currentDate, IsActive = true },
            new OccupationEntity { Id = 1302, Code = "F7L9O", Name = "Forklift Operator", OccupationCategoryId = 4, CreatedUser = "Vettly", CreatedDate = currentDate, IsActive = true },

            // CARE
            new OccupationEntity { Id = 1401, Code = "C4R7G", Name = "Caregiver", OccupationCategoryId = 5, CreatedUser = "Vettly", CreatedDate = currentDate, IsActive = true },
            new OccupationEntity { Id = 1402, Code = "C9H2W", Name = "Childcare Worker", OccupationCategoryId = 5, CreatedUser = "Vettly", CreatedDate = currentDate, IsActive = true },
            new OccupationEntity { Id = 1403, Code = "C6C3G", Name = "Child Caregiver", OccupationCategoryId = 5, CreatedUser = "Vettly", CreatedDate = currentDate, IsActive = true },

            // HOSPITALITY
            new OccupationEntity { Id = 1501, Code = "W8T3R", Name = "Waiter/Waitress", OccupationCategoryId = 6, CreatedUser = "Vettly", CreatedDate = currentDate, IsActive = true },
            new OccupationEntity { Id = 1502, Code = "C2H6F", Name = "Chef", OccupationCategoryId = 6, CreatedUser = "Vettly", CreatedDate = currentDate, IsActive = true },

            // PERSONAL CARE
            new OccupationEntity { Id = 1601, Code = "B7R2B", Name = "Barber", OccupationCategoryId = 7, CreatedUser = "Vettly", CreatedDate = currentDate, IsActive = true },
            new OccupationEntity { Id = 1602, Code = "H5S8T", Name = "Hair Stylist", OccupationCategoryId = 7, CreatedUser = "Vettly", CreatedDate = currentDate, IsActive = true });
#pragma warning restore SA1115, SA1114
        }

        public static async Task SeedAsync(VettlyContext context)
        {
            DateTime currentDate = DateTime.UtcNow;
            var hospitalityCategory = await context.OccupationCategories
                .FirstOrDefaultAsync(category => category.Code == "H1T6Y" || category.Name == "Hospitality");

            if (hospitalityCategory is null)
            {
                return;
            }

            var hospitalityOccupations = new (string Code, string Name)[]
            {
                ("B3R5A", "Barista"),
                ("B4T9D", "Bartender"),
                ("K5T2A", "Kitchen Assistant"),
                ("C6K8W", "Cook"),
                ("C7G3A", "Catering Assistant"),
                ("R8S6V", "Restaurant Supervisor"),
            };

            foreach (var seededOccupation in hospitalityOccupations)
            {
                var existingOccupation = await context.Occupations
                    .FirstOrDefaultAsync(occupation => occupation.Code == seededOccupation.Code);

                if (existingOccupation is null)
                {
                    context.Occupations.Add(new OccupationEntity
                    {
                        Code = seededOccupation.Code,
                        Name = seededOccupation.Name,
                        OccupationCategoryId = hospitalityCategory.Id,
                        CreatedUser = SeederUser,
                        CreatedDate = currentDate,
                        IsActive = true,
                    });
                    continue;
                }

                existingOccupation.Code = seededOccupation.Code;
                existingOccupation.Name = seededOccupation.Name;
                existingOccupation.OccupationCategoryId = hospitalityCategory.Id;
                existingOccupation.IsActive = true;
            }

            await context.SaveChangesAsync();
        }
    }
}
