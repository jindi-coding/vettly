// <copyright file="VehicleManufacturerSeeder.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

using Microsoft.EntityFrameworkCore;
using Vettly.Entities;

public static class VehicleManufacturerSeeder
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        DateTime currentDate = default(DateTime);
        modelBuilder.Entity<VehicleManufacturerEntity>().HasData(
            new VehicleManufacturerEntity { Id = 1001, Code = "TOYOTA", Name = "Toyota", CountryId = 2103, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new VehicleManufacturerEntity { Id = 1002, Code = "VOLKSWAGEN", Name = "Volkswagen", CountryId = 2077, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new VehicleManufacturerEntity { Id = 1003, Code = "FORD", Name = "Ford", CountryId = 2224, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new VehicleManufacturerEntity { Id = 1004, Code = "BMW", Name = "BMW", CountryId = 2077, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new VehicleManufacturerEntity { Id = 1005, Code = "MERCEDES_BENZ", Name = "Mercedes-Benz", CountryId = 2077, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new VehicleManufacturerEntity { Id = 1006, Code = "AUDI", Name = "Audi", CountryId = 2077, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new VehicleManufacturerEntity { Id = 1007, Code = "HYUNDAI", Name = "Hyundai", CountryId = 2110, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new VehicleManufacturerEntity { Id = 1008, Code = "KIA", Name = "Kia", CountryId = 2110, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new VehicleManufacturerEntity { Id = 1009, Code = "NISSAN", Name = "Nissan", CountryId = 2103, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new VehicleManufacturerEntity { Id = 1010, Code = "SUZUKI", Name = "Suzuki", CountryId = 2103, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new VehicleManufacturerEntity { Id = 1011, Code = "MAZDA", Name = "Mazda", CountryId = 2103, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new VehicleManufacturerEntity { Id = 1012, Code = "ISUZU", Name = "Isuzu", CountryId = 2103, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new VehicleManufacturerEntity { Id = 1013, Code = "RENAULT", Name = "Renault", CountryId = 2071, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new VehicleManufacturerEntity { Id = 1014, Code = "HONDA", Name = "Honda", CountryId = 2103, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new VehicleManufacturerEntity { Id = 1015, Code = "MITSUBISHI", Name = "Mitsubishi", CountryId = 2103, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new VehicleManufacturerEntity { Id = 1016, Code = "PEUGEOT", Name = "Peugeot", CountryId = 2071, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new VehicleManufacturerEntity { Id = 1017, Code = "OPEL", Name = "Opel", CountryId = 2077, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new VehicleManufacturerEntity { Id = 1018, Code = "HAVAL", Name = "Haval", CountryId = 2044, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new VehicleManufacturerEntity { Id = 1019, Code = "GWM", Name = "GWM", CountryId = 2044, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new VehicleManufacturerEntity { Id = 1020, Code = "CHERY", Name = "Chery", CountryId = 2044, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new VehicleManufacturerEntity { Id = 1021, Code = "MAHINDRA", Name = "Mahindra", CountryId = 2093, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new VehicleManufacturerEntity { Id = 1022, Code = "FIAT", Name = "Fiat", CountryId = 2101, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new VehicleManufacturerEntity { Id = 1023, Code = "JEEP", Name = "Jeep", CountryId = 2224, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new VehicleManufacturerEntity { Id = 1024, Code = "VOLVO", Name = "Volvo", CountryId = 2203, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate },
            new VehicleManufacturerEntity { Id = 1025, Code = "LEXUS", Name = "Lexus", CountryId = 2103, IsActive = true, CreatedUser = "Vettly", CreatedDate = currentDate });
    }
}
