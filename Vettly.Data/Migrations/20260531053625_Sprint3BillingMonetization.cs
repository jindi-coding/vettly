// <copyright file="20260531053625_Sprint3BillingMonetization.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Vettly.Data.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class Sprint3BillingMonetization : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EmployerSubscriptionId",
                table: "Payment",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WorkerAccessId",
                table: "Payment",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "BillingEntitlement",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    EntitlementType = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ActivatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Metadata = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BillingEntitlement", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BillingEntitlement_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BillingPlan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    PlanType = table.Column<int>(type: "int", nullable: false),
                    DurationDays = table.Column<int>(type: "int", nullable: true),
                    CreditAmount = table.Column<int>(type: "int", nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    IsRecurring = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Metadata = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BillingPlan", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PaymentTransaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaymentId = table.Column<int>(type: "int", nullable: false),
                    TransactionType = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Provider = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    ProviderReference = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    ProviderTransactionId = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProcessedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FailureReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RequestPayload = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ResponsePayload = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    RetryCount = table.Column<int>(type: "int", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentTransaction", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaymentTransaction_Payment_PaymentId",
                        column: x => x.PaymentId,
                        principalTable: "Payment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EmployerSubscription",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployerProfileId = table.Column<int>(type: "int", nullable: false),
                    BillingPlanId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    IncludedUnlockCredits = table.Column<int>(type: "int", nullable: false),
                    RemainingUnlockCredits = table.Column<int>(type: "int", nullable: false),
                    LastRenewalDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RenewalReminderSent = table.Column<bool>(type: "bit", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployerSubscription", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmployerSubscription_BillingPlan_BillingPlanId",
                        column: x => x.BillingPlanId,
                        principalTable: "BillingPlan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EmployerSubscription_EmployerProfile_EmployerProfileId",
                        column: x => x.EmployerProfileId,
                        principalTable: "EmployerProfile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WorkerAccess",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkerProfileId = table.Column<int>(type: "int", nullable: false),
                    BillingPlanId = table.Column<int>(type: "int", nullable: false),
                    AccessStartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AccessExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    RenewalReminderSent = table.Column<bool>(type: "bit", nullable: false),
                    LastRenewalDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkerAccess", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkerAccess_BillingPlan_BillingPlanId",
                        column: x => x.BillingPlanId,
                        principalTable: "BillingPlan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkerAccess_Profile_WorkerProfileId",
                        column: x => x.WorkerProfileId,
                        principalTable: "Profile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProfileUnlockCredit",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployerProfileId = table.Column<int>(type: "int", nullable: false),
                    BillingPlanId = table.Column<int>(type: "int", nullable: false),
                    TotalCredits = table.Column<int>(type: "int", nullable: false),
                    RemainingCredits = table.Column<int>(type: "int", nullable: false),
                    ConsumedCredits = table.Column<int>(type: "int", nullable: false),
                    IssuedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EmployerSubscriptionId = table.Column<int>(type: "int", nullable: true),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfileUnlockCredit", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProfileUnlockCredit_BillingPlan_BillingPlanId",
                        column: x => x.BillingPlanId,
                        principalTable: "BillingPlan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProfileUnlockCredit_EmployerProfile_EmployerProfileId",
                        column: x => x.EmployerProfileId,
                        principalTable: "EmployerProfile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProfileUnlockCredit_EmployerSubscription_EmployerSubscriptionId",
                        column: x => x.EmployerSubscriptionId,
                        principalTable: "EmployerSubscription",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProfileUnlockTransaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProfileUnlockCreditId = table.Column<int>(type: "int", nullable: false),
                    EmployerProfileId = table.Column<int>(type: "int", nullable: false),
                    WorkerProfileId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_ProfileUnlockTransaction", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProfileUnlockTransaction_EmployerProfile_EmployerProfileId",
                        column: x => x.EmployerProfileId,
                        principalTable: "EmployerProfile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProfileUnlockTransaction_ProfileUnlockCredit_ProfileUnlockCreditId",
                        column: x => x.ProfileUnlockCreditId,
                        principalTable: "ProfileUnlockCredit",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProfileUnlockTransaction_Profile_WorkerProfileId",
                        column: x => x.WorkerProfileId,
                        principalTable: "Profile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "BillingPlan",
                columns: new[] { "Id", "Code", "CreatedDate", "CreatedUser", "CreditAmount", "Currency", "Description", "DisplayOrder", "DurationDays", "IsActive", "IsRecurring", "Metadata", "Name", "PlanType", "Price", "UpdatedDate", "UpdatedUser" },
                values: new object[,]
                {
                    { 1, "EMPLOYER_STARTER", new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", 10, "ZAR", "Monthly employer access with included unlock credits.", 1, 30, true, false, string.Empty, "Employer Starter", 5, 299.00m, null, string.Empty },
                    { 2, "EMPLOYER_PRO", new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", 25, "ZAR", "Expanded employer access with more unlock credits.", 2, 30, true, false, string.Empty, "Employer Professional", 2, 599.00m, null, string.Empty },
                    { 3, "UNLOCK_PACK_5", new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", 5, "ZAR", "One-time purchase of 5 profile unlock credits.", 3, null, true, false, string.Empty, "5 Unlock Credits", 3, 149.00m, null, string.Empty },
                    { 4, "UNLOCK_PACK_15", new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", 15, "ZAR", "One-time purchase of 15 profile unlock credits.", 4, null, true, false, string.Empty, "15 Unlock Credits", 3, 399.00m, null, string.Empty },
                    { 5, "WORKER_VERIFICATION", new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", null, "ZAR", "Six-month worker verification and marketplace access.", 5, 180, true, false, string.Empty, "Worker Verification Access", 6, 199.00m, null, string.Empty },
                    { 6, "PREMIUM_SUPPORT", new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", null, "ZAR", "Priority employer support add-on.", 6, 30, true, false, string.Empty, "Premium Support", 4, 99.00m, null, string.Empty },
                });

            migrationBuilder.CreateIndex(
                name: "IX_Payment_EmployerSubscriptionId",
                table: "Payment",
                column: "EmployerSubscriptionId");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_WorkerAccessId",
                table: "Payment",
                column: "WorkerAccessId");

            migrationBuilder.CreateIndex(
                name: "IX_BillingEntitlement_ExpiresAt",
                table: "BillingEntitlement",
                column: "ExpiresAt");

            migrationBuilder.CreateIndex(
                name: "IX_BillingEntitlement_Status",
                table: "BillingEntitlement",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_BillingEntitlement_UserId",
                table: "BillingEntitlement",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_BillingEntitlement_UserId_EntitlementType",
                table: "BillingEntitlement",
                columns: new[] { "UserId", "EntitlementType" });

            migrationBuilder.CreateIndex(
                name: "IX_BillingPlan_Code",
                table: "BillingPlan",
                column: "Code",
                unique: true,
                filter: "[Code] <> ''");

            migrationBuilder.CreateIndex(
                name: "IX_BillingPlan_DisplayOrder",
                table: "BillingPlan",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_BillingPlan_IsActive",
                table: "BillingPlan",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_BillingPlan_PlanType",
                table: "BillingPlan",
                column: "PlanType");

            migrationBuilder.CreateIndex(
                name: "IX_EmployerSubscription_BillingPlanId",
                table: "EmployerSubscription",
                column: "BillingPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployerSubscription_EmployerProfileId_IsActive",
                table: "EmployerSubscription",
                columns: new[] { "EmployerProfileId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_EmployerSubscription_EmployerProfileId_Status",
                table: "EmployerSubscription",
                columns: new[] { "EmployerProfileId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_EmployerSubscription_ExpiryDate",
                table: "EmployerSubscription",
                column: "ExpiryDate");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTransaction_PaymentId",
                table: "PaymentTransaction",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTransaction_Provider_ProviderReference",
                table: "PaymentTransaction",
                columns: new[] { "Provider", "ProviderReference" },
                unique: true,
                filter: "[ProviderReference] <> ''");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTransaction_ProviderTransactionId",
                table: "PaymentTransaction",
                column: "ProviderTransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTransaction_Status",
                table: "PaymentTransaction",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileUnlockCredit_BillingPlanId",
                table: "ProfileUnlockCredit",
                column: "BillingPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileUnlockCredit_EmployerProfileId",
                table: "ProfileUnlockCredit",
                column: "EmployerProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileUnlockCredit_EmployerProfileId_IsActive",
                table: "ProfileUnlockCredit",
                columns: new[] { "EmployerProfileId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_ProfileUnlockCredit_EmployerSubscriptionId",
                table: "ProfileUnlockCredit",
                column: "EmployerSubscriptionId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileUnlockCredit_ExpiryDate",
                table: "ProfileUnlockCredit",
                column: "ExpiryDate");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileUnlockTransaction_ConsumedAt",
                table: "ProfileUnlockTransaction",
                column: "ConsumedAt");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileUnlockTransaction_EmployerProfileId_WorkerProfileId",
                table: "ProfileUnlockTransaction",
                columns: new[] { "EmployerProfileId", "WorkerProfileId" });

            migrationBuilder.CreateIndex(
                name: "IX_ProfileUnlockTransaction_ProfileUnlockCreditId",
                table: "ProfileUnlockTransaction",
                column: "ProfileUnlockCreditId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileUnlockTransaction_WorkerProfileId",
                table: "ProfileUnlockTransaction",
                column: "WorkerProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerAccess_AccessExpiryDate",
                table: "WorkerAccess",
                column: "AccessExpiryDate");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerAccess_BillingPlanId",
                table: "WorkerAccess",
                column: "BillingPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerAccess_WorkerProfileId_IsActive",
                table: "WorkerAccess",
                columns: new[] { "WorkerProfileId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_WorkerAccess_WorkerProfileId_Status",
                table: "WorkerAccess",
                columns: new[] { "WorkerProfileId", "Status" });

            migrationBuilder.AddForeignKey(
                name: "FK_Payment_EmployerSubscription_EmployerSubscriptionId",
                table: "Payment",
                column: "EmployerSubscriptionId",
                principalTable: "EmployerSubscription",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Payment_WorkerAccess_WorkerAccessId",
                table: "Payment",
                column: "WorkerAccessId",
                principalTable: "WorkerAccess",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payment_EmployerSubscription_EmployerSubscriptionId",
                table: "Payment");

            migrationBuilder.DropForeignKey(
                name: "FK_Payment_WorkerAccess_WorkerAccessId",
                table: "Payment");

            migrationBuilder.DropTable(
                name: "BillingEntitlement");

            migrationBuilder.DropTable(
                name: "PaymentTransaction");

            migrationBuilder.DropTable(
                name: "ProfileUnlockTransaction");

            migrationBuilder.DropTable(
                name: "WorkerAccess");

            migrationBuilder.DropTable(
                name: "ProfileUnlockCredit");

            migrationBuilder.DropTable(
                name: "EmployerSubscription");

            migrationBuilder.DropTable(
                name: "BillingPlan");

            migrationBuilder.DropIndex(
                name: "IX_Payment_EmployerSubscriptionId",
                table: "Payment");

            migrationBuilder.DropIndex(
                name: "IX_Payment_WorkerAccessId",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "EmployerSubscriptionId",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "WorkerAccessId",
                table: "Payment");
        }
    }
}
