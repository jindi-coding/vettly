// <copyright file="20260527224541_Admin1.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class Admin1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ProfileDocument_ProfileId",
                table: "ProfileDocument",
                column: "ProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileDocument_SubmittedAt",
                table: "ProfileDocument",
                column: "SubmittedAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProfileDocument_ProfileId",
                table: "ProfileDocument");

            migrationBuilder.DropIndex(
                name: "IX_ProfileDocument_SubmittedAt",
                table: "ProfileDocument");
        }
    }
}
