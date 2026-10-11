// <copyright file="20260525222241_Phase3WorkerVerificationDocumentReview.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class Phase3WorkerVerificationDocumentReview : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Verification_ProfileOccupationId",
                table: "Verification");

            migrationBuilder.DropIndex(
                name: "IX_ProfileDocument_ProfileId",
                table: "ProfileDocument");

            migrationBuilder.RenameColumn(
                name: "ReviewedByAdmin",
                table: "Verification",
                newName: "ReviewedByAdminId");

            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                table: "Verification",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RejectionReason",
                table: "Verification",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AlterColumn<string>(
                name: "ReviewedByAdminId",
                table: "Verification",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                defaultValue: string.Empty,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpiresAt",
                table: "ProfileDocument",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RejectionReason",
                table: "ProfileDocument",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReviewedAt",
                table: "ProfileDocument",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReviewedByAdminId",
                table: "ProfileDocument",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SubmittedAt",
                table: "ProfileDocument",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                table: "Attachments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "FileName",
                table: "Attachments",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateTable(
                name: "DocumentReview",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProfileDocumentId = table.Column<int>(type: "int", nullable: false),
                    FromStatus = table.Column<int>(type: "int", nullable: false),
                    ToStatus = table.Column<int>(type: "int", nullable: false),
                    ReviewerId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    RejectionReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentReview", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DocumentReview_ProfileDocument_ProfileDocumentId",
                        column: x => x.ProfileDocumentId,
                        principalTable: "ProfileDocument",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VerificationHistory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VerificationId = table.Column<int>(type: "int", nullable: true),
                    ProfileDocumentId = table.Column<int>(type: "int", nullable: true),
                    FromStatus = table.Column<int>(type: "int", nullable: false),
                    ToStatus = table.Column<int>(type: "int", nullable: false),
                    ReviewerId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    RejectionReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VerificationHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VerificationHistory_ProfileDocument_ProfileDocumentId",
                        column: x => x.ProfileDocumentId,
                        principalTable: "ProfileDocument",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_VerificationHistory_Verification_VerificationId",
                        column: x => x.VerificationId,
                        principalTable: "Verification",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Verification_ProfileOccupationId_Type",
                table: "Verification",
                columns: new[] { "ProfileOccupationId", "Type" });

            migrationBuilder.CreateIndex(
                name: "IX_Verification_Status",
                table: "Verification",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileDocument_ExpiresAt",
                table: "ProfileDocument",
                column: "ExpiresAt");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileDocument_ProfileId_DocumentType",
                table: "ProfileDocument",
                columns: new[] { "ProfileId", "DocumentType" });

            migrationBuilder.CreateIndex(
                name: "IX_ProfileDocument_Status",
                table: "ProfileDocument",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_Type",
                table: "Attachments",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentReview_ProfileDocumentId_ReviewedAt",
                table: "DocumentReview",
                columns: new[] { "ProfileDocumentId", "ReviewedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_DocumentReview_ReviewerId",
                table: "DocumentReview",
                column: "ReviewerId");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationHistory_ProfileDocumentId",
                table: "VerificationHistory",
                column: "ProfileDocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationHistory_ReviewedAt",
                table: "VerificationHistory",
                column: "ReviewedAt");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationHistory_VerificationId",
                table: "VerificationHistory",
                column: "VerificationId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DocumentReview");

            migrationBuilder.DropTable(
                name: "VerificationHistory");

            migrationBuilder.DropIndex(
                name: "IX_Verification_ProfileOccupationId_Type",
                table: "Verification");

            migrationBuilder.DropIndex(
                name: "IX_Verification_Status",
                table: "Verification");

            migrationBuilder.DropIndex(
                name: "IX_ProfileDocument_ExpiresAt",
                table: "ProfileDocument");

            migrationBuilder.DropIndex(
                name: "IX_ProfileDocument_ProfileId_DocumentType",
                table: "ProfileDocument");

            migrationBuilder.DropIndex(
                name: "IX_ProfileDocument_Status",
                table: "ProfileDocument");

            migrationBuilder.DropIndex(
                name: "IX_Attachments_Type",
                table: "Attachments");

            migrationBuilder.DropColumn(
                name: "RejectionReason",
                table: "Verification");

            migrationBuilder.AlterColumn<string>(
                name: "ReviewedByAdminId",
                table: "Verification",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450);

            migrationBuilder.DropColumn(
                name: "ExpiresAt",
                table: "ProfileDocument");

            migrationBuilder.DropColumn(
                name: "RejectionReason",
                table: "ProfileDocument");

            migrationBuilder.DropColumn(
                name: "ReviewedAt",
                table: "ProfileDocument");

            migrationBuilder.DropColumn(
                name: "ReviewedByAdminId",
                table: "ProfileDocument");

            migrationBuilder.DropColumn(
                name: "SubmittedAt",
                table: "ProfileDocument");

            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                table: "Verification",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.RenameColumn(
                name: "ReviewedByAdminId",
                table: "Verification",
                newName: "ReviewedByAdmin");

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                table: "Attachments",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "FileName",
                table: "Attachments",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.CreateIndex(
                name: "IX_Verification_ProfileOccupationId",
                table: "Verification",
                column: "ProfileOccupationId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileDocument_ProfileId",
                table: "ProfileDocument",
                column: "ProfileId");
        }
    }
}
