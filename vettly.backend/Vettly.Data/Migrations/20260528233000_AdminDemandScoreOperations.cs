// <copyright file="20260528233000_AdminDemandScoreOperations.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class AdminDemandScoreOperations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CalculatedBy",
                table: "DemandScoreHistory",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<int>(
                name: "ProfileId",
                table: "DemandScoreHistory",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "PreviousScore",
                table: "DemandScoreHistory",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Reason",
                table: "DemandScoreHistory",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.CreateIndex(
                name: "IX_DemandScoreHistory_CalculatedAt",
                table: "DemandScoreHistory",
                column: "CalculatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_DemandScoreHistory_ProfileId",
                table: "DemandScoreHistory",
                column: "ProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_DemandScoreHistory_ProfileOccupationId",
                table: "DemandScoreHistory",
                column: "ProfileOccupationId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DemandScoreHistory_CalculatedAt",
                table: "DemandScoreHistory");

            migrationBuilder.DropIndex(
                name: "IX_DemandScoreHistory_ProfileId",
                table: "DemandScoreHistory");

            migrationBuilder.DropIndex(
                name: "IX_DemandScoreHistory_ProfileOccupationId",
                table: "DemandScoreHistory");

            migrationBuilder.DropColumn(
                name: "CalculatedBy",
                table: "DemandScoreHistory");

            migrationBuilder.DropColumn(
                name: "ProfileId",
                table: "DemandScoreHistory");

            migrationBuilder.DropColumn(
                name: "PreviousScore",
                table: "DemandScoreHistory");

            migrationBuilder.DropColumn(
                name: "Reason",
                table: "DemandScoreHistory");
        }
    }
}
