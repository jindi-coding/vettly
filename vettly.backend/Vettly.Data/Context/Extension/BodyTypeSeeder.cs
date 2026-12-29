// <copyright file="BodyTypeSeeder.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

using Microsoft.EntityFrameworkCore;
using Vettly.Entities;

public static class BodyTypeSeeder
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        DateTime currentDate = default(DateTime);
        modelBuilder.Entity<BodyTypeEntity>().HasData(
            new BodyTypeEntity { Id = 5001, Code = "SEDAN", Name = "Sedan", IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new BodyTypeEntity { Id = 5002, Code = "HATCHBACK", Name = "Hatchback", IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new BodyTypeEntity { Id = 5003, Code = "SUV", Name = "SUV", IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new BodyTypeEntity { Id = 5004, Code = "BAKKIE", Name = "Bakkie", IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new BodyTypeEntity { Id = 5005, Code = "MINIBUS", Name = "Minibus", IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new BodyTypeEntity { Id = 5006, Code = "PANEL_VAN", Name = "Panel Van", IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new BodyTypeEntity { Id = 5007, Code = "MPV", Name = "MPV", IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new BodyTypeEntity { Id = 5008, Code = "COUPE", Name = "Coupe", IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new BodyTypeEntity { Id = 5009, Code = "CONVERTIBLE", Name = "Convertible", IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new BodyTypeEntity { Id = 5010, Code = "GRAN_COUPE", Name = "Gran Coupe", IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new BodyTypeEntity { Id = 5011, Code = "TOURING", Name = "Touring", IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new BodyTypeEntity { Id = 5012, Code = "ESTATE", Name = "Estate", IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new BodyTypeEntity { Id = 5013, Code = "COUPE_SUV", Name = "Coupe SUV", IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new BodyTypeEntity { Id = 5014, Code = "AVANT", Name = "Avant", IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new BodyTypeEntity { Id = 5015, Code = "SPORTBACK", Name = "Sportback", IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new BodyTypeEntity { Id = 5016, Code = "CROSSOVER", Name = "Crossover", IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new BodyTypeEntity { Id = 5017, Code = "TRUCK", Name = "Truck", IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate });
    }
}
