// <copyright file="20260525223540_Phase4EmployerFoundationCompanyProfiles.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class Phase4EmployerFoundationCompanyProfiles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "CompanyName",
                table: "EmployerProfile",
                type: "nvarchar(160)",
                maxLength: 160,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "AddressLine1",
                table: "EmployerProfile",
                type: "nvarchar(160)",
                maxLength: 160,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<string>(
                name: "AddressLine2",
                table: "EmployerProfile",
                type: "nvarchar(160)",
                maxLength: 160,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "EmployerProfile",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<string>(
                name: "CompanyDescription",
                table: "EmployerProfile",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<string>(
                name: "CompanyEmail",
                table: "EmployerProfile",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<string>(
                name: "CompanyPhone",
                table: "EmployerProfile",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<DateTime>(
                name: "CompanyProfileCompletedAt",
                table: "EmployerProfile",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "HiringAccessGrantedAt",
                table: "EmployerProfile",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LifecycleStatus",
                table: "EmployerProfile",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "PostalCode",
                table: "EmployerProfile",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<string>(
                name: "Province",
                table: "EmployerProfile",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<DateTime>(
                name: "RegisteredAt",
                table: "EmployerProfile",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<string>(
                name: "RegistrationNumber",
                table: "EmployerProfile",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<DateTime>(
                name: "SubscriptionEligibleAt",
                table: "EmployerProfile",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VatNumber",
                table: "EmployerProfile",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<string>(
                name: "WebsiteUrl",
                table: "EmployerProfile",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.CreateIndex(
                name: "IX_Profile_IsVisible",
                table: "Profile",
                column: "IsVisible");

            migrationBuilder.CreateIndex(
                name: "IX_EmployerProfile_LifecycleStatus",
                table: "EmployerProfile",
                column: "LifecycleStatus");

            migrationBuilder.CreateIndex(
                name: "IX_EmployerProfile_SubscriptionTier",
                table: "EmployerProfile",
                column: "SubscriptionTier");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Profile_IsVisible",
                table: "Profile");

            migrationBuilder.DropIndex(
                name: "IX_EmployerProfile_LifecycleStatus",
                table: "EmployerProfile");

            migrationBuilder.DropIndex(
                name: "IX_EmployerProfile_SubscriptionTier",
                table: "EmployerProfile");

            migrationBuilder.DropColumn(
                name: "AddressLine1",
                table: "EmployerProfile");

            migrationBuilder.DropColumn(
                name: "AddressLine2",
                table: "EmployerProfile");

            migrationBuilder.DropColumn(
                name: "City",
                table: "EmployerProfile");

            migrationBuilder.DropColumn(
                name: "CompanyDescription",
                table: "EmployerProfile");

            migrationBuilder.DropColumn(
                name: "CompanyEmail",
                table: "EmployerProfile");

            migrationBuilder.DropColumn(
                name: "CompanyPhone",
                table: "EmployerProfile");

            migrationBuilder.DropColumn(
                name: "CompanyProfileCompletedAt",
                table: "EmployerProfile");

            migrationBuilder.DropColumn(
                name: "HiringAccessGrantedAt",
                table: "EmployerProfile");

            migrationBuilder.DropColumn(
                name: "LifecycleStatus",
                table: "EmployerProfile");

            migrationBuilder.DropColumn(
                name: "PostalCode",
                table: "EmployerProfile");

            migrationBuilder.DropColumn(
                name: "Province",
                table: "EmployerProfile");

            migrationBuilder.DropColumn(
                name: "RegisteredAt",
                table: "EmployerProfile");

            migrationBuilder.DropColumn(
                name: "RegistrationNumber",
                table: "EmployerProfile");

            migrationBuilder.DropColumn(
                name: "SubscriptionEligibleAt",
                table: "EmployerProfile");

            migrationBuilder.DropColumn(
                name: "VatNumber",
                table: "EmployerProfile");

            migrationBuilder.DropColumn(
                name: "WebsiteUrl",
                table: "EmployerProfile");

            migrationBuilder.AlterColumn<string>(
                name: "CompanyName",
                table: "EmployerProfile",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(160)",
                oldMaxLength: 160);
        }
    }
}
