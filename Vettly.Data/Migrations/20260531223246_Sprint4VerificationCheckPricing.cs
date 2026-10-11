// <copyright file="20260531223246_Sprint4VerificationCheckPricing.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class Sprint4VerificationCheckPricing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_OccupationPricing_OccupationId",
                table: "OccupationPricing");

            migrationBuilder.AddColumn<decimal>(
                name: "BaseVerificationFee",
                table: "OccupationPricing",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 250m);

            migrationBuilder.CreateTable(
                name: "OccupationVerificationCheckConfig",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OccupationPricingId = table.Column<int>(type: "int", nullable: false),
                    CheckType = table.Column<int>(type: "int", nullable: false),
                    DisplayLabel = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    ProviderHint = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OccupationVerificationCheckConfig", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OccupationVerificationCheckConfig_OccupationPricing_OccupationPricingId",
                        column: x => x.OccupationPricingId,
                        principalTable: "OccupationPricing",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OccupationPricing_OccupationId",
                table: "OccupationPricing",
                column: "OccupationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OccupationVerificationCheckConfig_IsRequired",
                table: "OccupationVerificationCheckConfig",
                column: "IsRequired");

            migrationBuilder.CreateIndex(
                name: "IX_OccupationVerificationCheckConfig_OccupationPricingId",
                table: "OccupationVerificationCheckConfig",
                column: "OccupationPricingId");

            migrationBuilder.CreateIndex(
                name: "IX_OccupationVerificationCheckConfig_OccupationPricingId_CheckType",
                table: "OccupationVerificationCheckConfig",
                columns: new[] { "OccupationPricingId", "CheckType" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OccupationVerificationCheckConfig");

            migrationBuilder.DropIndex(
                name: "IX_OccupationPricing_OccupationId",
                table: "OccupationPricing");

            migrationBuilder.DropColumn(
                name: "BaseVerificationFee",
                table: "OccupationPricing");

            migrationBuilder.CreateIndex(
                name: "IX_OccupationPricing_OccupationId",
                table: "OccupationPricing",
                column: "OccupationId");
        }
    }
}
