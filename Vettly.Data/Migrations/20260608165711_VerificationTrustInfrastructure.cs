// <copyright file="20260608165711_VerificationTrustInfrastructure.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class VerificationTrustInfrastructure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "VerificationRequest",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubjectType = table.Column<int>(type: "int", nullable: false),
                    SubjectId = table.Column<int>(type: "int", nullable: false),
                    VerificationType = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ProviderType = table.Column<int>(type: "int", nullable: false),
                    ProviderReferenceId = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: true),
                    SummaryResult = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    FailureReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RequestedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsManualReview = table.Column<bool>(type: "bit", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VerificationRequest", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ManualVerificationReview",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VerificationRequestId = table.Column<int>(type: "int", nullable: false),
                    ReviewerUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ReviewDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    RejectionReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ManualVerificationReview", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ManualVerificationReview_VerificationRequest_VerificationRequestId",
                        column: x => x.VerificationRequestId,
                        principalTable: "VerificationRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VerificationAuditLog",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VerificationRequestId = table.Column<int>(type: "int", nullable: true),
                    SubjectType = table.Column<int>(type: "int", nullable: false),
                    SubjectId = table.Column<int>(type: "int", nullable: false),
                    VerificationType = table.Column<int>(type: "int", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    FromStatus = table.Column<int>(type: "int", nullable: true),
                    ToStatus = table.Column<int>(type: "int", nullable: true),
                    ActorUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    OccurredAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VerificationAuditLog", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VerificationAuditLog_VerificationRequest_VerificationRequestId",
                        column: x => x.VerificationRequestId,
                        principalTable: "VerificationRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VerificationCheck",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VerificationRequestId = table.Column<int>(type: "int", nullable: false),
                    VerificationType = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ProviderType = table.Column<int>(type: "int", nullable: false),
                    ProviderReferenceId = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: true),
                    SummaryResult = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    FailureReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VerificationCheck", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VerificationCheck_VerificationRequest_VerificationRequestId",
                        column: x => x.VerificationRequestId,
                        principalTable: "VerificationRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VerificationConsent",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VerificationRequestId = table.Column<int>(type: "int", nullable: true),
                    SubjectType = table.Column<int>(type: "int", nullable: false),
                    SubjectId = table.Column<int>(type: "int", nullable: false),
                    VerificationType = table.Column<int>(type: "int", nullable: false),
                    ConsentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ConsentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserIp = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    UserAgent = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    TermsVersion = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    ConsentReference = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VerificationConsent", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VerificationConsent_VerificationRequest_VerificationRequestId",
                        column: x => x.VerificationRequestId,
                        principalTable: "VerificationRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VerificationDocument",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VerificationRequestId = table.Column<int>(type: "int", nullable: false),
                    AttachmentId = table.Column<int>(type: "int", nullable: false),
                    VerificationType = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    UploadedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReviewedByAdminId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    RejectionReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VerificationDocument", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VerificationDocument_Attachments_AttachmentId",
                        column: x => x.AttachmentId,
                        principalTable: "Attachments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VerificationDocument_VerificationRequest_VerificationRequestId",
                        column: x => x.VerificationRequestId,
                        principalTable: "VerificationRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VerificationProviderLog",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VerificationRequestId = table.Column<int>(type: "int", nullable: false),
                    ProviderType = table.Column<int>(type: "int", nullable: false),
                    ProviderReferenceId = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Operation = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Summary = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    WasSuccessful = table.Column<bool>(type: "bit", nullable: false),
                    OccurredAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VerificationProviderLog", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VerificationProviderLog_VerificationRequest_VerificationRequestId",
                        column: x => x.VerificationRequestId,
                        principalTable: "VerificationRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ManualVerificationReview_ReviewerUserId",
                table: "ManualVerificationReview",
                column: "ReviewerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ManualVerificationReview_VerificationRequestId",
                table: "ManualVerificationReview",
                column: "VerificationRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationAuditLog_OccurredAt",
                table: "VerificationAuditLog",
                column: "OccurredAt");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationAuditLog_SubjectType_SubjectId",
                table: "VerificationAuditLog",
                columns: new[] { "SubjectType", "SubjectId" });

            migrationBuilder.CreateIndex(
                name: "IX_VerificationAuditLog_VerificationRequestId",
                table: "VerificationAuditLog",
                column: "VerificationRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationCheck_ProviderReferenceId",
                table: "VerificationCheck",
                column: "ProviderReferenceId");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationCheck_VerificationRequestId",
                table: "VerificationCheck",
                column: "VerificationRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationCheck_VerificationRequestId_VerificationType",
                table: "VerificationCheck",
                columns: new[] { "VerificationRequestId", "VerificationType" });

            migrationBuilder.CreateIndex(
                name: "IX_VerificationConsent_ConsentReference",
                table: "VerificationConsent",
                column: "ConsentReference",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VerificationConsent_SubjectType_SubjectId_VerificationType",
                table: "VerificationConsent",
                columns: new[] { "SubjectType", "SubjectId", "VerificationType" });

            migrationBuilder.CreateIndex(
                name: "IX_VerificationConsent_VerificationRequestId",
                table: "VerificationConsent",
                column: "VerificationRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationDocument_AttachmentId",
                table: "VerificationDocument",
                column: "AttachmentId");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationDocument_Status",
                table: "VerificationDocument",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationDocument_VerificationRequestId",
                table: "VerificationDocument",
                column: "VerificationRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationDocument_VerificationRequestId_VerificationType",
                table: "VerificationDocument",
                columns: new[] { "VerificationRequestId", "VerificationType" });

            migrationBuilder.CreateIndex(
                name: "IX_VerificationProviderLog_ProviderReferenceId",
                table: "VerificationProviderLog",
                column: "ProviderReferenceId");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationProviderLog_VerificationRequestId",
                table: "VerificationProviderLog",
                column: "VerificationRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationRequest_ProviderReferenceId",
                table: "VerificationRequest",
                column: "ProviderReferenceId");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationRequest_Status",
                table: "VerificationRequest",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationRequest_SubjectType_SubjectId",
                table: "VerificationRequest",
                columns: new[] { "SubjectType", "SubjectId" });

            migrationBuilder.CreateIndex(
                name: "IX_VerificationRequest_SubjectType_SubjectId_VerificationType_Status",
                table: "VerificationRequest",
                columns: new[] { "SubjectType", "SubjectId", "VerificationType", "Status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ManualVerificationReview");

            migrationBuilder.DropTable(
                name: "VerificationAuditLog");

            migrationBuilder.DropTable(
                name: "VerificationCheck");

            migrationBuilder.DropTable(
                name: "VerificationConsent");

            migrationBuilder.DropTable(
                name: "VerificationDocument");

            migrationBuilder.DropTable(
                name: "VerificationProviderLog");

            migrationBuilder.DropTable(
                name: "VerificationRequest");
        }
    }
}
