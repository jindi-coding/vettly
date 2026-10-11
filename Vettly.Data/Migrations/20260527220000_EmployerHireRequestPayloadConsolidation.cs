// <copyright file="20260527220000_EmployerHireRequestPayloadConsolidation.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class EmployerHireRequestPayloadConsolidation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "BudgetRate",
                table: "HireRequest",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Duration",
                table: "HireRequest",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "HireRequest",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<string>(
                name: "WorkLocation",
                table: "HireRequest",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.CreateIndex(
                name: "IX_HireRequest_CreatedDate",
                table: "HireRequest",
                column: "CreatedDate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_HireRequest_CreatedDate",
                table: "HireRequest");

            migrationBuilder.DropColumn(
                name: "BudgetRate",
                table: "HireRequest");

            migrationBuilder.DropColumn(
                name: "Duration",
                table: "HireRequest");

            migrationBuilder.DropColumn(
                name: "Role",
                table: "HireRequest");

            migrationBuilder.DropColumn(
                name: "WorkLocation",
                table: "HireRequest");
        }
    }
}
