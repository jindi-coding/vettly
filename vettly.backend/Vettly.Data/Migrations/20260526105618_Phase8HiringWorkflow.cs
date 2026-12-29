// <copyright file="20260526105618_Phase8HiringWorkflow.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class Phase8HiringWorkflow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Notification_UserId",
                table: "Notification");

            migrationBuilder.CreateTable(
                name: "HireRequest",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployerProfileId = table.Column<int>(type: "int", nullable: false),
                    WorkerProfileId = table.Column<int>(type: "int", nullable: false),
                    ProfileOccupationId = table.Column<int>(type: "int", nullable: true),
                    ProfileUnlockId = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    OfferedHourlyRate = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    ProposedStartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ProposedEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RequestedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RespondedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    HiringStartedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Message = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    RejectionReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CancelReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HireRequest", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HireRequest_EmployerProfile_EmployerProfileId",
                        column: x => x.EmployerProfileId,
                        principalTable: "EmployerProfile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HireRequest_ProfileOccupation_ProfileOccupationId",
                        column: x => x.ProfileOccupationId,
                        principalTable: "ProfileOccupation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HireRequest_ProfileUnlock_ProfileUnlockId",
                        column: x => x.ProfileUnlockId,
                        principalTable: "ProfileUnlock",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HireRequest_Profile_WorkerProfileId",
                        column: x => x.WorkerProfileId,
                        principalTable: "Profile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HireContract",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HireRequestId = table.Column<int>(type: "int", nullable: false),
                    EmployerProfileId = table.Column<int>(type: "int", nullable: false),
                    WorkerProfileId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    HourlyRate = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    TermsSummary = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HireContract", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HireContract_EmployerProfile_EmployerProfileId",
                        column: x => x.EmployerProfileId,
                        principalTable: "EmployerProfile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HireContract_HireRequest_HireRequestId",
                        column: x => x.HireRequestId,
                        principalTable: "HireRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HireContract_Profile_WorkerProfileId",
                        column: x => x.WorkerProfileId,
                        principalTable: "Profile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HireStatusHistory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HireRequestId = table.Column<int>(type: "int", nullable: false),
                    FromStatus = table.Column<int>(type: "int", nullable: true),
                    ToStatus = table.Column<int>(type: "int", nullable: false),
                    ActorUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ActorRole = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    ChangedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HireStatusHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HireStatusHistory_HireRequest_HireRequestId",
                        column: x => x.HireRequestId,
                        principalTable: "HireRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Notification_RelatedEntityId_Type",
                table: "Notification",
                columns: new[] { "RelatedEntityId", "Type" });

            migrationBuilder.CreateIndex(
                name: "IX_Notification_UserId_IsRead",
                table: "Notification",
                columns: new[] { "UserId", "IsRead" });

            migrationBuilder.CreateIndex(
                name: "IX_HireContract_EmployerProfileId_Status",
                table: "HireContract",
                columns: new[] { "EmployerProfileId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_HireContract_HireRequestId",
                table: "HireContract",
                column: "HireRequestId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HireContract_WorkerProfileId_Status",
                table: "HireContract",
                columns: new[] { "WorkerProfileId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_HireRequest_EmployerProfileId_Status",
                table: "HireRequest",
                columns: new[] { "EmployerProfileId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_HireRequest_ExpiresAt",
                table: "HireRequest",
                column: "ExpiresAt");

            migrationBuilder.CreateIndex(
                name: "IX_HireRequest_ProfileOccupationId",
                table: "HireRequest",
                column: "ProfileOccupationId");

            migrationBuilder.CreateIndex(
                name: "IX_HireRequest_ProfileUnlockId",
                table: "HireRequest",
                column: "ProfileUnlockId");

            migrationBuilder.CreateIndex(
                name: "IX_HireRequest_WorkerProfileId_EmployerProfileId_Status",
                table: "HireRequest",
                columns: new[] { "WorkerProfileId", "EmployerProfileId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_HireRequest_WorkerProfileId_Status",
                table: "HireRequest",
                columns: new[] { "WorkerProfileId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_HireStatusHistory_ActorUserId",
                table: "HireStatusHistory",
                column: "ActorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_HireStatusHistory_HireRequestId_ChangedAt",
                table: "HireStatusHistory",
                columns: new[] { "HireRequestId", "ChangedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HireContract");

            migrationBuilder.DropTable(
                name: "HireStatusHistory");

            migrationBuilder.DropTable(
                name: "HireRequest");

            migrationBuilder.DropIndex(
                name: "IX_Notification_RelatedEntityId_Type",
                table: "Notification");

            migrationBuilder.DropIndex(
                name: "IX_Notification_UserId_IsRead",
                table: "Notification");

            migrationBuilder.CreateIndex(
                name: "IX_Notification_UserId",
                table: "Notification",
                column: "UserId");
        }
    }
}
