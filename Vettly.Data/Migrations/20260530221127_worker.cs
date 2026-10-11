// <copyright file="20260530221127_worker.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class Worker : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HireOccupationRequirements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HireRequestId = table.Column<int>(type: "int", nullable: false),
                    OccupationCategoryId = table.Column<int>(type: "int", nullable: false),
                    OccupationSlug = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    RequirementsJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HireOccupationRequirements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HireOccupationRequirements_HireRequest_HireRequestId",
                        column: x => x.HireRequestId,
                        principalTable: "HireRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HireRequestDraft",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployerProfileId = table.Column<int>(type: "int", nullable: false),
                    WorkerProfileId = table.Column<int>(type: "int", nullable: false),
                    ProfileOccupationId = table.Column<int>(type: "int", nullable: true),
                    OccupationCategoryId = table.Column<int>(type: "int", nullable: true),
                    OccupationSlug = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    DraftJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CurrentStep = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HireRequestDraft", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HireRequestDraft_EmployerProfile_EmployerProfileId",
                        column: x => x.EmployerProfileId,
                        principalTable: "EmployerProfile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HireRequestDraft_ProfileOccupation_ProfileOccupationId",
                        column: x => x.ProfileOccupationId,
                        principalTable: "ProfileOccupation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HireRequestDraft_Profile_WorkerProfileId",
                        column: x => x.WorkerProfileId,
                        principalTable: "Profile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HireOccupationRequirements_HireRequestId",
                table: "HireOccupationRequirements",
                column: "HireRequestId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HireRequestDraft_EmployerProfileId_WorkerProfileId",
                table: "HireRequestDraft",
                columns: new[] { "EmployerProfileId", "WorkerProfileId" });

            migrationBuilder.CreateIndex(
                name: "IX_HireRequestDraft_ExpiresAt",
                table: "HireRequestDraft",
                column: "ExpiresAt");

            migrationBuilder.CreateIndex(
                name: "IX_HireRequestDraft_ProfileOccupationId",
                table: "HireRequestDraft",
                column: "ProfileOccupationId");

            migrationBuilder.CreateIndex(
                name: "IX_HireRequestDraft_WorkerProfileId",
                table: "HireRequestDraft",
                column: "WorkerProfileId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HireOccupationRequirements");

            migrationBuilder.DropTable(
                name: "HireRequestDraft");
        }
    }
}
