// <copyright file="20260620232715_AddHospitalityProfessions.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Vettly.Data.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class AddHospitalityProfessions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Occupation",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "OccupationCapabilityField",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OccupationCategoryId = table.Column<int>(type: "int", nullable: true),
                    OccupationId = table.Column<int>(type: "int", nullable: true),
                    FieldKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Label = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FieldType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Options = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GroupName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OccupationCapabilityField", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OccupationCapabilityField_OccupationCategory_OccupationCategoryId",
                        column: x => x.OccupationCategoryId,
                        principalTable: "OccupationCategory",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_OccupationCapabilityField_Occupation_OccupationId",
                        column: x => x.OccupationId,
                        principalTable: "Occupation",
                        principalColumn: "Id");
                });

            migrationBuilder.UpdateData(
                table: "Occupation",
                keyColumn: "Id",
                keyValue: 1001,
                column: "Description",
                value: null);

            migrationBuilder.UpdateData(
                table: "Occupation",
                keyColumn: "Id",
                keyValue: 1002,
                column: "Description",
                value: null);

            migrationBuilder.UpdateData(
                table: "Occupation",
                keyColumn: "Id",
                keyValue: 1003,
                column: "Description",
                value: null);

            migrationBuilder.UpdateData(
                table: "Occupation",
                keyColumn: "Id",
                keyValue: 1004,
                column: "Description",
                value: null);

            migrationBuilder.UpdateData(
                table: "Occupation",
                keyColumn: "Id",
                keyValue: 1101,
                column: "Description",
                value: null);

            migrationBuilder.UpdateData(
                table: "Occupation",
                keyColumn: "Id",
                keyValue: 1102,
                column: "Description",
                value: null);

            migrationBuilder.UpdateData(
                table: "Occupation",
                keyColumn: "Id",
                keyValue: 1103,
                column: "Description",
                value: null);

            migrationBuilder.UpdateData(
                table: "Occupation",
                keyColumn: "Id",
                keyValue: 1104,
                column: "Description",
                value: null);

            migrationBuilder.UpdateData(
                table: "Occupation",
                keyColumn: "Id",
                keyValue: 1201,
                column: "Description",
                value: null);

            migrationBuilder.UpdateData(
                table: "Occupation",
                keyColumn: "Id",
                keyValue: 1202,
                column: "Description",
                value: null);

            migrationBuilder.UpdateData(
                table: "Occupation",
                keyColumn: "Id",
                keyValue: 1203,
                column: "Description",
                value: null);

            migrationBuilder.UpdateData(
                table: "Occupation",
                keyColumn: "Id",
                keyValue: 1301,
                column: "Description",
                value: null);

            migrationBuilder.UpdateData(
                table: "Occupation",
                keyColumn: "Id",
                keyValue: 1302,
                column: "Description",
                value: null);

            migrationBuilder.UpdateData(
                table: "Occupation",
                keyColumn: "Id",
                keyValue: 1401,
                column: "Description",
                value: null);

            migrationBuilder.UpdateData(
                table: "Occupation",
                keyColumn: "Id",
                keyValue: 1402,
                column: "Description",
                value: null);

            migrationBuilder.UpdateData(
                table: "Occupation",
                keyColumn: "Id",
                keyValue: 1501,
                column: "Description",
                value: null);

            migrationBuilder.UpdateData(
                table: "Occupation",
                keyColumn: "Id",
                keyValue: 1502,
                column: "Description",
                value: null);

            migrationBuilder.InsertData(
                table: "Occupation",
                columns: new[] { "Id", "Code", "CreatedDate", "CreatedUser", "Description", "IsActive", "Name", "OccupationCategoryId", "UpdatedDate", "UpdatedUser" },
                values: new object[] { 1403, "C6C3G", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", null, true, "Child Caregiver", 5, null, string.Empty });

            migrationBuilder.InsertData(
                table: "OccupationCategory",
                columns: new[] { "Id", "Code", "CreatedDate", "CreatedUser", "IsActive", "Name", "UpdatedDate", "UpdatedUser" },
                values: new object[] { 7, "P6C4R", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Personal Care", null, string.Empty });

            migrationBuilder.InsertData(
                table: "Occupation",
                columns: new[] { "Id", "Code", "CreatedDate", "CreatedUser", "Description", "IsActive", "Name", "OccupationCategoryId", "UpdatedDate", "UpdatedUser" },
                values: new object[,]
                {
                    { 1601, "B7R2B", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", null, true, "Barber", 7, null, string.Empty },
                    { 1602, "H5S8T", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", null, true, "Hair Stylist", 7, null, string.Empty },
                });

            migrationBuilder.CreateIndex(
                name: "IX_OccupationCapabilityField_OccupationCategoryId",
                table: "OccupationCapabilityField",
                column: "OccupationCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_OccupationCapabilityField_OccupationId",
                table: "OccupationCapabilityField",
                column: "OccupationId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OccupationCapabilityField");

            migrationBuilder.DeleteData(
                table: "Occupation",
                keyColumn: "Id",
                keyValue: 1403);

            migrationBuilder.DeleteData(
                table: "Occupation",
                keyColumn: "Id",
                keyValue: 1601);

            migrationBuilder.DeleteData(
                table: "Occupation",
                keyColumn: "Id",
                keyValue: 1602);

            migrationBuilder.DeleteData(
                table: "OccupationCategory",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Occupation");
        }
    }
}
