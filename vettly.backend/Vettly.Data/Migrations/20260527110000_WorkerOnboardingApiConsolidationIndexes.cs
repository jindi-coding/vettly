// <copyright file="20260527110000_WorkerOnboardingApiConsolidationIndexes.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class WorkerOnboardingApiConsolidationIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Address_ProfileId_AddressType",
                table: "Address");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_WorkerProfileId_Status",
                table: "Payment",
                columns: new[] { "WorkerProfileId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Address_ProfileId_AddressType",
                table: "Address",
                columns: new[] { "ProfileId", "AddressType" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Payment_WorkerProfileId_Status",
                table: "Payment");

            migrationBuilder.DropIndex(
                name: "IX_Address_ProfileId_AddressType",
                table: "Address");

            migrationBuilder.CreateIndex(
                name: "IX_Address_ProfileId_AddressType",
                table: "Address",
                columns: new[] { "ProfileId", "AddressType" });
        }
    }
}
