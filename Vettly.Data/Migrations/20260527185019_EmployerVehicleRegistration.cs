// <copyright file="20260527185019_EmployerVehicleRegistration.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class EmployerVehicleRegistration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "VehicleModel",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "VehicleModel",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "VehicleManufacturer",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "VehicleManufacturer",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AlterColumn<string>(
                name: "LicensePlate",
                table: "Vehicle",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Color",
                table: "Vehicle",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "EmployerProfileId",
                table: "Vehicle",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2001,
                column: "Code",
                value: "TOYOTA");

            migrationBuilder.UpdateData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2002,
                column: "Code",
                value: "VOLKSWAGEN");

            migrationBuilder.UpdateData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2003,
                column: "Code",
                value: "FORD");

            migrationBuilder.UpdateData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2004,
                column: "Code",
                value: "NISSAN");

            migrationBuilder.UpdateData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2005,
                column: "Code",
                value: "HYUNDAI");

            migrationBuilder.UpdateData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2006,
                column: "Code",
                value: "KIA");

            migrationBuilder.UpdateData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2007,
                column: "Code",
                value: "BMW");

            migrationBuilder.UpdateData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2008,
                column: "Code",
                value: "MERCEDES_BENZ");

            migrationBuilder.UpdateData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2009,
                column: "Code",
                value: "AUDI");

            migrationBuilder.UpdateData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2010,
                column: "Code",
                value: "ISUZU");

            migrationBuilder.UpdateData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2011,
                column: "Code",
                value: "SUZUKI");

            migrationBuilder.UpdateData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2012,
                column: "Code",
                value: "RENAULT");

            migrationBuilder.UpdateData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2013,
                column: "Code",
                value: "MAZDA");

            migrationBuilder.UpdateData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2014,
                column: "Code",
                value: "CHEVROLET");

            migrationBuilder.UpdateData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2015,
                column: "Code",
                value: "JEEP");

            migrationBuilder.UpdateData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2016,
                column: "Code",
                value: "LAND_ROVER");

            migrationBuilder.UpdateData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2017,
                column: "Code",
                value: "VOLVO");

            migrationBuilder.UpdateData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2018,
                column: "Code",
                value: "PEUGEOT");

            migrationBuilder.UpdateData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2019,
                column: "Code",
                value: "CITROEN");

            migrationBuilder.UpdateData(
                table: "VehicleManufacturer",
                keyColumn: "Id",
                keyValue: 2020,
                column: "Code",
                value: "FIAT");

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3001,
                columns: new[] { "Code", "IsActive" },
                values: new object[] { "COROLLA", true });

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3002,
                columns: new[] { "Code", "IsActive" },
                values: new object[] { "HILUX", true });

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3003,
                columns: new[] { "Code", "IsActive" },
                values: new object[] { "FORTUNER", true });

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3004,
                columns: new[] { "Code", "IsActive" },
                values: new object[] { "POLO_VIVO", true });

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3005,
                columns: new[] { "Code", "IsActive" },
                values: new object[] { "GOLF_GTI", true });

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3006,
                columns: new[] { "Code", "IsActive" },
                values: new object[] { "TIGUAN", true });

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3007,
                columns: new[] { "Code", "IsActive" },
                values: new object[] { "RANGER", true });

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3008,
                columns: new[] { "Code", "IsActive" },
                values: new object[] { "FOCUS", true });

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3009,
                columns: new[] { "Code", "IsActive" },
                values: new object[] { "EVEREST", true });

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3010,
                columns: new[] { "Code", "IsActive" },
                values: new object[] { "NP200", true });

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3011,
                columns: new[] { "Code", "IsActive" },
                values: new object[] { "NAVARA", true });

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3012,
                columns: new[] { "Code", "IsActive" },
                values: new object[] { "X_TRAIL", true });

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3013,
                columns: new[] { "Code", "IsActive" },
                values: new object[] { "I20", true });

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3014,
                columns: new[] { "Code", "IsActive" },
                values: new object[] { "TUCSON", true });

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3015,
                columns: new[] { "Code", "IsActive" },
                values: new object[] { "CRETA", true });

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3016,
                columns: new[] { "Code", "IsActive" },
                values: new object[] { "RIO", true });

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3017,
                columns: new[] { "Code", "IsActive" },
                values: new object[] { "SPORTAGE", true });

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3018,
                columns: new[] { "Code", "IsActive" },
                values: new object[] { "SELTOS", true });

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3019,
                columns: new[] { "Code", "IsActive" },
                values: new object[] { "3_SERIES", true });

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3020,
                columns: new[] { "Code", "IsActive" },
                values: new object[] { "X3", true });

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3021,
                columns: new[] { "Code", "IsActive" },
                values: new object[] { "M4", true });

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3022,
                columns: new[] { "Code", "IsActive" },
                values: new object[] { "C_CLASS", true });

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3023,
                columns: new[] { "Code", "IsActive" },
                values: new object[] { "E_CLASS", true });

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3024,
                columns: new[] { "Code", "IsActive" },
                values: new object[] { "GLE", true });

            migrationBuilder.CreateIndex(
                name: "IX_VehicleModel_VehicleManufacturerId_Code",
                table: "VehicleModel",
                columns: new[] { "VehicleManufacturerId", "Code" },
                unique: true,
                filter: "[Code] <> ''");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleManufacturer_Code",
                table: "VehicleManufacturer",
                column: "Code",
                unique: true,
                filter: "[Code] <> ''");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicle_EmployerProfileId",
                table: "Vehicle",
                column: "EmployerProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicle_EmployerProfileId_LicensePlate",
                table: "Vehicle",
                columns: new[] { "EmployerProfileId", "LicensePlate" },
                unique: true,
                filter: "[EmployerProfileId] IS NOT NULL AND [IsActive] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicle_LicensePlate",
                table: "Vehicle",
                column: "LicensePlate");

            migrationBuilder.AddForeignKey(
                name: "FK_Vehicle_EmployerProfile_EmployerProfileId",
                table: "Vehicle",
                column: "EmployerProfileId",
                principalTable: "EmployerProfile",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Vehicle_EmployerProfile_EmployerProfileId",
                table: "Vehicle");

            migrationBuilder.DropIndex(
                name: "IX_VehicleModel_VehicleManufacturerId_Code",
                table: "VehicleModel");

            migrationBuilder.DropIndex(
                name: "IX_VehicleManufacturer_Code",
                table: "VehicleManufacturer");

            migrationBuilder.DropIndex(
                name: "IX_Vehicle_EmployerProfileId",
                table: "Vehicle");

            migrationBuilder.DropIndex(
                name: "IX_Vehicle_EmployerProfileId_LicensePlate",
                table: "Vehicle");

            migrationBuilder.DropIndex(
                name: "IX_Vehicle_LicensePlate",
                table: "Vehicle");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "VehicleModel");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "VehicleManufacturer");

            migrationBuilder.DropColumn(
                name: "EmployerProfileId",
                table: "Vehicle");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "VehicleModel",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(120)",
                oldMaxLength: 120);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "VehicleManufacturer",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(120)",
                oldMaxLength: 120);

            migrationBuilder.AlterColumn<string>(
                name: "LicensePlate",
                table: "Vehicle",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Color",
                table: "Vehicle",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3001,
                column: "IsActive",
                value: false);

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3002,
                column: "IsActive",
                value: false);

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3003,
                column: "IsActive",
                value: false);

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3004,
                column: "IsActive",
                value: false);

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3005,
                column: "IsActive",
                value: false);

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3006,
                column: "IsActive",
                value: false);

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3007,
                column: "IsActive",
                value: false);

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3008,
                column: "IsActive",
                value: false);

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3009,
                column: "IsActive",
                value: false);

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3010,
                column: "IsActive",
                value: false);

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3011,
                column: "IsActive",
                value: false);

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3012,
                column: "IsActive",
                value: false);

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3013,
                column: "IsActive",
                value: false);

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3014,
                column: "IsActive",
                value: false);

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3015,
                column: "IsActive",
                value: false);

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3016,
                column: "IsActive",
                value: false);

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3017,
                column: "IsActive",
                value: false);

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3018,
                column: "IsActive",
                value: false);

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3019,
                column: "IsActive",
                value: false);

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3020,
                column: "IsActive",
                value: false);

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3021,
                column: "IsActive",
                value: false);

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3022,
                column: "IsActive",
                value: false);

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3023,
                column: "IsActive",
                value: false);

            migrationBuilder.UpdateData(
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3024,
                column: "IsActive",
                value: false);
        }
    }
}
