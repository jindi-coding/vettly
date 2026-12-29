// <copyright file="20260528211354_EmployerOnboardingProfileFields.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class EmployerOnboardingProfileFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "EmployerProfile",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<string>(
                name: "CompanyAddress",
                table: "EmployerProfile",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<string>(
                name: "ContactPersonName",
                table: "EmployerProfile",
                type: "nvarchar(160)",
                maxLength: 160,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "EmployerProfile",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<int>(
                name: "EmployerType",
                table: "EmployerProfile",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "EmployerProfile",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "EmployerProfile",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "EmployerProfile",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<string>(
                name: "TaxNumber",
                table: "EmployerProfile",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.CreateIndex(
                name: "IX_ProfileOccupation_ProfileId",
                table: "ProfileOccupation",
                column: "ProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_Profile_FirstName",
                table: "Profile",
                column: "FirstName");

            migrationBuilder.CreateIndex(
                name: "IX_Profile_LastName",
                table: "Profile",
                column: "LastName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProfileOccupation_ProfileId",
                table: "ProfileOccupation");

            migrationBuilder.DropIndex(
                name: "IX_Profile_FirstName",
                table: "Profile");

            migrationBuilder.DropIndex(
                name: "IX_Profile_LastName",
                table: "Profile");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "EmployerProfile");

            migrationBuilder.DropColumn(
                name: "CompanyAddress",
                table: "EmployerProfile");

            migrationBuilder.DropColumn(
                name: "ContactPersonName",
                table: "EmployerProfile");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "EmployerProfile");

            migrationBuilder.DropColumn(
                name: "EmployerType",
                table: "EmployerProfile");

            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "EmployerProfile");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "EmployerProfile");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "EmployerProfile");

            migrationBuilder.DropColumn(
                name: "TaxNumber",
                table: "EmployerProfile");
        }
    }
}
