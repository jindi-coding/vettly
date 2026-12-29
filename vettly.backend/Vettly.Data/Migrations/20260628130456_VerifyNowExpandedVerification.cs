// <copyright file="20260628130456_VerifyNowExpandedVerification.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class VerifyNowExpandedVerification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProviderMode",
                table: "VerificationRequest",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ProviderRemainingCredits",
                table: "VerificationRequest",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProviderReportType",
                table: "VerificationRequest",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DirectorFirstName",
                table: "EmployerProfile",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<bool>(
                name: "DirectorHasSouthAfricanId",
                table: "EmployerProfile",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "DirectorIdentityNumber",
                table: "EmployerProfile",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<string>(
                name: "DirectorLastName",
                table: "EmployerProfile",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<string>(
                name: "DirectorPassportNumber",
                table: "EmployerProfile",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<string>(
                name: "PassportNumber",
                table: "EmployerProfile",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.CreateIndex(
                name: "IX_VerificationRequest_ProviderRequestId",
                table: "VerificationRequest",
                column: "ProviderRequestId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_VerificationRequest_ProviderRequestId",
                table: "VerificationRequest");

            migrationBuilder.DropColumn(
                name: "ProviderMode",
                table: "VerificationRequest");

            migrationBuilder.DropColumn(
                name: "ProviderRemainingCredits",
                table: "VerificationRequest");

            migrationBuilder.DropColumn(
                name: "ProviderReportType",
                table: "VerificationRequest");

            migrationBuilder.DropColumn(
                name: "DirectorFirstName",
                table: "EmployerProfile");

            migrationBuilder.DropColumn(
                name: "DirectorHasSouthAfricanId",
                table: "EmployerProfile");

            migrationBuilder.DropColumn(
                name: "DirectorIdentityNumber",
                table: "EmployerProfile");

            migrationBuilder.DropColumn(
                name: "DirectorLastName",
                table: "EmployerProfile");

            migrationBuilder.DropColumn(
                name: "DirectorPassportNumber",
                table: "EmployerProfile");

            migrationBuilder.DropColumn(
                name: "PassportNumber",
                table: "EmployerProfile");
        }
    }
}
