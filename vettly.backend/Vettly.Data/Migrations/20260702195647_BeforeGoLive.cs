// <copyright file="20260702195647_BeforeGoLive.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class BeforeGoLive : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ActorUserId",
                table: "VerificationProviderLog",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<string>(
                name: "FailureReason",
                table: "VerificationProviderLog",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HttpStatusCode",
                table: "VerificationProviderLog",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProviderRequestId",
                table: "VerificationProviderLog",
                type: "nvarchar(160)",
                maxLength: 160,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProviderTransactionId",
                table: "VerificationProviderLog",
                type: "nvarchar(160)",
                maxLength: 160,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "RemainingCredits",
                table: "VerificationProviderLog",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "VerificationCheckConfiguration",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubjectType = table.Column<int>(type: "int", nullable: false),
                    CheckType = table.Column<int>(type: "int", nullable: false),
                    ProviderType = table.Column<int>(type: "int", nullable: false),
                    ProviderReportType = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    DisplayLabel = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    IsEnabled = table.Column<bool>(type: "bit", nullable: false),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    FreshnessDays = table.Column<int>(type: "int", nullable: true),
                    MaxRetries = table.Column<int>(type: "int", nullable: false),
                    CooldownSeconds = table.Column<int>(type: "int", nullable: false),
                    RequiresCompanyDocumentsSubmitted = table.Column<bool>(type: "bit", nullable: false),
                    IsBillable = table.Column<bool>(type: "bit", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VerificationCheckConfiguration", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VerificationCheckConfiguration_SubjectType_CheckType",
                table: "VerificationCheckConfiguration",
                columns: new[] { "SubjectType", "CheckType" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VerificationCheckConfiguration_SubjectType_IsEnabled_DisplayOrder",
                table: "VerificationCheckConfiguration",
                columns: new[] { "SubjectType", "IsEnabled", "DisplayOrder" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VerificationCheckConfiguration");

            migrationBuilder.DropColumn(
                name: "ActorUserId",
                table: "VerificationProviderLog");

            migrationBuilder.DropColumn(
                name: "FailureReason",
                table: "VerificationProviderLog");

            migrationBuilder.DropColumn(
                name: "HttpStatusCode",
                table: "VerificationProviderLog");

            migrationBuilder.DropColumn(
                name: "ProviderRequestId",
                table: "VerificationProviderLog");

            migrationBuilder.DropColumn(
                name: "ProviderTransactionId",
                table: "VerificationProviderLog");

            migrationBuilder.DropColumn(
                name: "RemainingCredits",
                table: "VerificationProviderLog");
        }
    }
}
