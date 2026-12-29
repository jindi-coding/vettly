// <copyright file="20260527193932_EmployerWorkerSearchConsolidation.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Vettly.Data.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class EmployerWorkerSearchConsolidation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Province",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: true),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Province", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Province_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "Province",
                columns: new[] { "Id", "Code", "CountryId", "CreatedDate", "CreatedUser", "IsActive", "Name", "UpdatedDate", "UpdatedUser" },
                values: new object[,]
                {
                    { 1, "EC", 2195, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Eastern Cape", null, string.Empty },
                    { 2, "FS", 2195, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Free State", null, string.Empty },
                    { 3, "GP", 2195, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Gauteng", null, string.Empty },
                    { 4, "KZN", 2195, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "KwaZulu-Natal", null, string.Empty },
                    { 5, "LP", 2195, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Limpopo", null, string.Empty },
                    { 6, "MP", 2195, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Mpumalanga", null, string.Empty },
                    { 7, "NC", 2195, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Northern Cape", null, string.Empty },
                    { 8, "NW", 2195, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "North West", null, string.Empty },
                    { 9, "WC", 2195, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Western Cape", null, string.Empty },
                });

            migrationBuilder.CreateIndex(
                name: "IX_Province_Code",
                table: "Province",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Province_CountryId_Name",
                table: "Province",
                columns: new[] { "CountryId", "Name" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Province");
        }
    }
}
