// <copyright file="20260601162942_PaymentBillingPlanLink.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class PaymentBillingPlanLink : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BillingPlanId",
                table: "Payment",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Payment_BillingPlanId",
                table: "Payment",
                column: "BillingPlanId");

            migrationBuilder.AddForeignKey(
                name: "FK_Payment_BillingPlan_BillingPlanId",
                table: "Payment",
                column: "BillingPlanId",
                principalTable: "BillingPlan",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payment_BillingPlan_BillingPlanId",
                table: "Payment");

            migrationBuilder.DropIndex(
                name: "IX_Payment_BillingPlanId",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "BillingPlanId",
                table: "Payment");
        }
    }
}
