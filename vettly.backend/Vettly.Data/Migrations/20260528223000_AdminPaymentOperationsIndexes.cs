// <copyright file="20260528223000_AdminPaymentOperationsIndexes.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class AdminPaymentOperationsIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Payment_CreatedDate",
                table: "Payment",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_ProviderReference",
                table: "Payment",
                column: "ProviderReference");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Payment_CreatedDate",
                table: "Payment");

            migrationBuilder.DropIndex(
                name: "IX_Payment_ProviderReference",
                table: "Payment");
        }
    }
}
