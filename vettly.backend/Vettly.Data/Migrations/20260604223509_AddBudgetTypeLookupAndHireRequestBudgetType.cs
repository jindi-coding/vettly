// <copyright file="20260604223509_AddBudgetTypeLookupAndHireRequestBudgetType.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Vettly.Data.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class AddBudgetTypeLookupAndHireRequestBudgetType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BudgetTypeId",
                table: "HireRequest",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BudgetTypeName",
                table: "HireRequest",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "BudgetTypeLookup",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BudgetTypeLookup", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "BudgetTypeLookup",
                columns: new[] { "Id", "CreatedDate", "CreatedUser", "IsActive", "Name", "Slug", "SortOrder", "UpdatedDate", "UpdatedUser" },
                values: new object[,]
                {
                    { 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Per Week", "per-week", 1, null, string.Empty },
                    { 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Per Month", "per-month", 2, null, string.Empty },
                    { 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Once Off", "once-off", 3, null, string.Empty },
                });

            migrationBuilder.CreateIndex(
                name: "IX_HireRequest_BudgetTypeId",
                table: "HireRequest",
                column: "BudgetTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_BudgetTypeLookup_Slug",
                table: "BudgetTypeLookup",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BudgetTypeLookup_SortOrder",
                table: "BudgetTypeLookup",
                column: "SortOrder");

            migrationBuilder.AddForeignKey(
                name: "FK_HireRequest_BudgetTypeLookup_BudgetTypeId",
                table: "HireRequest",
                column: "BudgetTypeId",
                principalTable: "BudgetTypeLookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HireRequest_BudgetTypeLookup_BudgetTypeId",
                table: "HireRequest");

            migrationBuilder.DropTable(
                name: "BudgetTypeLookup");

            migrationBuilder.DropIndex(
                name: "IX_HireRequest_BudgetTypeId",
                table: "HireRequest");

            migrationBuilder.DropColumn(
                name: "BudgetTypeId",
                table: "HireRequest");

            migrationBuilder.DropColumn(
                name: "BudgetTypeName",
                table: "HireRequest");
        }
    }
}
