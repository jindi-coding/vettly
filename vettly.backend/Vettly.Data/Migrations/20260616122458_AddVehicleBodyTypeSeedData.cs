// <copyright file="20260616122458_AddVehicleBodyTypeSeedData.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Vettly.Data.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class AddVehicleBodyTypeSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3001);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3002);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3003);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3004);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3005);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3006);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3007);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3008);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3009);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3010);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3011);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3012);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3013);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3014);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3015);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3016);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3017);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3018);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3019);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3020);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3021);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3022);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3023);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3024);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2001);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2002);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2003);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2004);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2005);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2006);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2007);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2008);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2009);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2010);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2011);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2012);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2013);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2014);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2015);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2016);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2017);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2018);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2019);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2020);

            migrationBuilder.AddColumn<int>(
                name: "CountryId",
                table: "VehicleManufacturer",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "BodyType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BodyType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VehicleModelBodyType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VehicleModelId = table.Column<int>(type: "int", nullable: false),
                    BodyTypeId = table.Column<int>(type: "int", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleModelBodyType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VehicleModelBodyType_BodyType_BodyTypeId",
                        column: x => x.BodyTypeId,
                        principalTable: "BodyType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VehicleModelBodyType_VehicleModel_VehicleModelId",
                        column: x => x.VehicleModelId,
                        principalTable: "VehicleModel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "BodyType",
                columns: new[] { "Id", "Code", "CreatedDate", "CreatedUser", "IsActive", "Name", "UpdatedDate", "UpdatedUser" },
                values: new object[,]
                {
                    { 5001, "SEDAN", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Sedan", null, string.Empty },
                    { 5002, "HATCHBACK", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Hatchback", null, string.Empty },
                    { 5003, "SUV", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "SUV", null, string.Empty },
                    { 5004, "BAKKIE", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Bakkie", null, string.Empty },
                    { 5005, "MINIBUS", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Minibus", null, string.Empty },
                    { 5006, "PANEL_VAN", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Panel Van", null, string.Empty },
                    { 5007, "MPV", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "MPV", null, string.Empty },
                    { 5008, "COUPE", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Coupe", null, string.Empty },
                    { 5009, "CONVERTIBLE", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Convertible", null, string.Empty },
                    { 5010, "GRAN_COUPE", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Gran Coupe", null, string.Empty },
                    { 5011, "TOURING", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Touring", null, string.Empty },
                    { 5012, "ESTATE", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Estate", null, string.Empty },
                    { 5013, "COUPE_SUV", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Coupe SUV", null, string.Empty },
                    { 5014, "AVANT", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Avant", null, string.Empty },
                    { 5015, "SPORTBACK", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Sportback", null, string.Empty },
                    { 5016, "CROSSOVER", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Crossover", null, string.Empty },
                    { 5017, "TRUCK", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Truck", null, string.Empty },
                });

            migrationBuilder.InsertData(
                table: "VehicleManufacturer",
                columns: new[] { "Id", "Code", "CountryId", "CreatedDate", "CreatedUser", "IsActive", "Name", "UpdatedDate", "UpdatedUser" },
                values: new object[,]
                {
                    { 1001, "TOYOTA", 2103, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Toyota", null, string.Empty },
                    { 1002, "VOLKSWAGEN", 2077, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Volkswagen", null, string.Empty },
                    { 1003, "FORD", 2224, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Ford", null, string.Empty },
                    { 1004, "BMW", 2077, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "BMW", null, string.Empty },
                    { 1005, "MERCEDES_BENZ", 2077, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Mercedes-Benz", null, string.Empty },
                    { 1006, "AUDI", 2077, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Audi", null, string.Empty },
                    { 1007, "HYUNDAI", 2110, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Hyundai", null, string.Empty },
                    { 1008, "KIA", 2110, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Kia", null, string.Empty },
                    { 1009, "NISSAN", 2103, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Nissan", null, string.Empty },
                    { 1010, "SUZUKI", 2103, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Suzuki", null, string.Empty },
                    { 1011, "MAZDA", 2103, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Mazda", null, string.Empty },
                    { 1012, "ISUZU", 2103, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Isuzu", null, string.Empty },
                    { 1013, "RENAULT", 2071, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Renault", null, string.Empty },
                    { 1014, "HONDA", 2103, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Honda", null, string.Empty },
                    { 1015, "MITSUBISHI", 2103, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Mitsubishi", null, string.Empty },
                    { 1016, "PEUGEOT", 2071, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Peugeot", null, string.Empty },
                    { 1017, "OPEL", 2077, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Opel", null, string.Empty },
                    { 1018, "HAVAL", 2044, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Haval", null, string.Empty },
                    { 1019, "GWM", 2044, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "GWM", null, string.Empty },
                    { 1020, "CHERY", 2044, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Chery", null, string.Empty },
                    { 1021, "MAHINDRA", 2093, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Mahindra", null, string.Empty },
                    { 1022, "FIAT", 2101, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Fiat", null, string.Empty },
                    { 1023, "JEEP", 2224, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Jeep", null, string.Empty },
                    { 1024, "VOLVO", 2203, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Volvo", null, string.Empty },
                    { 1025, "LEXUS", 2103, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Lexus", null, string.Empty },
                });

            migrationBuilder.InsertData(
                table: "VehicleModel",
                columns: new[] { "Id", "Code", "CreatedDate", "CreatedUser", "IsActive", "Name", "UpdatedDate", "UpdatedUser", "VehicleManufacturerId" },
                values: new object[,]
                {
                    { 3001, "MAZDA2", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Mazda2", null, string.Empty, 1011 },
                    { 3002, "MAZDA3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Mazda3", null, string.Empty, 1011 },
                    { 3003, "CX_3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "CX-3", null, string.Empty, 1011 },
                    { 3004, "CX_30", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "CX-30", null, string.Empty, 1011 },
                    { 3005, "CX_5", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "CX-5", null, string.Empty, 1011 },
                    { 3006, "BT_50", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "BT-50", null, string.Empty, 1011 },
                });
            migrationBuilder.InsertData(
                table: "VehicleModel",
                columns: new[] { "Id", "Code", "CreatedDate", "CreatedUser", "IsActive", "Name", "UpdatedDate", "UpdatedUser", "VehicleManufacturerId" },
                values: new object[,]
                {
                    { 2001, "COROLLA", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Corolla", null, string.Empty, 1001 },
                    { 2002, "COROLLA_CROSS", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Corolla Cross", null, string.Empty, 1001 },
                    { 2003, "HILUX", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Hilux", null, string.Empty, 1001 },
                    { 2004, "FORTUNER", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Fortuner", null, string.Empty, 1001 },
                    { 2005, "RAV4", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "RAV4", null, string.Empty, 1001 },
                    { 2006, "URBAN_CRUISER", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Urban Cruiser", null, string.Empty, 1001 },
                    { 2007, "STARLET", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Starlet", null, string.Empty, 1001 },
                    { 2008, "QUANTUM", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Quantum", null, string.Empty, 1001 },
                    { 2101, "POLO", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Polo", null, string.Empty, 1002 },
                    { 2102, "GOLF", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Golf", null, string.Empty, 1002 },
                    { 2103, "T_CROSS", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "T-Cross", null, string.Empty, 1002 },
                    { 2104, "T_ROC", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "T-Roc", null, string.Empty, 1002 },
                    { 2105, "TIGUAN", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Tiguan", null, string.Empty, 1002 },
                    { 2106, "AMAROK", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Amarok", null, string.Empty, 1002 },
                    { 2107, "CADDY", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Caddy", null, string.Empty, 1002 },
                    { 2108, "KOMBI", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Kombi", null, string.Empty, 1002 },
                    { 2201, "RANGER", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Ranger", null, string.Empty, 1003 },
                    { 2202, "EVEREST", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Everest", null, string.Empty, 1003 },
                    { 2203, "ECOSPORT", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "EcoSport", null, string.Empty, 1003 },
                    { 2204, "TERRITORY", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Territory", null, string.Empty, 1003 },
                    { 2205, "MUSTANG", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Mustang", null, string.Empty, 1003 },
                    { 2206, "TRANSIT", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Transit", null, string.Empty, 1003 },
                    { 2301, "1_SERIES", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "1 Series", null, string.Empty, 1004 },
                    { 2302, "2_SERIES", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "2 Series", null, string.Empty, 1004 },
                    { 2303, "3_SERIES", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "3 Series", null, string.Empty, 1004 },
                    { 2304, "4_SERIES", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "4 Series", null, string.Empty, 1004 },
                    { 2305, "5_SERIES", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "5 Series", null, string.Empty, 1004 },
                    { 2306, "X1", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "X1", null, string.Empty, 1004 },
                    { 2307, "X3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "X3", null, string.Empty, 1004 },
                    { 2308, "X5", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "X5", null, string.Empty, 1004 },
                    { 2309, "M2", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "M2", null, string.Empty, 1004 },
                    { 2310, "M3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "M3", null, string.Empty, 1004 },
                    { 2311, "M4", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "M4", null, string.Empty, 1004 },
                    { 2401, "A_CLASS", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "A-Class", null, string.Empty, 1005 },
                    { 2402, "C_CLASS", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "C-Class", null, string.Empty, 1005 },
                    { 2403, "E_CLASS", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "E-Class", null, string.Empty, 1005 },
                    { 2404, "GLA", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "GLA", null, string.Empty, 1005 },
                    { 2405, "GLC", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "GLC", null, string.Empty, 1005 },
                    { 2406, "GLE", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "GLE", null, string.Empty, 1005 },
                    { 2407, "VITO", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Vito", null, string.Empty, 1005 },
                    { 2408, "SPRINTER", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Sprinter", null, string.Empty, 1005 },
                    { 2501, "A1", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "A1", null, string.Empty, 1006 },
                    { 2502, "A3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "A3", null, string.Empty, 1006 },
                    { 2503, "A4", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "A4", null, string.Empty, 1006 },
                    { 2504, "A5", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "A5", null, string.Empty, 1006 },
                    { 2505, "Q2", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Q2", null, string.Empty, 1006 },
                    { 2506, "Q3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Q3", null, string.Empty, 1006 },
                    { 2507, "Q5", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Q5", null, string.Empty, 1006 },
                    { 2508, "RS3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "RS3", null, string.Empty, 1006 },
                    { 2601, "I10", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "i10", null, string.Empty, 1007 },
                    { 2602, "I20", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "i20", null, string.Empty, 1007 },
                    { 2603, "VENUE", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Venue", null, string.Empty, 1007 },
                    { 2604, "CRETA", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Creta", null, string.Empty, 1007 },
                    { 2605, "TUCSON", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Tucson", null, string.Empty, 1007 },
                    { 2606, "SANTA_FE", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Santa Fe", null, string.Empty, 1007 },
                    { 2607, "H_1", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "H-1", null, string.Empty, 1007 },
                    { 2701, "PICANTO", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Picanto", null, string.Empty, 1008 },
                    { 2702, "RIO", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Rio", null, string.Empty, 1008 },
                    { 2703, "SONET", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Sonet", null, string.Empty, 1008 },
                    { 2704, "SELTOS", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Seltos", null, string.Empty, 1008 },
                    { 2705, "SPORTAGE", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Sportage", null, string.Empty, 1008 },
                    { 2706, "SORENTO", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Sorento", null, string.Empty, 1008 },
                    { 2707, "CARNIVAL", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Carnival", null, string.Empty, 1008 },
                    { 2801, "MICRA", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Micra", null, string.Empty, 1009 },
                    { 2802, "ALMERA", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Almera", null, string.Empty, 1009 },
                    { 2803, "MAGNITE", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Magnite", null, string.Empty, 1009 },
                    { 2804, "QASHQAI", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Qashqai", null, string.Empty, 1009 },
                    { 2805, "X_TRAIL", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "X-Trail", null, string.Empty, 1009 },
                    { 2806, "NAVARA", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Navara", null, string.Empty, 1009 },
                    { 2807, "NP200", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "NP200", null, string.Empty, 1009 },
                    { 2808, "NV350", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "NV350", null, string.Empty, 1009 },
                    { 2901, "SWIFT", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Swift", null, string.Empty, 1010 },
                    { 2902, "BALENO", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Baleno", null, string.Empty, 1010 },
                    { 2903, "CELERIO", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Celerio", null, string.Empty, 1010 },
                    { 2904, "DZIRE", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Dzire", null, string.Empty, 1010 },
                    { 2905, "IGNIS", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Ignis", null, string.Empty, 1010 },
                    { 2906, "FRONX", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Fronx", null, string.Empty, 1010 },
                    { 2907, "JIMNY", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Jimny", null, string.Empty, 1010 },
                    { 2908, "VITARA", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Vitara", null, string.Empty, 1010 },
                    { 2909, "GRAND_VITARA", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Grand Vitara", null, string.Empty, 1010 },
                    { 2910, "ERTIGA", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Ertiga", null, string.Empty, 1010 },
                    { 2911, "XL6", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "XL6", null, string.Empty, 1010 },
                    { 2912, "S_PRESSO", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "S-Presso", null, string.Empty, 1010 },
                    { 3101, "D_MAX", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "D-Max", null, string.Empty, 1012 },
                    { 3102, "MU_X", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "MU-X", null, string.Empty, 1012 },
                    { 3103, "N_SERIES", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "N-Series", null, string.Empty, 1012 },
                    { 3104, "F_SERIES", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "F-Series", null, string.Empty, 1012 },
                    { 3201, "KWID", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Kwid", null, string.Empty, 1013 },
                    { 3202, "CLIO", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Clio", null, string.Empty, 1013 },
                    { 3203, "CAPTUR", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Captur", null, string.Empty, 1013 },
                    { 3204, "DUSTER", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Duster", null, string.Empty, 1013 },
                    { 3205, "KIGER", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Kiger", null, string.Empty, 1013 },
                    { 3206, "TRIBER", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Triber", null, string.Empty, 1013 },
                    { 3301, "AMAZE", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Amaze", null, string.Empty, 1014 },
                    { 3302, "BALLADE", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Ballade", null, string.Empty, 1014 },
                    { 3303, "CIVIC", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Civic", null, string.Empty, 1014 },
                    { 3304, "ACCORD", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Accord", null, string.Empty, 1014 },
                    { 3305, "BR_V", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "BR-V", null, string.Empty, 1014 },
                    { 3306, "CR_V", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "CR-V", null, string.Empty, 1014 },
                    { 3307, "HR_V", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "HR-V", null, string.Empty, 1014 },
                    { 3401, "ASX", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "ASX", null, string.Empty, 1015 },
                    { 3402, "ECLIPSE_CROSS", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Eclipse Cross", null, string.Empty, 1015 },
                    { 3403, "OUTLANDER", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Outlander", null, string.Empty, 1015 },
                    { 3404, "PAJERO_SPORT", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Pajero Sport", null, string.Empty, 1015 },
                    { 3405, "TRITON", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Triton", null, string.Empty, 1015 },
                    { 3406, "XPANDER", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Xpander", null, string.Empty, 1015 },
                    { 3501, "208", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "208", null, string.Empty, 1016 },
                    { 3502, "2008", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "2008", null, string.Empty, 1016 },
                    { 3503, "3008", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "3008", null, string.Empty, 1016 },
                    { 3504, "5008", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "5008", null, string.Empty, 1016 },
                    { 3505, "PARTNER", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Partner", null, string.Empty, 1016 },
                    { 3601, "CORSA", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Corsa", null, string.Empty, 1017 },
                    { 3602, "ASTRA", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Astra", null, string.Empty, 1017 },
                    { 3603, "CROSSLAND", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Crossland", null, string.Empty, 1017 },
                    { 3604, "GRANDLAND", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Grandland", null, string.Empty, 1017 },
                    { 3701, "JOLION", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Jolion", null, string.Empty, 1018 },
                    { 3702, "H6", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "H6", null, string.Empty, 1018 },
                    { 3703, "H9", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "H9", null, string.Empty, 1018 },
                    { 3704, "H2", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "H2", null, string.Empty, 1018 },
                    { 3801, "P_SERIES", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "P-Series", null, string.Empty, 1019 },
                    { 3802, "STEED", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Steed", null, string.Empty, 1019 },
                    { 3803, "TANK_300", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Tank 300", null, string.Empty, 1019 },
                    { 3804, "ORA", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Ora", null, string.Empty, 1019 },
                    { 3901, "TIGGO_4_PRO", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Tiggo 4 Pro", null, string.Empty, 1020 },
                    { 3902, "TIGGO_7_PRO", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Tiggo 7 Pro", null, string.Empty, 1020 },
                    { 3903, "TIGGO_8_PRO", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Tiggo 8 Pro", null, string.Empty, 1020 },
                    { 3904, "TIGGO_CROSS", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Tiggo Cross", null, string.Empty, 1020 },
                    { 4001, "SCORPIO_N", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Scorpio-N", null, string.Empty, 1021 },
                    { 4002, "XUV300", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "XUV300", null, string.Empty, 1021 },
                    { 4003, "XUV700", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "XUV700", null, string.Empty, 1021 },
                    { 4004, "PIK_UP", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Pik Up", null, string.Empty, 1021 },
                    { 4005, "BOLERO", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Bolero", null, string.Empty, 1021 },
                    { 4101, "500", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "500", null, string.Empty, 1022 },
                    { 4102, "TIPO", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Tipo", null, string.Empty, 1022 },
                    { 4103, "PANDA", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Panda", null, string.Empty, 1022 },
                    { 4104, "DOBLO", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Doblo", null, string.Empty, 1022 },
                    { 4201, "RENEGADE", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Renegade", null, string.Empty, 1023 },
                    { 4202, "COMPASS", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Compass", null, string.Empty, 1023 },
                    { 4203, "CHEROKEE", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Cherokee", null, string.Empty, 1023 },
                    { 4204, "GRAND_CHEROKEE", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Grand Cherokee", null, string.Empty, 1023 },
                    { 4205, "WRANGLER", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Wrangler", null, string.Empty, 1023 },
                    { 4301, "XC40", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "XC40", null, string.Empty, 1024 },
                    { 4302, "XC60", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "XC60", null, string.Empty, 1024 },
                    { 4303, "XC90", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "XC90", null, string.Empty, 1024 },
                    { 4304, "S60", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "S60", null, string.Empty, 1024 },
                    { 4305, "S90", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "S90", null, string.Empty, 1024 },
                    { 4401, "IS", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "IS", null, string.Empty, 1025 },
                    { 4402, "ES", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "ES", null, string.Empty, 1025 },
                    { 4403, "NX", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "NX", null, string.Empty, 1025 },
                    { 4404, "RX", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "RX", null, string.Empty, 1025 },
                    { 4405, "LX", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "LX", null, string.Empty, 1025 },
                });

            migrationBuilder.InsertData(
                table: "VehicleModelBodyType",
                columns: new[] { "Id", "BodyTypeId", "CreatedDate", "CreatedUser", "IsActive", "UpdatedDate", "UpdatedUser", "VehicleModelId" },
                values: new object[,]
                {
                    { 6115, 5002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3001 },
                    { 6116, 5001, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3001 },
                    { 6117, 5002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3002 },
                    { 6118, 5001, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3002 },
                    { 6119, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3003 },
                    { 6120, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3004 },
                    { 6121, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3005 },
                    { 6122, 5004, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3006 },
                    { 6001, 5001, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2001 },
                    { 6002, 5002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2001 },
                    { 6003, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2002 },
                    { 6004, 5004, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2003 },
                    { 6005, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2004 },
                    { 6006, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2005 },
                    { 6007, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2006 },
                    { 6008, 5002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2007 },
                    { 6009, 5005, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2008 },
                    { 6010, 5006, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2008 },
                    { 6011, 5002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2101 },
                    { 6012, 5001, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2101 },
                    { 6013, 5002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2102 },
                    { 6014, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2103 },
                    { 6015, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2104 },
                    { 6016, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2105 },
                    { 6017, 5004, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2106 },
                    { 6018, 5007, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2107 },
                    { 6019, 5006, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2107 },
                    { 6020, 5005, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2108 },
                    { 6021, 5004, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2201 },
                    { 6022, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2202 },
                    { 6023, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2203 },
                    { 6024, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2204 },
                    { 6025, 5008, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2205 },
                    { 6026, 5009, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2205 },
                    { 6027, 5006, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2206 },
                    { 6028, 5005, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2206 },
                    { 6029, 5002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2301 },
                    { 6030, 5008, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2302 },
                    { 6031, 5010, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2302 },
                    { 6032, 5001, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2303 },
                    { 6033, 5011, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2303 },
                    { 6034, 5008, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2304 },
                    { 6035, 5010, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2304 },
                    { 6036, 5009, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2304 },
                    { 6037, 5001, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2305 },
                    { 6038, 5011, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2305 },
                    { 6039, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2306 },
                    { 6040, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2307 },
                    { 6041, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2308 },
                    { 6042, 5008, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2309 },
                    { 6043, 5001, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2310 },
                    { 6044, 5011, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2310 },
                    { 6045, 5008, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2311 },
                    { 6046, 5009, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2311 },
                    { 6047, 5002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2401 },
                    { 6048, 5001, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2401 },
                    { 6049, 5001, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2402 },
                    { 6050, 5008, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2402 },
                    { 6051, 5009, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2402 },
                    { 6052, 5001, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2403 },
                    { 6053, 5012, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2403 },
                    { 6054, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2404 },
                    { 6055, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2405 },
                    { 6056, 5013, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2405 },
                    { 6057, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2406 },
                    { 6058, 5013, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2406 },
                    { 6059, 5006, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2407 },
                    { 6060, 5005, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2407 },
                    { 6061, 5006, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2408 },
                    { 6062, 5005, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2408 },
                    { 6063, 5002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2501 },
                    { 6064, 5002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2502 },
                    { 6065, 5001, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2502 },
                    { 6066, 5001, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2503 },
                    { 6067, 5014, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2503 },
                    { 6068, 5008, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2504 },
                    { 6069, 5015, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2504 },
                    { 6070, 5009, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2504 },
                    { 6071, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2505 },
                    { 6072, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2506 },
                    { 6073, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2507 },
                    { 6074, 5002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2508 },
                    { 6075, 5001, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2508 },
                    { 6076, 5002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2601 },
                    { 6077, 5002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2602 },
                    { 6078, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2603 },
                    { 6079, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2604 },
                    { 6080, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2605 },
                    { 6081, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2606 },
                    { 6082, 5005, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2607 },
                    { 6083, 5006, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2607 },
                    { 6084, 5002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2701 },
                    { 6085, 5002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2702 },
                    { 6086, 5001, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2702 },
                    { 6087, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2703 },
                    { 6088, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2704 },
                    { 6089, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2705 },
                    { 6090, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2706 },
                    { 6091, 5007, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2707 },
                    { 6092, 5002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2801 },
                    { 6093, 5001, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2802 },
                    { 6094, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2803 },
                    { 6095, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2804 },
                    { 6096, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2805 },
                    { 6097, 5004, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2806 },
                    { 6098, 5004, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2807 },
                    { 6099, 5006, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2808 },
                    { 6100, 5005, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2808 },
                    { 6101, 5002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2901 },
                    { 6102, 5002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2902 },
                    { 6103, 5002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2903 },
                    { 6104, 5001, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2904 },
                    { 6105, 5002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2905 },
                    { 6106, 5016, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2905 },
                    { 6107, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2906 },
                    { 6108, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2907 },
                    { 6109, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2908 },
                    { 6110, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2909 },
                    { 6111, 5007, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2910 },
                    { 6112, 5007, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2911 },
                    { 6113, 5002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2912 },
                    { 6114, 5016, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 2912 },
                    { 6123, 5004, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3101 },
                    { 6124, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3102 },
                    { 6125, 5017, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3103 },
                    { 6126, 5017, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3104 },
                    { 6127, 5002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3201 },
                    { 6128, 5002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3202 },
                    { 6129, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3203 },
                    { 6130, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3204 },
                    { 6131, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3205 },
                    { 6132, 5007, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3206 },
                    { 6133, 5001, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3301 },
                    { 6134, 5001, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3302 },
                    { 6135, 5001, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3303 },
                    { 6136, 5002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3303 },
                    { 6137, 5001, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3304 },
                    { 6138, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3305 },
                    { 6139, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3306 },
                    { 6140, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3307 },
                    { 6141, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3401 },
                    { 6142, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3402 },
                    { 6143, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3403 },
                    { 6144, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3404 },
                    { 6145, 5004, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3405 },
                    { 6146, 5007, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3406 },
                    { 6147, 5002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3501 },
                    { 6148, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3502 },
                    { 6149, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3503 },
                    { 6150, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3504 },
                    { 6151, 5006, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3505 },
                    { 6152, 5002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3601 },
                    { 6153, 5002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3602 },
                    { 6154, 5001, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3602 },
                    { 6155, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3603 },
                    { 6156, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3604 },
                    { 6157, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3701 },
                    { 6158, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3702 },
                    { 6159, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3703 },
                    { 6160, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3704 },
                    { 6161, 5004, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3801 },
                    { 6162, 5004, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3802 },
                    { 6163, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3803 },
                    { 6164, 5002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3804 },
                    { 6165, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3901 },
                    { 6166, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3902 },
                    { 6167, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3903 },
                    { 6168, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 3904 },
                    { 6169, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 4001 },
                    { 6170, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 4002 },
                    { 6171, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 4003 },
                    { 6172, 5004, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 4004 },
                    { 6173, 5004, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 4005 },
                    { 6174, 5002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 4101 },
                    { 6175, 5001, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 4102 },
                    { 6176, 5002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 4102 },
                    { 6177, 5002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 4103 },
                    { 6178, 5006, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 4104 },
                    { 6179, 5007, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 4104 },
                    { 6180, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 4201 },
                    { 6181, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 4202 },
                    { 6182, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 4203 },
                    { 6183, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 4204 },
                    { 6184, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 4205 },
                    { 6185, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 4301 },
                    { 6186, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 4302 },
                    { 6187, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 4303 },
                    { 6188, 5001, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 4304 },
                    { 6189, 5001, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 4305 },
                    { 6190, 5001, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 4401 },
                    { 6191, 5001, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 4402 },
                    { 6192, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 4403 },
                    { 6193, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 4404 },
                    { 6194, 5003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, null, string.Empty, 4405 },
                });

            migrationBuilder.CreateIndex(
                name: "IX_VehicleManufacturer_CountryId",
                table: "VehicleManufacturer",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_BodyType_Code",
                table: "BodyType",
                column: "Code",
                unique: true,
                filter: "[Code] <> ''");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleModelBodyType_BodyTypeId",
                table: "VehicleModelBodyType",
                column: "BodyTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleModelBodyType_VehicleModelId",
                table: "VehicleModelBodyType",
                column: "VehicleModelId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleModelBodyType_VehicleModelId_BodyTypeId",
                table: "VehicleModelBodyType",
                columns: new[] { "VehicleModelId", "BodyTypeId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleManufacturer_Countries_CountryId",
                table: "VehicleManufacturer",
                column: "CountryId",
                principalTable: "Countries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VehicleManufacturer_Countries_CountryId",
                table: "VehicleManufacturer");

            migrationBuilder.DropTable(
                name: "VehicleModelBodyType");

            migrationBuilder.DropTable(
                name: "BodyType");

            migrationBuilder.DropIndex(
                name: "IX_VehicleManufacturer_CountryId",
                table: "VehicleManufacturer");

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 1011);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2001);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2002);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2003);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2004);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2005);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2006);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2007);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2008);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2101);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2102);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2103);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2104);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2105);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2106);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2107);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2108);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2201);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2202);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2203);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2204);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2205);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2206);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2301);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2302);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2303);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2304);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2305);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2306);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2307);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2308);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2309);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2310);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2311);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2401);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2402);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2403);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2404);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2405);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2406);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2407);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2408);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2501);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2502);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2503);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2504);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2505);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2506);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2507);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2508);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2601);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2602);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2603);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2604);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2605);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2606);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2607);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2701);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2702);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2703);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2704);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2705);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2706);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2707);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2801);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2802);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2803);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2804);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2805);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2806);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2807);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2808);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2901);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2902);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2903);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2904);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2905);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2906);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2907);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2908);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2909);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2910);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2911);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2912);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3101);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3102);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3103);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3104);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3201);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3202);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3203);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3204);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3205);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3206);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3301);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3302);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3303);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3304);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3305);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3306);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3307);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3401);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3402);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3403);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3404);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3405);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3406);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3501);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3502);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3503);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3504);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3505);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3601);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3602);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3603);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3604);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3701);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3702);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3703);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3704);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3801);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3802);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3803);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3804);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3901);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3902);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3903);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3904);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 4001);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 4002);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 4003);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 4004);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 4005);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 4101);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 4102);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 4103);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 4104);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 4201);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 4202);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 4203);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 4204);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 4205);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 4301);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 4302);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 4303);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 4304);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 4305);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 4401);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 4402);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 4403);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 4404);

            migrationBuilder.DeleteData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 4405);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 1001);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 1002);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 1003);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 1004);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 1005);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 1006);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 1007);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 1008);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 1009);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 1010);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 1012);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 1013);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 1014);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 1015);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 1016);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 1017);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 1018);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 1019);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 1020);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 1021);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 1022);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 1023);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 1024);

            migrationBuilder.DeleteData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 1025);

            migrationBuilder.DropColumn(
                name: "CountryId",
                table: "VehicleManufacturer");

            migrationBuilder.InsertData(
                table: "VehicleManufacturer",
                columns: new[] { "Id", "Code", "CreatedDate", "CreatedUser", "IsActive", "Name", "UpdatedDate", "UpdatedUser" },
                values: new object[,]
                {
                    { 2001, "TOYOTA", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Toyota", null, string.Empty },
                    { 2002, "VOLKSWAGEN", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Volkswagen", null, string.Empty },
                    { 2003, "FORD", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Ford", null, string.Empty },
                    { 2004, "NISSAN", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Nissan", null, string.Empty },
                    { 2005, "HYUNDAI", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Hyundai", null, string.Empty },
                    { 2006, "KIA", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Kia", null, string.Empty },
                    { 2007, "BMW", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "BMW", null, string.Empty },
                    { 2008, "MERCEDES_BENZ", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Mercedes-Benz", null, string.Empty },
                    { 2009, "AUDI", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Audi", null, string.Empty },
                    { 2010, "ISUZU", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Isuzu", null, string.Empty },
                    { 2011, "SUZUKI", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Suzuki", null, string.Empty },
                    { 2012, "RENAULT", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Renault", null, string.Empty },
                    { 2013, "MAZDA", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Mazda", null, string.Empty },
                    { 2014, "CHEVROLET", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Chevrolet", null, string.Empty },
                    { 2015, "JEEP", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Jeep", null, string.Empty },
                    { 2016, "LAND_ROVER", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Land Rover", null, string.Empty },
                    { 2017, "VOLVO", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Volvo", null, string.Empty },
                    { 2018, "PEUGEOT", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Peugeot", null, string.Empty },
                    { 2019, "CITROEN", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Citroen", null, string.Empty },
                    { 2020, "FIAT", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Fiat", null, string.Empty },
                });

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3001,
                columns: new[] { "Code", "Name", "VehicleManufacturerId" },
                values: new object[] { "COROLLA", "Corolla", 2001 });

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3002,
                columns: new[] { "Code", "Name", "VehicleManufacturerId" },
                values: new object[] { "HILUX", "Hilux", 2001 });

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3003,
                columns: new[] { "Code", "Name", "VehicleManufacturerId" },
                values: new object[] { "FORTUNER", "Fortuner", 2001 });

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3004,
                columns: new[] { "Code", "Name", "VehicleManufacturerId" },
                values: new object[] { "POLO_VIVO", "Polo Vivo", 2002 });

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3005,
                columns: new[] { "Code", "Name", "VehicleManufacturerId" },
                values: new object[] { "GOLF_GTI", "Golf GTI", 2002 });

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3006,
                columns: new[] { "Code", "Name", "VehicleManufacturerId" },
                values: new object[] { "TIGUAN", "Tiguan", 2002 });

            migrationBuilder.InsertData(
                table: "VehicleModel",
                columns: new[] { "Id", "Code", "CreatedDate", "CreatedUser", "IsActive", "Name", "UpdatedDate", "UpdatedUser", "VehicleManufacturerId" },
                values: new object[,]
                {
                    { 3007, "RANGER", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Ranger", null, string.Empty, 2003 },
                    { 3008, "FOCUS", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Focus", null, string.Empty, 2003 },
                    { 3009, "EVEREST", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Everest", null, string.Empty, 2003 },
                    { 3010, "NP200", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "NP200", null, string.Empty, 2004 },
                    { 3011, "NAVARA", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Navara", null, string.Empty, 2004 },
                    { 3012, "X_TRAIL", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "X-Trail", null, string.Empty, 2004 },
                    { 3013, "I20", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "i20", null, string.Empty, 2005 },
                    { 3014, "TUCSON", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Tucson", null, string.Empty, 2005 },
                    { 3015, "CRETA", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Creta", null, string.Empty, 2005 },
                    { 3016, "RIO", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Rio", null, string.Empty, 2006 },
                    { 3017, "SPORTAGE", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Sportage", null, string.Empty, 2006 },
                    { 3018, "SELTOS", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Seltos", null, string.Empty, 2006 },
                    { 3019, "3_SERIES", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "3 Series", null, string.Empty, 2007 },
                    { 3020, "X3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "X3", null, string.Empty, 2007 },
                    { 3021, "M4", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "M4", null, string.Empty, 2007 },
                    { 3022, "C_CLASS", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "C-Class", null, string.Empty, 2008 },
                    { 3023, "E_CLASS", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "E-Class", null, string.Empty, 2008 },
                    { 3024, "GLE", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "GLE", null, string.Empty, 2008 },
                });
        }
    }
}
