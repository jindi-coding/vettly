// <copyright file="20260527203914_Subscription.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Vettly.Data.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class Subscription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Subscription_OccupationPricing_OccupationPricingId",
                table: "Subscription");

            migrationBuilder.AlterColumn<int>(
                name: "OccupationPricingId",
                table: "Subscription",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "SubscriptionPlanId",
                table: "Subscription",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SubscriptionPlan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    BillingInterval = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Tier = table.Column<int>(type: "int", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    Features = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubscriptionPlan", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "SubscriptionPlan",
                columns: new[] { "Id", "Amount", "BillingInterval", "Code", "CreatedDate", "CreatedUser", "Currency", "Description", "DisplayOrder", "Features", "IsActive", "Name", "Tier", "UpdatedDate", "UpdatedUser" },
                values: new object[,]
                {
                    { 1, 299.00m, "Monthly", "STARTER", new DateTime(2026, 5, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "ZAR", "Basic verified worker discovery.", 1, "Search verified workers|Unlock limited profiles", true, "Starter", 1, null, string.Empty },
                    { 2, 599.00m, "Monthly", "PROFESSIONAL", new DateTime(2026, 5, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "ZAR", "Expanded worker discovery and hiring access.", 2, "Search verified workers|Unlock more profiles|Send hire requests", true, "Professional", 2, null, string.Empty },
                    { 3, 1299.00m, "Monthly", "ENTERPRISE", new DateTime(2026, 5, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "ZAR", "High-volume worker access for larger teams.", 3, "Search verified workers|Unlimited profile unlocks|Priority hiring support", true, "Enterprise", 3, null, string.Empty },
                });

            migrationBuilder.CreateIndex(
                name: "IX_Subscription_SubscriptionPlanId",
                table: "Subscription",
                column: "SubscriptionPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionPlan_Code",
                table: "SubscriptionPlan",
                column: "Code",
                unique: true,
                filter: "[Code] <> ''");

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionPlan_DisplayOrder",
                table: "SubscriptionPlan",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionPlan_IsActive",
                table: "SubscriptionPlan",
                column: "IsActive");

            migrationBuilder.AddForeignKey(
                name: "FK_Subscription_OccupationPricing_OccupationPricingId",
                table: "Subscription",
                column: "OccupationPricingId",
                principalTable: "OccupationPricing",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Subscription_SubscriptionPlan_SubscriptionPlanId",
                table: "Subscription",
                column: "SubscriptionPlanId",
                principalTable: "SubscriptionPlan",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Subscription_OccupationPricing_OccupationPricingId",
                table: "Subscription");

            migrationBuilder.DropForeignKey(
                name: "FK_Subscription_SubscriptionPlan_SubscriptionPlanId",
                table: "Subscription");

            migrationBuilder.DropTable(
                name: "SubscriptionPlan");

            migrationBuilder.DropIndex(
                name: "IX_Subscription_SubscriptionPlanId",
                table: "Subscription");

            migrationBuilder.DropColumn(
                name: "SubscriptionPlanId",
                table: "Subscription");

            migrationBuilder.AlterColumn<int>(
                name: "OccupationPricingId",
                table: "Subscription",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Subscription_OccupationPricing_OccupationPricingId",
                table: "Subscription",
                column: "OccupationPricingId",
                principalTable: "OccupationPricing",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
