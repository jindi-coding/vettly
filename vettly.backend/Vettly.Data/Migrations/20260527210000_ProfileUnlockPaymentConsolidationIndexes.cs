// <copyright file="20260527210000_ProfileUnlockPaymentConsolidationIndexes.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class ProfileUnlockPaymentConsolidationIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ProfileUnlock_CreatedUser_ProfileId_IsActive",
                table: "ProfileUnlock",
                columns: new[] { "CreatedUser", "ProfileId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_Payment_PaymentType",
                table: "Payment",
                column: "PaymentType");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_CreatedUser_WorkerProfileId_PaymentType_Status",
                table: "Payment",
                columns: new[] { "CreatedUser", "WorkerProfileId", "PaymentType", "Status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProfileUnlock_CreatedUser_ProfileId_IsActive",
                table: "ProfileUnlock");

            migrationBuilder.DropIndex(
                name: "IX_Payment_PaymentType",
                table: "Payment");

            migrationBuilder.DropIndex(
                name: "IX_Payment_CreatedUser_WorkerProfileId_PaymentType_Status",
                table: "Payment");
        }
    }
}
