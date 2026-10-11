// <copyright file="20260530182624_Ratings.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class Ratings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmployerTrustScores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployerProfileId = table.Column<int>(type: "int", nullable: false),
                    AverageRatingScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    PaymentReliabilityScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    CommunicationScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    WorkConditionsScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    RespectProfessionalismScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    WouldWorkAgainScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    CompletedEngagementScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    DisputePenaltyScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    FinalEmployerTrustScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    LastCalculatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployerTrustScores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmployerTrustScores_EmployerProfile_EmployerProfileId",
                        column: x => x.EmployerProfileId,
                        principalTable: "EmployerProfile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EngagementReviewCycles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HireRequestId = table.Column<int>(type: "int", nullable: false),
                    CycleNumber = table.Column<int>(type: "int", nullable: false),
                    CycleStartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CycleEndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EngagementReviewCycles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EngagementReviewCycles_HireRequest_HireRequestId",
                        column: x => x.HireRequestId,
                        principalTable: "HireRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReputationProfiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ProfileId = table.Column<int>(type: "int", nullable: true),
                    ProfileType = table.Column<int>(type: "int", nullable: false),
                    AverageRating = table.Column<decimal>(type: "decimal(3,2)", precision: 3, scale: 2, nullable: false),
                    TotalRatings = table.Column<int>(type: "int", nullable: false),
                    ReliabilityScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    CommunicationScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    ProfessionalismScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    PaymentReliabilityScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    CompletionScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    TrustScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    LastCalculatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReputationProfiles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Ratings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HireRequestId = table.Column<int>(type: "int", nullable: false),
                    ReviewCycleId = table.Column<int>(type: "int", nullable: true),
                    ReviewerUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    RevieweeUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ReviewerType = table.Column<int>(type: "int", nullable: false),
                    RevieweeType = table.Column<int>(type: "int", nullable: false),
                    OverallScore = table.Column<decimal>(type: "decimal(3,2)", precision: 3, scale: 2, nullable: false),
                    Direction = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    SubmittedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsVisible = table.Column<bool>(type: "bit", nullable: false),
                    IsVerifiedEngagement = table.Column<bool>(type: "bit", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ratings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ratings_EngagementReviewCycles_ReviewCycleId",
                        column: x => x.ReviewCycleId,
                        principalTable: "EngagementReviewCycles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Ratings_HireRequest_HireRequestId",
                        column: x => x.HireRequestId,
                        principalTable: "HireRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReputationSnapshots",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReputationProfileId = table.Column<int>(type: "int", nullable: false),
                    SnapshotDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AverageRating = table.Column<decimal>(type: "decimal(3,2)", precision: 3, scale: 2, nullable: false),
                    TotalRatings = table.Column<int>(type: "int", nullable: false),
                    TrustScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    ReliabilityScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    CommunicationScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    PaymentReliabilityScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    CalculationMetadataJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReputationSnapshots", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReputationSnapshots_ReputationProfiles_ReputationProfileId",
                        column: x => x.ReputationProfileId,
                        principalTable: "ReputationProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RatingCriteriaScores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RatingId = table.Column<int>(type: "int", nullable: false),
                    CriteriaCode = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    CriteriaName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Score = table.Column<decimal>(type: "decimal(3,2)", precision: 3, scale: 2, nullable: false),
                    Weight = table.Column<decimal>(type: "decimal(5,4)", precision: 5, scale: 4, nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RatingCriteriaScores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RatingCriteriaScores_Ratings_RatingId",
                        column: x => x.RatingId,
                        principalTable: "Ratings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReviewDisputes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RatingId = table.Column<int>(type: "int", nullable: false),
                    RaisedByUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    AdminReviewerId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    AdminDecision = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    AdminNotes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    ResolvedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReviewDisputes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReviewDisputes_Ratings_RatingId",
                        column: x => x.RatingId,
                        principalTable: "Ratings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RatingId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Comment = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    IsPublic = table.Column<bool>(type: "bit", nullable: false),
                    Visibility = table.Column<int>(type: "int", nullable: false),
                    ModerationStatus = table.Column<int>(type: "int", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reviews_Ratings_RatingId",
                        column: x => x.RatingId,
                        principalTable: "Ratings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployerTrustScores_EmployerProfileId",
                table: "EmployerTrustScores",
                column: "EmployerProfileId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmployerTrustScores_FinalEmployerTrustScore",
                table: "EmployerTrustScores",
                column: "FinalEmployerTrustScore");

            migrationBuilder.CreateIndex(
                name: "IX_EngagementReviewCycles_HireRequestId",
                table: "EngagementReviewCycles",
                column: "HireRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_EngagementReviewCycles_HireRequestId_CycleNumber",
                table: "EngagementReviewCycles",
                columns: new[] { "HireRequestId", "CycleNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EngagementReviewCycles_Status",
                table: "EngagementReviewCycles",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_RatingCriteriaScores_RatingId",
                table: "RatingCriteriaScores",
                column: "RatingId");

            migrationBuilder.CreateIndex(
                name: "IX_RatingCriteriaScores_RatingId_CriteriaCode",
                table: "RatingCriteriaScores",
                columns: new[] { "RatingId", "CriteriaCode" });

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_Direction",
                table: "Ratings",
                column: "Direction");

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_HireRequestId",
                table: "Ratings",
                column: "HireRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_HireRequestId_ReviewerUserId_Direction",
                table: "Ratings",
                columns: new[] { "HireRequestId", "ReviewerUserId", "Direction" });

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_ReviewCycleId",
                table: "Ratings",
                column: "ReviewCycleId");

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_RevieweeUserId",
                table: "Ratings",
                column: "RevieweeUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_ReviewerUserId",
                table: "Ratings",
                column: "ReviewerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_ReviewerUserId_ReviewCycleId_Direction",
                table: "Ratings",
                columns: new[] { "ReviewerUserId", "ReviewCycleId", "Direction" },
                unique: true,
                filter: "[ReviewCycleId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_Status",
                table: "Ratings",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_ReputationProfiles_ProfileType",
                table: "ReputationProfiles",
                column: "ProfileType");

            migrationBuilder.CreateIndex(
                name: "IX_ReputationProfiles_UserId",
                table: "ReputationProfiles",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ReputationProfiles_UserId_ProfileType",
                table: "ReputationProfiles",
                columns: new[] { "UserId", "ProfileType" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReputationSnapshots_ReputationProfileId_SnapshotDate",
                table: "ReputationSnapshots",
                columns: new[] { "ReputationProfileId", "SnapshotDate" });

            migrationBuilder.CreateIndex(
                name: "IX_ReviewDisputes_RaisedByUserId",
                table: "ReviewDisputes",
                column: "RaisedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ReviewDisputes_RatingId",
                table: "ReviewDisputes",
                column: "RatingId");

            migrationBuilder.CreateIndex(
                name: "IX_ReviewDisputes_Status",
                table: "ReviewDisputes",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_ModerationStatus",
                table: "Reviews",
                column: "ModerationStatus");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_RatingId",
                table: "Reviews",
                column: "RatingId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_Visibility",
                table: "Reviews",
                column: "Visibility");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployerTrustScores");

            migrationBuilder.DropTable(
                name: "RatingCriteriaScores");

            migrationBuilder.DropTable(
                name: "ReputationSnapshots");

            migrationBuilder.DropTable(
                name: "ReviewDisputes");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "ReputationProfiles");

            migrationBuilder.DropTable(
                name: "Ratings");

            migrationBuilder.DropTable(
                name: "EngagementReviewCycles");
        }
    }
}
