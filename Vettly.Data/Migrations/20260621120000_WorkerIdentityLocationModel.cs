// <copyright file="20260621120000_WorkerIdentityLocationModel.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class WorkerIdentityLocationModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CurrentCountryId",
                table: "Profile",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "HasSouthAfricanId",
                table: "Profile",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "WorkCountryId",
                table: "Profile",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CheckType",
                table: "VerificationRequest",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BiometricReferenceHash",
                table: "VerificationRequest",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpiresAt",
                table: "VerificationRequest",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IdentityLast4",
                table: "VerificationRequest",
                type: "nvarchar(4)",
                maxLength: 4,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NormalizedIdentityHash",
                table: "VerificationRequest",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProviderStatus",
                table: "VerificationRequest",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "VerifiedAt",
                table: "VerificationRequest",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HasSouthAfricanId",
                table: "EmployerProfile",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "IdentityNumber",
                table: "EmployerProfile",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.CreateIndex(
                name: "IX_Profile_CurrentCountryId",
                table: "Profile",
                column: "CurrentCountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Profile_WorkCountryId",
                table: "Profile",
                column: "WorkCountryId");

            migrationBuilder.DropIndex(
                name: "IX_VerificationRequest_IdempotencyKey",
                table: "VerificationRequest");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationRequest_CheckType",
                table: "VerificationRequest",
                column: "CheckType");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationRequest_BiometricReferenceHash",
                table: "VerificationRequest",
                column: "BiometricReferenceHash");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationRequest_NormalizedIdentityHash",
                table: "VerificationRequest",
                column: "NormalizedIdentityHash");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationRequest_IdempotencyKey",
                table: "VerificationRequest",
                column: "IdempotencyKey",
                unique: true,
                filter: "[IdempotencyKey] <> ''");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationRequest_SubjectType_SubjectId_CheckType_NormalizedIdentityHash_BiometricReferenceHash_Status",
                table: "VerificationRequest",
                columns: new[] { "SubjectType", "SubjectId", "CheckType", "NormalizedIdentityHash", "BiometricReferenceHash", "Status" },
                unique: true,
                filter: "[Status] IN (0, 6, 7)");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationRequest_SubjectType_SubjectId_CheckType_NormalizedIdentityHash_Status_ExpiresAt",
                table: "VerificationRequest",
                columns: new[] { "SubjectType", "SubjectId", "CheckType", "NormalizedIdentityHash", "Status", "ExpiresAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Profile_CurrentCountryId",
                table: "Profile");

            migrationBuilder.DropIndex(
                name: "IX_Profile_WorkCountryId",
                table: "Profile");

            migrationBuilder.DropIndex(
                name: "IX_VerificationRequest_CheckType",
                table: "VerificationRequest");

            migrationBuilder.DropIndex(
                name: "IX_VerificationRequest_BiometricReferenceHash",
                table: "VerificationRequest");

            migrationBuilder.DropIndex(
                name: "IX_VerificationRequest_NormalizedIdentityHash",
                table: "VerificationRequest");

            migrationBuilder.DropIndex(
                name: "IX_VerificationRequest_IdempotencyKey",
                table: "VerificationRequest");

            migrationBuilder.DropIndex(
                name: "IX_VerificationRequest_SubjectType_SubjectId_CheckType_NormalizedIdentityHash_BiometricReferenceHash_Status",
                table: "VerificationRequest");

            migrationBuilder.DropIndex(
                name: "IX_VerificationRequest_SubjectType_SubjectId_CheckType_NormalizedIdentityHash_Status_ExpiresAt",
                table: "VerificationRequest");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationRequest_IdempotencyKey",
                table: "VerificationRequest",
                column: "IdempotencyKey");

            migrationBuilder.DropColumn(
                name: "CurrentCountryId",
                table: "Profile");

            migrationBuilder.DropColumn(
                name: "HasSouthAfricanId",
                table: "Profile");

            migrationBuilder.DropColumn(
                name: "WorkCountryId",
                table: "Profile");

            migrationBuilder.DropColumn(
                name: "CheckType",
                table: "VerificationRequest");

            migrationBuilder.DropColumn(
                name: "BiometricReferenceHash",
                table: "VerificationRequest");

            migrationBuilder.DropColumn(
                name: "ExpiresAt",
                table: "VerificationRequest");

            migrationBuilder.DropColumn(
                name: "IdentityLast4",
                table: "VerificationRequest");

            migrationBuilder.DropColumn(
                name: "NormalizedIdentityHash",
                table: "VerificationRequest");

            migrationBuilder.DropColumn(
                name: "ProviderStatus",
                table: "VerificationRequest");

            migrationBuilder.DropColumn(
                name: "VerifiedAt",
                table: "VerificationRequest");

            migrationBuilder.DropColumn(
                name: "HasSouthAfricanId",
                table: "EmployerProfile");

            migrationBuilder.DropColumn(
                name: "IdentityNumber",
                table: "EmployerProfile");
        }
    }
}
