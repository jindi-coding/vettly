// <copyright file="20260530113909_VehicleUsageTypeExtensions.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class VehicleUsageTypeExtensions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "DepositRequired",
                table: "Vehicle",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "EHailingPlatform",
                table: "Vehicle",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HasInsuranceDoc",
                table: "Vehicle",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasLicenseDisk",
                table: "Vehicle",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasRoadworthyCert",
                table: "Vehicle",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasVehiclePhotos",
                table: "Vehicle",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "LoadCapacity",
                table: "Vehicle",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "LongDistance",
                table: "Vehicle",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PdpRequired",
                table: "Vehicle",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "RentalAmount",
                table: "Vehicle",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequiredLicenseCode",
                table: "Vehicle",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TruckType",
                table: "Vehicle",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UsageType",
                table: "Vehicle",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Vehicle_UsageType",
                table: "Vehicle",
                column: "UsageType");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Vehicle_UsageType",
                table: "Vehicle");

            migrationBuilder.DropColumn(
                name: "DepositRequired",
                table: "Vehicle");

            migrationBuilder.DropColumn(
                name: "EHailingPlatform",
                table: "Vehicle");

            migrationBuilder.DropColumn(
                name: "HasInsuranceDoc",
                table: "Vehicle");

            migrationBuilder.DropColumn(
                name: "HasLicenseDisk",
                table: "Vehicle");

            migrationBuilder.DropColumn(
                name: "HasRoadworthyCert",
                table: "Vehicle");

            migrationBuilder.DropColumn(
                name: "HasVehiclePhotos",
                table: "Vehicle");

            migrationBuilder.DropColumn(
                name: "LoadCapacity",
                table: "Vehicle");

            migrationBuilder.DropColumn(
                name: "LongDistance",
                table: "Vehicle");

            migrationBuilder.DropColumn(
                name: "PdpRequired",
                table: "Vehicle");

            migrationBuilder.DropColumn(
                name: "RentalAmount",
                table: "Vehicle");

            migrationBuilder.DropColumn(
                name: "RequiredLicenseCode",
                table: "Vehicle");

            migrationBuilder.DropColumn(
                name: "TruckType",
                table: "Vehicle");

            migrationBuilder.DropColumn(
                name: "UsageType",
                table: "Vehicle");
        }
    }
}
