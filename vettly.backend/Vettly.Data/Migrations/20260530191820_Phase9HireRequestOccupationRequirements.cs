// <copyright file="20260530191820_Phase9HireRequestOccupationRequirements.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class Phase9HireRequestOccupationRequirements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EmployerVehicleId",
                table: "HireRequest",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequirementDetails",
                table: "HireRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_HireRequest_EmployerVehicleId",
                table: "HireRequest",
                column: "EmployerVehicleId");

            migrationBuilder.AddForeignKey(
                name: "FK_HireRequest_Vehicle_EmployerVehicleId",
                table: "HireRequest",
                column: "EmployerVehicleId",
                principalTable: "Vehicle",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HireRequest_Vehicle_EmployerVehicleId",
                table: "HireRequest");

            migrationBuilder.DropIndex(
                name: "IX_HireRequest_EmployerVehicleId",
                table: "HireRequest");

            migrationBuilder.DropColumn(
                name: "EmployerVehicleId",
                table: "HireRequest");

            migrationBuilder.DropColumn(
                name: "RequirementDetails",
                table: "HireRequest");
        }
    }
}
