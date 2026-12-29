// <copyright file="20260525215634_Phase2WorkerOnboardingWorkflow.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class Phase2WorkerOnboardingWorkflow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProfileOccupation_Vehicle_VehicleId",
                table: "ProfileOccupation");

            migrationBuilder.DropForeignKey(
                name: "FK_ProfileUnlock_ServiceProviderProfile_ServiceProviderProfileEntityId",
                table: "ProfileUnlock");

            migrationBuilder.DropForeignKey(
                name: "FK_Subscription_ServiceProviderProfile_ServiceProviderProfileEntityId",
                table: "Subscription");

            migrationBuilder.DropTable(
                name: "ServiceProviderProfile");

            migrationBuilder.DropIndex(
                name: "IX_ProfileOccupation_ProfileId",
                table: "ProfileOccupation");

            migrationBuilder.DropIndex(
                name: "IX_Address_ProfileId",
                table: "Address");

            migrationBuilder.RenameColumn(
                name: "ServiceProviderProfileEntityId",
                table: "Subscription",
                newName: "EmployerProfileEntityId");

            migrationBuilder.RenameIndex(
                name: "IX_Subscription_ServiceProviderProfileEntityId",
                table: "Subscription",
                newName: "IX_Subscription_EmployerProfileEntityId");

            migrationBuilder.RenameColumn(
                name: "ServiceProviderProfileEntityId",
                table: "ProfileUnlock",
                newName: "EmployerProfileEntityId");

            migrationBuilder.RenameIndex(
                name: "IX_ProfileUnlock_ServiceProviderProfileEntityId",
                table: "ProfileUnlock",
                newName: "IX_ProfileUnlock_EmployerProfileEntityId");

            migrationBuilder.AlterColumn<int>(
                name: "VehicleId",
                table: "ProfileOccupation",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "PassportNumber",
                table: "Profile",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "LastName",
                table: "Profile",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "IdentityNumber",
                table: "Profile",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "FirstName",
                table: "Profile",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "CompletenessPercentage",
                table: "Profile",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "OnboardingSubmittedAt",
                table: "Profile",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WorkerStatus",
                table: "Profile",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "GoogleId",
                table: "AspNetUsers",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "AccountStatus",
                table: "AspNetUsers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastLoginAt",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SuspendedAt",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SuspendedReason",
                table: "AspNetUsers",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AlterColumn<string>(
                name: "Location",
                table: "Address",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateTable(
                name: "EmployerProfile",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubscriptionTier = table.Column<int>(type: "int", nullable: true),
                    HasVehicle = table.Column<bool>(type: "bit", nullable: false),
                    IsLookingForWorkers = table.Column<bool>(type: "bit", nullable: false),
                    ProfileAccessCount = table.Column<int>(type: "int", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployerProfile", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmployerProfile_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RefreshToken",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TokenHash = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    JwtId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RevokedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReplacedByTokenHash = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    CreatedByIp = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    RevokedByIp = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    RevocationReason = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshToken", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshToken_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProfileOccupation_ProfileId_OccupationId",
                table: "ProfileOccupation",
                columns: new[] { "ProfileId", "OccupationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProfileOccupation_VerificationStatus",
                table: "ProfileOccupation",
                column: "VerificationStatus");

            migrationBuilder.CreateIndex(
                name: "IX_Profile_WorkerStatus",
                table: "Profile",
                column: "WorkerStatus");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_AccountStatus",
                table: "AspNetUsers",
                column: "AccountStatus");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_GoogleId",
                table: "AspNetUsers",
                column: "GoogleId");

            migrationBuilder.CreateIndex(
                name: "IX_Address_ProfileId_AddressType",
                table: "Address",
                columns: new[] { "ProfileId", "AddressType" });

            migrationBuilder.CreateIndex(
                name: "IX_EmployerProfile_UserId",
                table: "EmployerProfile",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshToken_ExpiresAt",
                table: "RefreshToken",
                column: "ExpiresAt");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshToken_TokenHash",
                table: "RefreshToken",
                column: "TokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshToken_UserId_JwtId",
                table: "RefreshToken",
                columns: new[] { "UserId", "JwtId" });

            migrationBuilder.AddForeignKey(
                name: "FK_ProfileOccupation_Vehicle_VehicleId",
                table: "ProfileOccupation",
                column: "VehicleId",
                principalTable: "Vehicle",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProfileUnlock_EmployerProfile_EmployerProfileEntityId",
                table: "ProfileUnlock",
                column: "EmployerProfileEntityId",
                principalTable: "EmployerProfile",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Subscription_EmployerProfile_EmployerProfileEntityId",
                table: "Subscription",
                column: "EmployerProfileEntityId",
                principalTable: "EmployerProfile",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProfileOccupation_Vehicle_VehicleId",
                table: "ProfileOccupation");

            migrationBuilder.DropForeignKey(
                name: "FK_ProfileUnlock_EmployerProfile_EmployerProfileEntityId",
                table: "ProfileUnlock");

            migrationBuilder.DropForeignKey(
                name: "FK_Subscription_EmployerProfile_EmployerProfileEntityId",
                table: "Subscription");

            migrationBuilder.DropTable(
                name: "EmployerProfile");

            migrationBuilder.DropTable(
                name: "RefreshToken");

            migrationBuilder.DropIndex(
                name: "IX_ProfileOccupation_ProfileId_OccupationId",
                table: "ProfileOccupation");

            migrationBuilder.DropIndex(
                name: "IX_ProfileOccupation_VerificationStatus",
                table: "ProfileOccupation");

            migrationBuilder.DropIndex(
                name: "IX_Profile_WorkerStatus",
                table: "Profile");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_AccountStatus",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_GoogleId",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "IX_Address_ProfileId_AddressType",
                table: "Address");

            migrationBuilder.DropColumn(
                name: "CompletenessPercentage",
                table: "Profile");

            migrationBuilder.DropColumn(
                name: "OnboardingSubmittedAt",
                table: "Profile");

            migrationBuilder.DropColumn(
                name: "WorkerStatus",
                table: "Profile");

            migrationBuilder.DropColumn(
                name: "AccountStatus",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "LastLoginAt",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "SuspendedAt",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "SuspendedReason",
                table: "AspNetUsers");

            migrationBuilder.RenameColumn(
                name: "EmployerProfileEntityId",
                table: "Subscription",
                newName: "ServiceProviderProfileEntityId");

            migrationBuilder.RenameIndex(
                name: "IX_Subscription_EmployerProfileEntityId",
                table: "Subscription",
                newName: "IX_Subscription_ServiceProviderProfileEntityId");

            migrationBuilder.RenameColumn(
                name: "EmployerProfileEntityId",
                table: "ProfileUnlock",
                newName: "ServiceProviderProfileEntityId");

            migrationBuilder.RenameIndex(
                name: "IX_ProfileUnlock_EmployerProfileEntityId",
                table: "ProfileUnlock",
                newName: "IX_ProfileUnlock_ServiceProviderProfileEntityId");

            migrationBuilder.AlterColumn<int>(
                name: "VehicleId",
                table: "ProfileOccupation",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PassportNumber",
                table: "Profile",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "LastName",
                table: "Profile",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "IdentityNumber",
                table: "Profile",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "FirstName",
                table: "Profile",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "GoogleId",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "Location",
                table: "Address",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250);

            migrationBuilder.CreateTable(
                name: "ServiceProviderProfile",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HasVehicle = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsLookingForWorkers = table.Column<bool>(type: "bit", nullable: false),
                    ProfileAccessCount = table.Column<int>(type: "int", nullable: false),
                    SubscriptionTier = table.Column<int>(type: "int", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceProviderProfile", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServiceProviderProfile_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProfileOccupation_ProfileId",
                table: "ProfileOccupation",
                column: "ProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_Address_ProfileId",
                table: "Address",
                column: "ProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceProviderProfile_UserId",
                table: "ServiceProviderProfile",
                column: "UserId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ProfileOccupation_Vehicle_VehicleId",
                table: "ProfileOccupation",
                column: "VehicleId",
                principalTable: "Vehicle",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProfileUnlock_ServiceProviderProfile_ServiceProviderProfileEntityId",
                table: "ProfileUnlock",
                column: "ServiceProviderProfileEntityId",
                principalTable: "ServiceProviderProfile",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Subscription_ServiceProviderProfile_ServiceProviderProfileEntityId",
                table: "Subscription",
                column: "ServiceProviderProfileEntityId",
                principalTable: "ServiceProviderProfile",
                principalColumn: "Id");
        }
    }
}
