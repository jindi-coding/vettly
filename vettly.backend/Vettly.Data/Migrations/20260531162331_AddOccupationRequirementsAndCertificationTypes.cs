// <copyright file="20260531162331_AddOccupationRequirementsAndCertificationTypes.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class AddOccupationRequirementsAndCertificationTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CertificationType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    OccupationCategoryId = table.Column<int>(type: "int", nullable: true),
                    OccupationId = table.Column<int>(type: "int", nullable: true),
                    IsMandatory = table.Column<bool>(type: "bit", nullable: false),
                    IsRecommended = table.Column<bool>(type: "bit", nullable: false),
                    RequiresExpiryDate = table.Column<bool>(type: "bit", nullable: false),
                    RequiresCertificateNumber = table.Column<bool>(type: "bit", nullable: false),
                    AcceptedFileTypes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    TrustWeightPercent = table.Column<int>(type: "int", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CertificationType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CertificationType_OccupationCategory_OccupationCategoryId",
                        column: x => x.OccupationCategoryId,
                        principalTable: "OccupationCategory",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CertificationType_Occupation_OccupationId",
                        column: x => x.OccupationId,
                        principalTable: "Occupation",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CertificationVerification",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkerCertificationId = table.Column<int>(type: "int", nullable: false),
                    ReviewedByAdminUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    FromStatus = table.Column<int>(type: "int", nullable: false),
                    ToStatus = table.Column<int>(type: "int", nullable: false),
                    ReviewNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ReviewedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CertificationVerification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CertificationVerification_AspNetUsers_ReviewedByAdminUserId",
                        column: x => x.ReviewedByAdminUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CertificationVerification_WorkerCertification_WorkerCertificationId",
                        column: x => x.WorkerCertificationId,
                        principalTable: "WorkerCertification",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OccupationVerificationRequirement",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OccupationCategoryId = table.Column<int>(type: "int", nullable: true),
                    OccupationId = table.Column<int>(type: "int", nullable: true),
                    RequirementCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RequirementName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    RequirementType = table.Column<int>(type: "int", nullable: false),
                    RequirementLevel = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsMandatory = table.Column<bool>(type: "bit", nullable: false),
                    IsRecommended = table.Column<bool>(type: "bit", nullable: false),
                    AppliesToVerification = table.Column<bool>(type: "bit", nullable: false),
                    AppliesToProfileCompleteness = table.Column<bool>(type: "bit", nullable: false),
                    AppliesToTrustScore = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OccupationVerificationRequirement", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OccupationVerificationRequirement_OccupationCategory_OccupationCategoryId",
                        column: x => x.OccupationCategoryId,
                        principalTable: "OccupationCategory",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_OccupationVerificationRequirement_Occupation_OccupationId",
                        column: x => x.OccupationId,
                        principalTable: "Occupation",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_CertificationType_Code",
                table: "CertificationType",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CertificationType_OccupationCategoryId",
                table: "CertificationType",
                column: "OccupationCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_CertificationType_OccupationId",
                table: "CertificationType",
                column: "OccupationId");

            migrationBuilder.CreateIndex(
                name: "IX_CertificationVerification_ReviewedByAdminUserId",
                table: "CertificationVerification",
                column: "ReviewedByAdminUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CertificationVerification_WorkerCertificationId",
                table: "CertificationVerification",
                column: "WorkerCertificationId");

            migrationBuilder.CreateIndex(
                name: "IX_OccupationVerificationRequirement_OccupationCategoryId",
                table: "OccupationVerificationRequirement",
                column: "OccupationCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_OccupationVerificationRequirement_OccupationId",
                table: "OccupationVerificationRequirement",
                column: "OccupationId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "CertificationType");
            migrationBuilder.DropTable(name: "CertificationVerification");
            migrationBuilder.DropTable(name: "OccupationVerificationRequirement");
        }
    }
}
