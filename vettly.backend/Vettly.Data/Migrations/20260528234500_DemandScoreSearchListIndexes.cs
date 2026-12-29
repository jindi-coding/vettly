// <copyright file="20260528234500_DemandScoreSearchListIndexes.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class DemandScoreSearchListIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ProfileOccupation_ProfileId",
                table: "ProfileOccupation",
                column: "ProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_Profile_FirstName",
                table: "Profile",
                column: "FirstName");

            migrationBuilder.CreateIndex(
                name: "IX_Profile_LastName",
                table: "Profile",
                column: "LastName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProfileOccupation_ProfileId",
                table: "ProfileOccupation");

            migrationBuilder.DropIndex(
                name: "IX_Profile_FirstName",
                table: "Profile");

            migrationBuilder.DropIndex(
                name: "IX_Profile_LastName",
                table: "Profile");
        }
    }
}
