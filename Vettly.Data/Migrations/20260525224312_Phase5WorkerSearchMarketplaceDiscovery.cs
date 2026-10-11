// <copyright file="20260525224312_Phase5WorkerSearchMarketplaceDiscovery.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class Phase5WorkerSearchMarketplaceDiscovery : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DemandScore_ProfileOccupationId",
                table: "DemandScore");

            migrationBuilder.AddColumn<bool>(
                name: "IsAvailable",
                table: "Profile",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "YearsExperience",
                table: "Profile",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "Address",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<string>(
                name: "Province",
                table: "Address",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.CreateIndex(
                name: "IX_Profile_IsAvailable",
                table: "Profile",
                column: "IsAvailable");

            migrationBuilder.CreateIndex(
                name: "IX_Profile_YearsExperience",
                table: "Profile",
                column: "YearsExperience");

            migrationBuilder.CreateIndex(
                name: "IX_DemandScore_FinalScore",
                table: "DemandScore",
                column: "FinalScore");

            migrationBuilder.CreateIndex(
                name: "IX_DemandScore_ProfileOccupationId_FinalScore",
                table: "DemandScore",
                columns: new[] { "ProfileOccupationId", "FinalScore" });

            migrationBuilder.CreateIndex(
                name: "IX_Address_Province_City",
                table: "Address",
                columns: new[] { "Province", "City" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Profile_IsAvailable",
                table: "Profile");

            migrationBuilder.DropIndex(
                name: "IX_Profile_YearsExperience",
                table: "Profile");

            migrationBuilder.DropIndex(
                name: "IX_DemandScore_FinalScore",
                table: "DemandScore");

            migrationBuilder.DropIndex(
                name: "IX_DemandScore_ProfileOccupationId_FinalScore",
                table: "DemandScore");

            migrationBuilder.DropIndex(
                name: "IX_Address_Province_City",
                table: "Address");

            migrationBuilder.DropColumn(
                name: "IsAvailable",
                table: "Profile");

            migrationBuilder.DropColumn(
                name: "YearsExperience",
                table: "Profile");

            migrationBuilder.DropColumn(
                name: "City",
                table: "Address");

            migrationBuilder.DropColumn(
                name: "Province",
                table: "Address");

            migrationBuilder.CreateIndex(
                name: "IX_DemandScore_ProfileOccupationId",
                table: "DemandScore",
                column: "ProfileOccupationId");
        }
    }
}
