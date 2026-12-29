// <copyright file="20260527213541_billing.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class Billing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "CreatedUser",
                table: "ProfileUnlock",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedUser",
                table: "Payment",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileUnlock_CreatedUser_ProfileId_IsActive",
                table: "ProfileUnlock",
                columns: new[] { "CreatedUser", "ProfileId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_Payment_CreatedUser_WorkerProfileId_PaymentType_Status",
                table: "Payment",
                columns: new[] { "CreatedUser", "WorkerProfileId", "PaymentType", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Payment_PaymentType",
                table: "Payment",
                column: "PaymentType");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProfileUnlock_CreatedUser_ProfileId_IsActive",
                table: "ProfileUnlock");

            migrationBuilder.DropIndex(
                name: "IX_Payment_CreatedUser_WorkerProfileId_PaymentType_Status",
                table: "Payment");

            migrationBuilder.DropIndex(
                name: "IX_Payment_PaymentType",
                table: "Payment");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedUser",
                table: "ProfileUnlock",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedUser",
                table: "Payment",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
