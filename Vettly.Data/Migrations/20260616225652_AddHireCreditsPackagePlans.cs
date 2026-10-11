// <copyright file="20260616225652_AddHireCreditsPackagePlans.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Vettly.Data.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class AddHireCreditsPackagePlans : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "BillingPlan",
                columns: new[] { "Id", "Code", "CreatedDate", "CreatedUser", "CreditAmount", "Currency", "Description", "DisplayOrder", "DurationDays", "HireCreditAmount", "IsActive", "IsRecurring", "Metadata", "Name", "PlanType", "Price", "UpdatedDate", "UpdatedUser", "ViewCreditAmount" },
                values: new object[,]
                {
                    { 10, "HIRE_CREDITS_5", new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", 0, "ZAR", "One-time purchase of 5 hire credits. Each credit lets you send one hire request to a worker.", 10, null, 5, true, false, string.Empty, "5 Hire Credits", 7, 199.00m, null, string.Empty, 0 },
                    { 11, "HIRE_CREDITS_10", new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", 0, "ZAR", "One-time purchase of 10 hire credits.", 11, null, 10, true, false, string.Empty, "10 Hire Credits", 7, 549.00m, null, string.Empty, 0 },
                    { 12, "HIRE_CREDITS_25", new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", 0, "ZAR", "One-time purchase of 25 hire credits. Best value for high-volume hiring.", 12, null, 25, true, false, string.Empty, "25 Hire Credits", 7, 1099.00m, null, string.Empty, 0 },
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BillingPlan",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "BillingPlan",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "BillingPlan",
                keyColumn: "Id",
                keyValue: 12);
        }
    }
}
