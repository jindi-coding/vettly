// <copyright file="20260702213000_VerificationProviderLogTransactionMetadata.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class VerificationProviderLogTransactionMetadata : Migration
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

            migrationBuilder.AddColumn<decimal>(
                name: "RemainingCredits",
                table: "VerificationProviderLog",
                type: "decimal(18,2)",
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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                name: "RemainingCredits",
                table: "VerificationProviderLog");

            migrationBuilder.DropColumn(
                name: "ProviderRequestId",
                table: "VerificationProviderLog");

            migrationBuilder.DropColumn(
                name: "ProviderTransactionId",
                table: "VerificationProviderLog");
        }
    }
}
