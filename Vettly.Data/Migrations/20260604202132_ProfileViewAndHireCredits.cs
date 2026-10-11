// <copyright file="20260604202132_ProfileViewAndHireCredits.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class ProfileViewAndHireCredits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IncludedHireCredits",
                table: "EmployerSubscription",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RemainingHireCredits",
                table: "EmployerSubscription",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "HireCreditAmount",
                table: "BillingPlan",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ViewCreditAmount",
                table: "BillingPlan",
                type: "int",
                nullable: true);

            migrationBuilder.Sql(
                "UPDATE BillingPlan SET ViewCreditAmount = CreditAmount WHERE ViewCreditAmount IS NULL AND CreditAmount IS NOT NULL");

            migrationBuilder.CreateTable(
                name: "HireCreditPool",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployerProfileId = table.Column<int>(type: "int", nullable: false),
                    BillingPlanId = table.Column<int>(type: "int", nullable: false),
                    EmployerSubscriptionId = table.Column<int>(type: "int", nullable: true),
                    TotalCredits = table.Column<int>(type: "int", nullable: false),
                    RemainingCredits = table.Column<int>(type: "int", nullable: false),
                    ConsumedCredits = table.Column<int>(type: "int", nullable: false),
                    IssuedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HireCreditPool", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HireCreditPool_BillingPlan_BillingPlanId",
                        column: x => x.BillingPlanId,
                        principalTable: "BillingPlan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HireCreditPool_EmployerProfile_EmployerProfileId",
                        column: x => x.EmployerProfileId,
                        principalTable: "EmployerProfile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HireCreditPool_EmployerSubscription_EmployerSubscriptionId",
                        column: x => x.EmployerSubscriptionId,
                        principalTable: "EmployerSubscription",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HireCreditTransaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HireCreditPoolId = table.Column<int>(type: "int", nullable: false),
                    EmployerProfileId = table.Column<int>(type: "int", nullable: false),
                    WorkerProfileId = table.Column<int>(type: "int", nullable: false),
                    HireRequestId = table.Column<int>(type: "int", nullable: true),
                    CreditsConsumed = table.Column<int>(type: "int", nullable: false),
                    ConsumedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HireCreditTransaction", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HireCreditTransaction_EmployerProfile_EmployerProfileId",
                        column: x => x.EmployerProfileId,
                        principalTable: "EmployerProfile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HireCreditTransaction_HireCreditPool_HireCreditPoolId",
                        column: x => x.HireCreditPoolId,
                        principalTable: "HireCreditPool",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HireCreditTransaction_HireRequest_HireRequestId",
                        column: x => x.HireRequestId,
                        principalTable: "HireRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HireCreditTransaction_Profile_WorkerProfileId",
                        column: x => x.WorkerProfileId,
                        principalTable: "Profile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "BillingPlan",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "HireCreditAmount", "ViewCreditAmount" },
                values: new object[] { "6 months of employer platform access with 3 included profile view credits. Ideal for occasional hiring.", 1, 3 });

            migrationBuilder.UpdateData(
                table: "BillingPlan",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "HireCreditAmount", "ViewCreditAmount" },
                values: new object[] { "6 months of employer platform access with 10 included profile view credits. Built for growing SMEs.", 3, 10 });

            migrationBuilder.UpdateData(
                table: "BillingPlan",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "HireCreditAmount", "Name", "ViewCreditAmount" },
                values: new object[] { "One-time purchase of 5 profile view credits. Each credit reveals a worker's contact details.", 0, "5 Profile View Credits", 5 });

            migrationBuilder.UpdateData(
                table: "BillingPlan",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Description", "HireCreditAmount", "Name", "ViewCreditAmount" },
                values: new object[] { "One-time purchase of 10 profile view credits.", 0, "10 Profile View Credits", 10 });

            migrationBuilder.UpdateData(
                table: "BillingPlan",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "HireCreditAmount", "ViewCreditAmount" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "BillingPlan",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "HireCreditAmount", "ViewCreditAmount" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "BillingPlan",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Description", "HireCreditAmount", "ViewCreditAmount" },
                values: new object[] { "6 months of employer platform access with 25 included profile view credits. For recruitment firms and high-volume hiring.", 10, 25 });

            migrationBuilder.UpdateData(
                table: "BillingPlan",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Description", "HireCreditAmount", "Name", "ViewCreditAmount" },
                values: new object[] { "One-time purchase of 20 profile view credits.", 0, "20 Profile View Credits", 20 });

            migrationBuilder.UpdateData(
                table: "BillingPlan",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Description", "HireCreditAmount", "Name", "ViewCreditAmount" },
                values: new object[] { "One-time purchase of 30 profile view credits. Best value for high-volume profile review.", 0, "30 Profile View Credits", 30 });

            migrationBuilder.CreateIndex(
                name: "IX_HireCreditPool_BillingPlanId",
                table: "HireCreditPool",
                column: "BillingPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_HireCreditPool_EmployerProfileId",
                table: "HireCreditPool",
                column: "EmployerProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_HireCreditPool_EmployerProfileId_IsActive",
                table: "HireCreditPool",
                columns: new[] { "EmployerProfileId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_HireCreditPool_EmployerSubscriptionId",
                table: "HireCreditPool",
                column: "EmployerSubscriptionId");

            migrationBuilder.CreateIndex(
                name: "IX_HireCreditPool_ExpiryDate",
                table: "HireCreditPool",
                column: "ExpiryDate");

            migrationBuilder.CreateIndex(
                name: "IX_HireCreditTransaction_ConsumedAt",
                table: "HireCreditTransaction",
                column: "ConsumedAt");

            migrationBuilder.CreateIndex(
                name: "IX_HireCreditTransaction_EmployerProfileId_WorkerProfileId",
                table: "HireCreditTransaction",
                columns: new[] { "EmployerProfileId", "WorkerProfileId" });

            migrationBuilder.CreateIndex(
                name: "IX_HireCreditTransaction_HireCreditPoolId",
                table: "HireCreditTransaction",
                column: "HireCreditPoolId");

            migrationBuilder.CreateIndex(
                name: "IX_HireCreditTransaction_HireRequestId",
                table: "HireCreditTransaction",
                column: "HireRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_HireCreditTransaction_WorkerProfileId",
                table: "HireCreditTransaction",
                column: "WorkerProfileId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HireCreditTransaction");

            migrationBuilder.DropTable(
                name: "HireCreditPool");

            migrationBuilder.DropColumn(
                name: "IncludedHireCredits",
                table: "EmployerSubscription");

            migrationBuilder.DropColumn(
                name: "RemainingHireCredits",
                table: "EmployerSubscription");

            migrationBuilder.DropColumn(
                name: "HireCreditAmount",
                table: "BillingPlan");

            migrationBuilder.DropColumn(
                name: "ViewCreditAmount",
                table: "BillingPlan");

            migrationBuilder.UpdateData(
                table: "BillingPlan",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "6 months of employer platform access with 3 included worker profile unlocks. Ideal for occasional hiring.");

            migrationBuilder.UpdateData(
                table: "BillingPlan",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "6 months of employer platform access with 10 included worker profile unlocks. Built for growing SMEs.");

            migrationBuilder.UpdateData(
                table: "BillingPlan",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "Name" },
                values: new object[] { "One-time purchase of 5 profile unlock credits. Each credit reveals a worker's contact details and enables hiring.", "5 Unlock Credits" });

            migrationBuilder.UpdateData(
                table: "BillingPlan",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Description", "Name" },
                values: new object[] { "One-time purchase of 10 profile unlock credits.", "10 Unlock Credits" });

            migrationBuilder.UpdateData(
                table: "BillingPlan",
                keyColumn: "Id",
                keyValue: 7,
                column: "Description",
                value: "6 months of employer platform access with 25 included worker profile unlocks. For recruitment firms and high-volume hiring.");

            migrationBuilder.UpdateData(
                table: "BillingPlan",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Description", "Name" },
                values: new object[] { "One-time purchase of 20 profile unlock credits.", "20 Unlock Credits" });

            migrationBuilder.UpdateData(
                table: "BillingPlan",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Description", "Name" },
                values: new object[] { "One-time purchase of 30 profile unlock credits. Best value for high-volume hiring.", "30 Unlock Credits" });
        }
    }
}
