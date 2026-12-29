// <copyright file="20260525225928_Phase6PaymentsSubscriptions.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class Phase6PaymentsSubscriptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Subscription_UserId",
                table: "Subscription");

            migrationBuilder.DropIndex(
                name: "IX_ProfileUnlock_ProfileId",
                table: "ProfileUnlock");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Subscription",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AlterColumn<string>(
                name: "ProviderReference",
                table: "Payment",
                type: "nvarchar(160)",
                maxLength: 160,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Provider",
                table: "Payment",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "FailureReason",
                table: "Payment",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IdempotencyKey",
                table: "Payment",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastAttemptAt",
                table: "Payment",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastWebhookEventId",
                table: "Payment",
                type: "nvarchar(160)",
                maxLength: 160,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<DateTime>(
                name: "NextRetryAt",
                table: "Payment",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OccupationPricingId",
                table: "Payment",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentReference",
                table: "Payment",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: false,
                defaultValueSql: "CONCAT('LEGACY-', CONVERT(nvarchar(36), NEWID()))");

            migrationBuilder.AddColumn<string>(
                name: "PaymentUrl",
                table: "Payment",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<string>(
                name: "ProviderStatus",
                table: "Payment",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<string>(
                name: "ProviderTransactionId",
                table: "Payment",
                type: "nvarchar(160)",
                maxLength: 160,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReconciledAt",
                table: "Payment",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RetryCount",
                table: "Payment",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "WorkerProfileId",
                table: "Payment",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PaymentAudit",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaymentId = table.Column<int>(type: "int", nullable: false),
                    FromStatus = table.Column<int>(type: "int", nullable: false),
                    ToStatus = table.Column<int>(type: "int", nullable: false),
                    Provider = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    ProviderReference = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    ProviderTransactionId = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    EventType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    OccurredAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentAudit", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaymentAudit_Payment_PaymentId",
                        column: x => x.PaymentId,
                        principalTable: "Payment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PaymentWebhookEvent",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Provider = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    EventId = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    PaymentReference = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    ProviderReference = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    PayloadHash = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Signature = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsValid = table.Column<bool>(type: "bit", nullable: false),
                    WasReplay = table.Column<bool>(type: "bit", nullable: false),
                    ReceivedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProcessedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentWebhookEvent", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Subscription_EndDate",
                table: "Subscription",
                column: "EndDate");

            migrationBuilder.CreateIndex(
                name: "IX_Subscription_UserId_Status",
                table: "Subscription",
                columns: new[] { "UserId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_ProfileUnlock_ProfileId_ExpiresAt",
                table: "ProfileUnlock",
                columns: new[] { "ProfileId", "ExpiresAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Payment_IdempotencyKey",
                table: "Payment",
                column: "IdempotencyKey");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_NextRetryAt",
                table: "Payment",
                column: "NextRetryAt");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_OccupationPricingId",
                table: "Payment",
                column: "OccupationPricingId");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_PaymentReference",
                table: "Payment",
                column: "PaymentReference",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Payment_Provider_ProviderReference",
                table: "Payment",
                columns: new[] { "Provider", "ProviderReference" },
                unique: true,
                filter: "[ProviderReference] <> ''");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_ProviderTransactionId",
                table: "Payment",
                column: "ProviderTransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_Status",
                table: "Payment",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_WorkerProfileId",
                table: "Payment",
                column: "WorkerProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentAudit_PaymentId_OccurredAt",
                table: "PaymentAudit",
                columns: new[] { "PaymentId", "OccurredAt" });

            migrationBuilder.CreateIndex(
                name: "IX_PaymentWebhookEvent_PayloadHash",
                table: "PaymentWebhookEvent",
                column: "PayloadHash");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentWebhookEvent_PaymentReference",
                table: "PaymentWebhookEvent",
                column: "PaymentReference");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentWebhookEvent_Provider_EventId",
                table: "PaymentWebhookEvent",
                columns: new[] { "Provider", "EventId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Payment_OccupationPricing_OccupationPricingId",
                table: "Payment",
                column: "OccupationPricingId",
                principalTable: "OccupationPricing",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Payment_Profile_WorkerProfileId",
                table: "Payment",
                column: "WorkerProfileId",
                principalTable: "Profile",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payment_OccupationPricing_OccupationPricingId",
                table: "Payment");

            migrationBuilder.DropForeignKey(
                name: "FK_Payment_Profile_WorkerProfileId",
                table: "Payment");

            migrationBuilder.DropTable(
                name: "PaymentAudit");

            migrationBuilder.DropTable(
                name: "PaymentWebhookEvent");

            migrationBuilder.DropIndex(
                name: "IX_Subscription_EndDate",
                table: "Subscription");

            migrationBuilder.DropIndex(
                name: "IX_Subscription_UserId_Status",
                table: "Subscription");

            migrationBuilder.DropIndex(
                name: "IX_ProfileUnlock_ProfileId_ExpiresAt",
                table: "ProfileUnlock");

            migrationBuilder.DropIndex(
                name: "IX_Payment_IdempotencyKey",
                table: "Payment");

            migrationBuilder.DropIndex(
                name: "IX_Payment_NextRetryAt",
                table: "Payment");

            migrationBuilder.DropIndex(
                name: "IX_Payment_OccupationPricingId",
                table: "Payment");

            migrationBuilder.DropIndex(
                name: "IX_Payment_PaymentReference",
                table: "Payment");

            migrationBuilder.DropIndex(
                name: "IX_Payment_Provider_ProviderReference",
                table: "Payment");

            migrationBuilder.DropIndex(
                name: "IX_Payment_ProviderTransactionId",
                table: "Payment");

            migrationBuilder.DropIndex(
                name: "IX_Payment_Status",
                table: "Payment");

            migrationBuilder.DropIndex(
                name: "IX_Payment_WorkerProfileId",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Subscription");

            migrationBuilder.DropColumn(
                name: "IdempotencyKey",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "LastAttemptAt",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "LastWebhookEventId",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "NextRetryAt",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "OccupationPricingId",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "PaymentReference",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "PaymentUrl",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "ProviderStatus",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "ProviderTransactionId",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "ReconciledAt",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "RetryCount",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "WorkerProfileId",
                table: "Payment");

            migrationBuilder.AlterColumn<string>(
                name: "ProviderReference",
                table: "Payment",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(160)",
                oldMaxLength: 160);

            migrationBuilder.AlterColumn<string>(
                name: "Provider",
                table: "Payment",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(80)",
                oldMaxLength: 80);

            migrationBuilder.AlterColumn<string>(
                name: "FailureReason",
                table: "Payment",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Subscription_UserId",
                table: "Subscription",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileUnlock_ProfileId",
                table: "ProfileUnlock",
                column: "ProfileId");
        }
    }
}
