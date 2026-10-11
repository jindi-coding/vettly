// <copyright file="20260525231005_Phase7DemandScoreEngine.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class Phase7DemandScoreEngine : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProfileView_ProfileId",
                table: "ProfileView");

            migrationBuilder.AddColumn<decimal>(
                name: "ActiveRequestMultiplier",
                table: "DemandScore",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 1m);

            migrationBuilder.AddColumn<string>(
                name: "CalculationVersion",
                table: "DemandScore",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "legacy");

            migrationBuilder.AddColumn<bool>(
                name: "IsCurrent",
                table: "DemandScore",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ProfileCompletenessBonus",
                table: "DemandScore",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "RuleBreakdownJson",
                table: "DemandScore",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.CreateTable(
                name: "DemandScoreHistory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DemandScoreId = table.Column<int>(type: "int", nullable: true),
                    ProfileOccupationId = table.Column<int>(type: "int", nullable: false),
                    BaseScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    ProfileCompletenessBonus = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    ExperienceMultiplier = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    VerificationBonus = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    ViewCountMultiplier = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    LocationDemandMultiplier = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    ActiveRequestMultiplier = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    FinalScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    SuggestedHourlyRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CalculationVersion = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    RuleBreakdownJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CalculatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DemandScoreHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DemandScoreHistory_DemandScore_DemandScoreId",
                        column: x => x.DemandScoreId,
                        principalTable: "DemandScore",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DemandScoreHistory_ProfileOccupation_ProfileOccupationId",
                        column: x => x.ProfileOccupationId,
                        principalTable: "ProfileOccupation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProfileView_ProfileId_ViewedAt",
                table: "ProfileView",
                columns: new[] { "ProfileId", "ViewedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_DemandScore_IsCurrent_FinalScore",
                table: "DemandScore",
                columns: new[] { "IsCurrent", "FinalScore" });

            migrationBuilder.CreateIndex(
                name: "IX_DemandScore_LastCalculated",
                table: "DemandScore",
                column: "LastCalculated");

            migrationBuilder.CreateIndex(
                name: "IX_DemandScore_ProfileOccupationId_IsCurrent",
                table: "DemandScore",
                columns: new[] { "ProfileOccupationId", "IsCurrent" });

            migrationBuilder.CreateIndex(
                name: "IX_DemandScoreHistory_DemandScoreId",
                table: "DemandScoreHistory",
                column: "DemandScoreId");

            migrationBuilder.CreateIndex(
                name: "IX_DemandScoreHistory_FinalScore",
                table: "DemandScoreHistory",
                column: "FinalScore");

            migrationBuilder.CreateIndex(
                name: "IX_DemandScoreHistory_ProfileOccupationId_CalculatedAt",
                table: "DemandScoreHistory",
                columns: new[] { "ProfileOccupationId", "CalculatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DemandScoreHistory");

            migrationBuilder.DropIndex(
                name: "IX_ProfileView_ProfileId_ViewedAt",
                table: "ProfileView");

            migrationBuilder.DropIndex(
                name: "IX_DemandScore_IsCurrent_FinalScore",
                table: "DemandScore");

            migrationBuilder.DropIndex(
                name: "IX_DemandScore_LastCalculated",
                table: "DemandScore");

            migrationBuilder.DropIndex(
                name: "IX_DemandScore_ProfileOccupationId_IsCurrent",
                table: "DemandScore");

            migrationBuilder.DropColumn(
                name: "ActiveRequestMultiplier",
                table: "DemandScore");

            migrationBuilder.DropColumn(
                name: "CalculationVersion",
                table: "DemandScore");

            migrationBuilder.DropColumn(
                name: "IsCurrent",
                table: "DemandScore");

            migrationBuilder.DropColumn(
                name: "ProfileCompletenessBonus",
                table: "DemandScore");

            migrationBuilder.DropColumn(
                name: "RuleBreakdownJson",
                table: "DemandScore");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileView_ProfileId",
                table: "ProfileView",
                column: "ProfileId");
        }
    }
}
