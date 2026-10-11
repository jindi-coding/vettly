// <copyright file="ProvinceSeeder.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

using Microsoft.EntityFrameworkCore;
using Vettly.Entities;

public static class ProvinceSeeder
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        DateTime currentDate = default(DateTime);

        modelBuilder.Entity<ProvinceEntity>().HasData(
            new ProvinceEntity { Id = 1, Code = "EC", Name = "Eastern Cape", CountryId = 2195, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new ProvinceEntity { Id = 2, Code = "FS", Name = "Free State", CountryId = 2195, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new ProvinceEntity { Id = 3, Code = "GP", Name = "Gauteng", CountryId = 2195, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new ProvinceEntity { Id = 4, Code = "KZN", Name = "KwaZulu-Natal", CountryId = 2195, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new ProvinceEntity { Id = 5, Code = "LP", Name = "Limpopo", CountryId = 2195, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new ProvinceEntity { Id = 6, Code = "MP", Name = "Mpumalanga", CountryId = 2195, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new ProvinceEntity { Id = 7, Code = "NC", Name = "Northern Cape", CountryId = 2195, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new ProvinceEntity { Id = 8, Code = "NW", Name = "North West", CountryId = 2195, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new ProvinceEntity { Id = 9, Code = "WC", Name = "Western Cape", CountryId = 2195, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate });
    }
}
