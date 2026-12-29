// <copyright file="20260429102743_Initial.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Vettly.Data.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserType = table.Column<int>(type: "int", nullable: false),
                    GoogleId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Attachments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Base64 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Size = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attachments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Countries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Prefix = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    TimeZone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Countries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OccupationCategory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OccupationCategory", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VehicleManufacturer",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleManufacturer", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Profile",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IdentityNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PassportNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsVisible = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    NationalityId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Profile", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Profile_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Profile_Countries_NationalityId",
                        column: x => x.NationalityId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Occupation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OccupationCategoryId = table.Column<int>(type: "int", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Occupation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Occupation_OccupationCategory_OccupationCategoryId",
                        column: x => x.OccupationCategoryId,
                        principalTable: "OccupationCategory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VehicleModel",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VehicleManufacturerId = table.Column<int>(type: "int", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleModel", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VehicleModel_VehicleManufacturer_VehicleManufacturerId",
                        column: x => x.VehicleManufacturerId,
                        principalTable: "VehicleManufacturer",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Address",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Latitude = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: false),
                    Longitude = table.Column<decimal>(type: "decimal(18,10)", precision: 18, scale: 10, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AddressType = table.Column<int>(type: "int", nullable: false),
                    ProfileId = table.Column<int>(type: "int", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Address", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Address_Profile_ProfileId",
                        column: x => x.ProfileId,
                        principalTable: "Profile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProfileDocument",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProfileId = table.Column<int>(type: "int", nullable: false),
                    AttachmentId = table.Column<int>(type: "int", nullable: false),
                    DocumentType = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfileDocument", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProfileDocument_Attachments_AttachmentId",
                        column: x => x.AttachmentId,
                        principalTable: "Attachments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProfileDocument_Profile_ProfileId",
                        column: x => x.ProfileId,
                        principalTable: "Profile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OccupationDocumentRequirement",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocumentType = table.Column<int>(type: "int", nullable: false),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    OccupationId = table.Column<int>(type: "int", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OccupationDocumentRequirement", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OccupationDocumentRequirement_Occupation_OccupationId",
                        column: x => x.OccupationId,
                        principalTable: "Occupation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OccupationPricing",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OccupationId = table.Column<int>(type: "int", nullable: false),
                    ActivationFee = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ProfileUnlockFee = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    MonthlySubscriptionFee = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OccupationPricing", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OccupationPricing_Occupation_OccupationId",
                        column: x => x.OccupationId,
                        principalTable: "Occupation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Vehicle",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LicensePlate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Transmission = table.Column<int>(type: "int", nullable: false),
                    Color = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mileage = table.Column<long>(type: "bigint", nullable: false),
                    VehicleManufacturerId = table.Column<int>(type: "int", nullable: false),
                    VehicleModelId = table.Column<int>(type: "int", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vehicle", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Vehicle_VehicleManufacturer_VehicleManufacturerId",
                        column: x => x.VehicleManufacturerId,
                        principalTable: "VehicleManufacturer",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Vehicle_VehicleModel_VehicleModelId",
                        column: x => x.VehicleModelId,
                        principalTable: "VehicleModel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ProfileOccupation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OccupationId = table.Column<int>(type: "int", nullable: false),
                    ProfileId = table.Column<int>(type: "int", nullable: false),
                    VehicleId = table.Column<int>(type: "int", nullable: false),
                    VerificationStatus = table.Column<int>(type: "int", nullable: false),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfileOccupation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProfileOccupation_Occupation_OccupationId",
                        column: x => x.OccupationId,
                        principalTable: "Occupation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProfileOccupation_Profile_ProfileId",
                        column: x => x.ProfileId,
                        principalTable: "Profile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProfileOccupation_Vehicle_VehicleId",
                        column: x => x.VehicleId,
                        principalTable: "Vehicle",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Verification",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProfileOccupationId = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReviewedByAdmin = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Verification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Verification_ProfileOccupation_ProfileOccupationId",
                        column: x => x.ProfileOccupationId,
                        principalTable: "ProfileOccupation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Countries",
                columns: new[] { "Id", "Code", "CreatedDate", "CreatedUser", "Currency", "IsActive", "Name", "Prefix", "TimeZone", "UpdatedDate", "UpdatedUser" },
                values: new object[,]
                {
                    { 2002, "AF", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "AFN", true, "Afghanistan", "+93", "Asia/Kabul", null, string.Empty },
                    { 2003, "AL", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "ALL", true, "Albania", "+355", "Europe/Tirane", null, string.Empty },
                    { 2004, "DZ", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "DZD", true, "Algeria", "+213", "Africa/Algiers", null, string.Empty },
                    { 2005, "AS", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "USD", true, "American Samoa", "+1 684", "Pacific/Pago_Pago", null, string.Empty },
                    { 2006, "AD", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "EUR", true, "Andorra", "+376", "Europe/Andorra", null, string.Empty },
                    { 2007, "AO", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "AOA", true, "Angola", "+244", "Africa/Luanda", null, string.Empty },
                    { 2008, "AI", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "XCD", true, "Anguilla", "+1 264", "America/Anguilla", null, string.Empty },
                    { 2009, "AQ", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "AUD", true, "Antarctica", "+672", "Antarctica/Palmer", null, string.Empty },
                    { 2010, "AG", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "XCD", true, "Antigua and Barbuda", "+1 268", "America/Antigua", null, string.Empty },
                    { 2011, "AR", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "ARS", true, "Argentina", "+54", "America/Argentina/Buenos_Aires", null, string.Empty },
                    { 2012, "AM", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "AMD", true, "Armenia", "+374", "Asia/Yerevan", null, string.Empty },
                    { 2013, "AW", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "AWG", true, "Aruba", "+297", "America/Aruba", null, string.Empty },
                    { 2014, "AU", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "AUD", true, "Australia", "+61", "Australia/Sydney", null, string.Empty },
                    { 2015, "AT", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "EUR", true, "Austria", "+43", "Europe/Vienna", null, string.Empty },
                    { 2016, "AZ", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "AZN", true, "Azerbaijan", "+994", "Asia/Baku", null, string.Empty },
                    { 2017, "BS", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "BSD", true, "Bahamas", "+1 242", "America/Nassau", null, string.Empty },
                    { 2018, "BH", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "BHD", true, "Bahrain", "+973", "Asia/Bahrain", null, string.Empty },
                    { 2019, "BD", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "BDT", true, "Bangladesh", "+880", "Asia/Dhaka", null, string.Empty },
                    { 2020, "BB", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "BBD", true, "Barbados", "+1 246", "America/Barbados", null, string.Empty },
                    { 2021, "BY", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "BYN", true, "Belarus", "+375", "Europe/Minsk", null, string.Empty },
                    { 2022, "BE", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "EUR", true, "Belgium", "+32", "Europe/Brussels", null, string.Empty },
                    { 2023, "BZ", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "BZD", true, "Belize", "+501", "America/Belize", null, string.Empty },
                    { 2024, "BJ", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "BIF", true, "Benin", "+229", "Africa/Porto-Novo", null, string.Empty },
                    { 2025, "BM", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "BMD", true, "Bermuda", "+1 441", "Atlantic/Bermuda", null, string.Empty },
                    { 2026, "BT", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "BTN", true, "Bhutan", "+975", "Asia/Thimphu", null, string.Empty },
                    { 2027, "BO", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "BOB", true, "Bolivia", "+591", "America/La_Paz", null, string.Empty },
                    { 2028, "BA", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "BAM", true, "Bosnia and Herzegovina", "+387", "Europe/Sarajevo", null, string.Empty },
                    { 2029, "BW", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "BWP", true, "Botswana", "+267", "Africa/Gaborone", null, string.Empty },
                    { 2030, "BR", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "BRL", true, "Brazil", "+55", "America/Sao_Paulo", null, string.Empty },
                    { 2031, "IO", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "USD", true, "British Indian Ocean Territory", "+246", "Indian/Chagos", null, string.Empty },
                    { 2032, "VG", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "USD", true, "British Virgin Islands", "+1 284", "America/Tortola", null, string.Empty },
                    { 2033, "BN", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "BND", true, "Brunei Darussalam", "+673", "Asia/Brunei", null, string.Empty },
                    { 2034, "BG", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "BGN", true, "Bulgaria", "+359", "Europe/Sofia", null, string.Empty },
                    { 2035, "BF", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "BFW", true, "Burkina Faso", "+226", "Africa/Ouagadougou", null, string.Empty },
                    { 2036, "BI", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "BIF", true, "Burundi", "+257", "Africa/Bujumbura", null, string.Empty },
                    { 2037, "CV", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "CVE", true, "Cabo Verde", "+238", "Atlantic/Cape_Verde", null, string.Empty },
                    { 2038, "KH", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "KHR", true, "Cambodia", "+855", "Asia/Phnom_Penh", null, string.Empty },
                    { 2039, "CM", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "CMR", true, "Cameroon", "+237", "Africa/Douala", null, string.Empty },
                    { 2040, "CA", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "CAD", true, "Canada", "+1", "America/Toronto", null, string.Empty },
                    { 2041, "CF", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "CAF", true, "Central African Republic", "+236", "Africa/Bangui", null, string.Empty },
                    { 2042, "TD", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "CDF", true, "Chad", "+235", "Africa/N'Djamena", null, string.Empty },
                    { 2043, "CL", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "CLP", true, "Chile", "+56", "America/Santiago", null, string.Empty },
                    { 2044, "CN", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "CNY", true, "China", "+86", "Asia/Shanghai", null, string.Empty },
                    { 2045, "CO", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "COP", true, "Colombia", "+57", "America/Bogota", null, string.Empty },
                    { 2046, "KM", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "KMF", true, "Comoros", "+269", "Indian/Comoros", null, string.Empty },
                    { 2047, "CG", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "CDF", true, "Congo", "+242", "Africa/Brazzaville", null, string.Empty },
                    { 2048, "CD", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "CDF", true, "Congo (Democratic Republic)", "+243", "Africa/Kinshasa", null, string.Empty },
                    { 2049, "CK", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "NZD", true, "Cook Islands", "+682", "Pacific/Rarotonga", null, string.Empty },
                    { 2050, "CR", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "CRC", true, "Costa Rica", "+506", "America/Costa_Rica", null, string.Empty },
                    { 2051, "HR", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "HRK", true, "Croatia", "+385", "Europe/Zagreb", null, string.Empty },
                    { 2052, "CU", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "CUP", true, "Cuba", "+53", "America/Havana", null, string.Empty },
                    { 2053, "CW", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "ANG", true, "Curaçao", "+599", "America/Curacao", null, string.Empty },
                    { 2054, "CY", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "CYP", true, "Cyprus", "+357", "Asia/Nicosia", null, string.Empty },
                    { 2055, "CZ", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "CZK", true, "Czech Republic", "+420", "Europe/Prague", null, string.Empty },
                    { 2056, "DK", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "DKK", true, "Denmark", "+45", "Europe/Copenhagen", null, string.Empty },
                    { 2057, "DJ", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "DJF", true, "Djibouti", "+253", "Africa/Djibouti", null, string.Empty },
                    { 2058, "DM", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "XCD", true, "Dominica", "+1 767", "America/Dominica", null, string.Empty },
                    { 2059, "DO", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "DOP", true, "Dominican Republic", "+1 809", "America/Santo_Domingo", null, string.Empty },
                    { 2060, "TL", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "USD", true, "East Timor", "+670", "Asia/Dili", null, string.Empty },
                    { 2061, "EC", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "USD", true, "Ecuador", "+593", "America/Guayaquil", null, string.Empty },
                    { 2062, "EG", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "EGP", true, "Egypt", "+20", "Africa/Cairo", null, string.Empty },
                    { 2063, "SV", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "SVC", true, "El Salvador", "+503", "America/El_Salvador", null, string.Empty },
                    { 2064, "GQ", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "GNF", true, "Equatorial Guinea", "+240", "Africa/Malabo", null, string.Empty },
                    { 2065, "ER", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "ERN", true, "Eritrea", "+291", "Africa/Asmara", null, string.Empty },
                    { 2066, "EE", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "EEK", true, "Estonia", "+372", "Europe/Tallinn", null, string.Empty },
                    { 2067, "SZ", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "SZL", true, "Eswatini", "+268", "Africa/Mbabane", null, string.Empty },
                    { 2068, "ET", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "ETB", true, "Ethiopia", "+251", "Africa/Addis_Ababa", null, string.Empty },
                    { 2069, "FJ", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "FJD", true, "Fiji", "+679", "Pacific/Fiji", null, string.Empty },
                    { 2070, "FI", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "EUR", true, "Finland", "+358", "Europe/Helsinki", null, string.Empty },
                    { 2071, "FR", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "EUR", true, "France", "+33", "Europe/Paris", null, string.Empty },
                    { 2072, "GF", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "EUR", true, "French Guiana", "+594", "America/Cayenne", null, string.Empty },
                    { 2073, "PF", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "XPF", true, "French Polynesia", "+689", "Pacific/Tahiti", null, string.Empty },
                    { 2074, "GA", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "GAB", true, "Gabon", "+241", "Africa/Libreville", null, string.Empty },
                    { 2075, "GM", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "GMD", true, "Gambia", "+220", "Africa/Banjul", null, string.Empty },
                    { 2076, "GE", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "GEL", true, "Georgia", "+995", "Asia/Tbilisi", null, string.Empty },
                    { 2077, "DE", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "EUR", true, "Germany", "+49", "Europe/Berlin", null, string.Empty },
                    { 2078, "GH", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "GHS", true, "Ghana", "+233", "Africa/Accra", null, string.Empty },
                    { 2079, "GR", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "GRD", true, "Greece", "+30", "Europe/Athens", null, string.Empty },
                    { 2080, "GD", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "XCD", true, "Grenada", "+1 473", "America/Grenada", null, string.Empty },
                    { 2081, "GP", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "EUR", true, "Guadeloupe", "+590", "America/Guadeloupe", null, string.Empty },
                    { 2082, "GU", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "USD", true, "Guam", "+1 671", "Pacific/Guam", null, string.Empty },
                    { 2083, "GT", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "GTQ", true, "Guatemala", "+502", "America/Guatemala", null, string.Empty },
                    { 2084, "GG", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "GBP", true, "Guernsey", "+44", "Europe/Guernsey", null, string.Empty },
                    { 2085, "GN", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "GNF", true, "Guinea", "+224", "Africa/Conakry", null, string.Empty },
                    { 2086, "GW", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "GNB", true, "Guinea-Bissau", "+245", "Africa/Bissau", null, string.Empty },
                    { 2087, "GY", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "GYD", true, "Guyana", "+592", "America/Guyana", null, string.Empty },
                    { 2088, "HT", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "HTG", true, "Haiti", "+509", "America/Port-au-Prince", null, string.Empty },
                    { 2089, "HN", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "HNL", true, "Honduras", "+504", "America/Tegucigalpa", null, string.Empty },
                    { 2090, "HK", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "HKD", true, "Hong Kong", "+852", "Asia/Hong_Kong", null, string.Empty },
                    { 2091, "HU", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "HUF", true, "Hungary", "+36", "Europe/Budapest", null, string.Empty },
                    { 2092, "IS", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "ISK", true, "Iceland", "+354", "Atlantic/Reykjavik", null, string.Empty },
                    { 2093, "IN", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "INR", true, "India", "+91", "Asia/Kolkata", null, string.Empty },
                    { 2094, "ID", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "IDR", true, "Indonesia", "+62", "Asia/Jakarta", null, string.Empty },
                    { 2095, "IR", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "IRR", true, "Iran", "+98", "Asia/Tehran", null, string.Empty },
                    { 2096, "IQ", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "IQD", true, "Iraq", "+964", "Asia/Baghdad", null, string.Empty },
                    { 2097, "IE", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "EUR", true, "Ireland", "+353", "Europe/Dublin", null, string.Empty },
                    { 2098, "IM", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "GBP", true, "Isle of Man", "+44", "Europe/Isle_of_Man", null, string.Empty },
                    { 2099, "IM", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "GBP", true, "Isle of Man", "+44", "Europe/Isle_of_Man", null, string.Empty },
                    { 2100, "IL", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "ILS", true, "Israel", "+972", "Asia/Jerusalem", null, string.Empty },
                    { 2101, "IT", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "EUR", true, "Italy", "+39", "Europe/Rome", null, string.Empty },
                    { 2102, "JM", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "JMD", true, "Jamaica", "+1 876", "America/Jamaica", null, string.Empty },
                    { 2103, "JP", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "JPY", true, "Japan", "+81", "Asia/Tokyo", null, string.Empty },
                    { 2104, "JE", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "GBP", true, "Jersey", "+44", "Europe/Jersey", null, string.Empty },
                    { 2105, "JO", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "JOD", true, "Jordan", "+962", "Asia/Amman", null, string.Empty },
                    { 2106, "KZ", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "KZT", true, "Kazakhstan", "+7", "Asia/Almaty", null, string.Empty },
                    { 2107, "KE", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "KES", true, "Kenya", "+254", "Africa/Nairobi", null, string.Empty },
                    { 2108, "KI", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "AUD", true, "Kiribati", "+686", "Pacific/Tarawa", null, string.Empty },
                    { 2109, "KP", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "KPW", true, "Korea (North)", "+850", "Asia/Pyongyang", null, string.Empty },
                    { 2110, "KR", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "KRW", true, "Korea (South)", "+82", "Asia/Seoul", null, string.Empty },
                    { 2111, "KW", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "KWD", true, "Kuwait", "+965", "Asia/Kuwait", null, string.Empty },
                    { 2112, "KG", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "KGS", true, "Kyrgyzstan", "+996", "Asia/Bishkek", null, string.Empty },
                    { 2113, "LA", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "LAK", true, "Laos", "+856", "Asia/Vientiane", null, string.Empty },
                    { 2114, "LV", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "EUR", true, "Latvia", "+371", "Europe/Riga", null, string.Empty },
                    { 2115, "LB", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "LBP", true, "Lebanon", "+961", "Asia/Beirut", null, string.Empty },
                    { 2116, "LS", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "LSL", true, "Lesotho", "+266", "Africa/Maseru", null, string.Empty },
                    { 2117, "LR", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "LRD", true, "Liberia", "+231", "Africa/Monrovia", null, string.Empty },
                    { 2118, "LY", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "LYD", true, "Libya", "+218", "Africa/Tripoli", null, string.Empty },
                    { 2119, "LI", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "CHF", true, "Liechtenstein", "+423", "Europe/Vaduz", null, string.Empty },
                    { 2120, "LT", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "EUR", true, "Lithuania", "+370", "Europe/Vilnius", null, string.Empty },
                    { 2121, "LU", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "EUR", true, "Luxembourg", "+352", "Europe/Luxembourg", null, string.Empty },
                    { 2122, "MO", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "MOP", true, "Macao", "+853", "Asia/Macau", null, string.Empty },
                    { 2123, "MG", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "MGA", true, "Madagascar", "+261", "Indian/Antananarivo", null, string.Empty },
                    { 2124, "MW", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "MWK", true, "Malawi", "+265", "Africa/Blantyre", null, string.Empty },
                    { 2125, "MY", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "MYR", true, "Malaysia", "+60", "Asia/Kuala_Lumpur", null, string.Empty },
                    { 2126, "MV", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "MVR", true, "Maldives", "+960", "Indian/Maldives", null, string.Empty },
                    { 2127, "ML", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "MGA", true, "Mali", "+223", "Africa/Bamako", null, string.Empty },
                    { 2128, "MT", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "EUR", true, "Malta", "+356", "Europe/Malta", null, string.Empty },
                    { 2129, "MH", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "USD", true, "Marshall Islands", "+692", "Pacific/Majuro", null, string.Empty },
                    { 2130, "MQ", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "EUR", true, "Martinique", "+596", "America/Martinique", null, string.Empty },
                    { 2131, "MR", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "MRO", true, "Mauritania", "+222", "Africa/Nouakchott", null, string.Empty },
                    { 2132, "MU", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "MUR", true, "Mauritius", "+230", "Indian/Mauritius", null, string.Empty },
                    { 2133, "YT", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "EUR", true, "Mayotte", "+262", "Indian/Mayotte", null, string.Empty },
                    { 2134, "MX", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "MXN", true, "Mexico", "+52", "America/Mexico_City", null, string.Empty },
                    { 2135, "FM", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "USD", true, "Micronesia", "+691", "Pacific/Chuuk", null, string.Empty },
                    { 2136, "MD", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "MDL", true, "Moldova", "+373", "Europe/Chisinau", null, string.Empty },
                    { 2137, "MC", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "EUR", true, "Monaco", "+377", "Europe/Monaco", null, string.Empty },
                    { 2138, "MN", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "MNT", true, "Mongolia", "+976", "Asia/Ulaanbaatar", null, string.Empty },
                    { 2139, "ME", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "EUR", true, "Montenegro", "+382", "Europe/Podgorica", null, string.Empty },
                    { 2140, "MS", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "XCD", true, "Montserrat", "+1 664", "America/Montserrat", null, string.Empty },
                    { 2141, "MA", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "MAD", true, "Morocco", "+212", "Africa/Casablanca", null, string.Empty },
                    { 2142, "MZ", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "MZN", true, "Mozambique", "+258", "Africa/Maputo", null, string.Empty },
                    { 2143, "MM", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "MMK", true, "Myanmar", "+95", "Asia/Yangon", null, string.Empty },
                    { 2144, "NA", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "NAD", true, "Namibia", "+264", "Africa/Windhoek", null, string.Empty },
                    { 2145, "NR", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "AUD", true, "Nauru", "+674", "Pacific/Nauru", null, string.Empty },
                    { 2146, "NP", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "NPR", true, "Nepal", "+977", "Asia/Kathmandu", null, string.Empty },
                    { 2147, "NL", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "EUR", true, "Netherlands", "+31", "Europe/Amsterdam", null, string.Empty },
                    { 2148, "NC", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "XPF", true, "New Caledonia", "+687", "Pacific/Noumea", null, string.Empty },
                    { 2149, "NZ", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "NZD", true, "New Zealand", "+64", "Pacific/Auckland", null, string.Empty },
                    { 2150, "NI", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "NIO", true, "Nicaragua", "+505", "America/Managua", null, string.Empty },
                    { 2151, "NE", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "NGN", true, "Niger", "+227", "Africa/Niamey", null, string.Empty },
                    { 2152, "NG", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "NGN", true, "Nigeria", "+234", "Africa/Lagos", null, string.Empty },
                    { 2153, "NU", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "XPF", true, "Niue", "+683", "Pacific/Niue", null, string.Empty },
                    { 2154, "NF", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "AUD", true, "Norfolk Island", "+672", "Pacific/Norfolk", null, string.Empty },
                    { 2155, "MK", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "MKD", true, "North Macedonia", "+389", "Europe/Skopje", null, string.Empty },
                    { 2156, "MP", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "USD", true, "Northern Mariana Islands", "+1 670", "Pacific/Saipan", null, string.Empty },
                    { 2157, "NO", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "NOK", true, "Norway", "+47", "Europe/Oslo", null, string.Empty },
                    { 2158, "OM", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "OMR", true, "Oman", "+968", "Asia/Muscat", null, string.Empty },
                    { 2159, "PK", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "PKR", true, "Pakistan", "+92", "Asia/Karachi", null, string.Empty },
                    { 2160, "PW", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "USD", true, "Palau", "+680", "Pacific/Palau", null, string.Empty },
                    { 2161, "PA", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "PAB", true, "Panama", "+507", "America/Panama", null, string.Empty },
                    { 2162, "PG", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "PGK", true, "Papua New Guinea", "+675", "Pacific/Port_Moresby", null, string.Empty },
                    { 2163, "PY", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "PYG", true, "Paraguay", "+595", "America/Asuncion", null, string.Empty },
                    { 2164, "PE", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "PEN", true, "Peru", "+51", "America/Lima", null, string.Empty },
                    { 2165, "PH", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "PHP", true, "Philippines", "+63", "Asia/Manila", null, string.Empty },
                    { 2166, "PN", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "NZD", true, "Pitcairn Islands", "+870", "Pacific/Pitcairn", null, string.Empty },
                    { 2167, "PL", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "PLN", true, "Poland", "+48", "Europe/Warsaw", null, string.Empty },
                    { 2168, "PT", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "EUR", true, "Portugal", "+351", "Europe/Lisbon", null, string.Empty },
                    { 2169, "PR", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "USD", true, "Puerto Rico", "+1 787", "America/Puerto_Rico", null, string.Empty },
                    { 2170, "QA", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "QAR", true, "Qatar", "+974", "Asia/Qatar", null, string.Empty },
                    { 2172, "RO", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "RON", true, "Romania", "+40", "Europe/Bucharest", null, string.Empty },
                    { 2173, "RU", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "RUB", true, "Russia", "+7", "Europe/Moscow", null, string.Empty },
                    { 2174, "RW", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "RWF", true, "Rwanda", "+250", "Africa/Kigali", null, string.Empty },
                    { 2175, "BL", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "EUR", true, "Saint Barthélemy", "+590", "America/Guadeloupe", null, string.Empty },
                    { 2176, "SH", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "SHP", true, "Saint Helena", "+290", "Atlantic/St_Helena", null, string.Empty },
                    { 2177, "KN", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "XCD", true, "Saint Kitts and Nevis", "+1 869", "America/St_Kitts", null, string.Empty },
                    { 2178, "LC", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "XCD", true, "Saint Lucia", "+1 758", "America/St_Lucia", null, string.Empty },
                    { 2179, "PM", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "EUR", true, "Saint Pierre and Miquelon", "+508", "America/Miquelon", null, string.Empty },
                    { 2180, "VC", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "XCD", true, "Saint Vincent and the Grenadines", "+1 784", "America/St_Vincent", null, string.Empty },
                    { 2181, "WS", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "WST", true, "Samoa", "+685", "Pacific/Apia", null, string.Empty },
                    { 2182, "SM", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "EUR", true, "San Marino", "+378", "Europe/San_Marino", null, string.Empty },
                    { 2183, "ST", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "STN", true, "Sao Tome and Principe", "+239", "Africa/Sao_Tome", null, string.Empty },
                    { 2184, "SA", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "SAR", true, "Saudi Arabia", "+966", "Asia/Riyadh", null, string.Empty },
                    { 2185, "SN", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "CFA", true, "Senegal", "+221", "Africa/Dakar", null, string.Empty },
                    { 2186, "RS", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "RSD", true, "Serbia", "+381", "Europe/Belgrade", null, string.Empty },
                    { 2187, "SC", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "SCR", true, "Seychelles", "+248", "Indian/Mahe", null, string.Empty },
                    { 2188, "SL", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "SLL", true, "Sierra Leone", "+232", "Africa/Freetown", null, string.Empty },
                    { 2189, "SG", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "SGD", true, "Singapore", "+65", "Asia/Singapore", null, string.Empty },
                    { 2190, "SX", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "ANG", true, "Sint Maarten", "+1 721", "America/Curacao", null, string.Empty },
                    { 2191, "SK", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "EUR", true, "Slovakia", "+421", "Europe/Bratislava", null, string.Empty },
                    { 2192, "SI", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "SIT", true, "Slovenia", "+386", "Europe/Ljubljana", null, string.Empty },
                    { 2193, "SB", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "SBD", true, "Solomon Islands", "+677", "Pacific/Guadalcanal", null, string.Empty },
                    { 2194, "SO", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "SOS", true, "Somalia", "+252", "Africa/Mogadishu", null, string.Empty },
                    { 2195, "ZA", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "ZAR", true, "South Africa", "+27", "Africa/Johannesburg", null, string.Empty },
                    { 2196, "GS", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "GBP", true, "South Georgia and the South Sandwich Islands", "+500", "Atlantic/South_Georgia", null, string.Empty },
                    { 2197, "SS", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "SSP", true, "South Sudan", "+211", "Africa/Juba", null, string.Empty },
                    { 2198, "ES", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "EUR", true, "Spain", "+34", "Europe/Madrid", null, string.Empty },
                    { 2199, "LK", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "LKR", true, "Sri Lanka", "+94", "Asia/Colombo", null, string.Empty },
                    { 2200, "SD", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "SDG", true, "Sudan", "+249", "Africa/Khartoum", null, string.Empty },
                    { 2201, "SR", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "SRD", true, "Suriname", "+597", "America/Paramaribo", null, string.Empty },
                    { 2202, "SJ", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "NOK", true, "Svalbard and Jan Mayen", "+47", "Arctic/Longyearbyen", null, string.Empty },
                    { 2203, "SE", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "SEK", true, "Sweden", "+46", "Europe/Stockholm", null, string.Empty },
                    { 2204, "CH", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "CHF", true, "Switzerland", "+41", "Europe/Zurich", null, string.Empty },
                    { 2205, "SY", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "SYP", true, "Syria", "+963", "Asia/Damascus", null, string.Empty },
                    { 2206, "TW", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "TWD", true, "Taiwan", "+886", "Asia/Taipei", null, string.Empty },
                    { 2207, "TJ", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "TJS", true, "Tajikistan", "+992", "Asia/Dushanbe", null, string.Empty },
                    { 2208, "TZ", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "TZS", true, "Tanzania", "+255", "Africa/Dar_es_Salaam", null, string.Empty },
                    { 2209, "TH", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "THB", true, "Thailand", "+66", "Asia/Bangkok", null, string.Empty },
                    { 2210, "TL", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "USD", true, "Timor-Leste", "+670", "Asia/Dili", null, string.Empty },
                    { 2211, "TG", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "XOF", true, "Togo", "+228", "Africa/Lome", null, string.Empty },
                    { 2212, "TK", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "NZD", true, "Tokelau", "+690", "Pacific/Tokelau", null, string.Empty },
                    { 2213, "TO", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "TOP", true, "Tonga", "+676", "Pacific/Tongatapu", null, string.Empty },
                    { 2214, "TT", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "TTD", true, "Trinidad and Tobago", "+1 868", "America/Port_of_Spain", null, string.Empty },
                    { 2215, "TN", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "TND", true, "Tunisia", "+216", "Africa/Tunis", null, string.Empty },
                    { 2216, "TR", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "TRY", true, "Turkey", "+90", "Europe/Istanbul", null, string.Empty },
                    { 2217, "TM", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "TMT", true, "Turkmenistan", "+993", "Asia/Ashgabat", null, string.Empty },
                    { 2218, "TV", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "AUD", true, "Tuvalu", "+688", "Pacific/Funafuti", null, string.Empty },
                    { 2219, "UG", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "UGX", true, "Uganda", "+256", "Africa/Kampala", null, string.Empty },
                    { 2220, "UA", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "UAH", true, "Ukraine", "+380", "Europe/Kiev", null, string.Empty },
                    { 2221, "AE", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "AED", true, "United Arab Emirates", "+971", "Asia/Dubai", null, string.Empty },
                    { 2223, "GB", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "GBP", true, "United Kingdom", "+44", "Europe/London", null, string.Empty },
                    { 2224, "US", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "USD", true, "United States", "+1", "America/New_York", null, string.Empty },
                    { 2225, "UY", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "UYU", true, "Uruguay", "+598", "America/Montevideo", null, string.Empty },
                    { 2226, "UZ", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "UZS", true, "Uzbekistan", "+998", "Asia/Tashkent", null, string.Empty },
                    { 2227, "VU", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "VUV", true, "Vanuatu", "+678", "Pacific/Efate", null, string.Empty },
                    { 2228, "VA", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "EUR", true, "Vatican City", "+379", "Europe/Vatican", null, string.Empty },
                    { 2229, "VE", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "VEF", true, "Venezuela", "+58", "America/Caracas", null, string.Empty },
                    { 2230, "VN", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "VND", true, "Vietnam", "+84", "Asia/Ho_Chi_Minh", null, string.Empty },
                    { 2231, "WF", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "XPF", true, "Wallis and Futuna", "+681", "Pacific/Wallis", null, string.Empty },
                    { 2232, "YE", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "YER", true, "Yemen", "+967", "Asia/Aden", null, string.Empty },
                    { 2233, "ZM", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "ZMW", true, "Zambia", "+260", "Africa/Lusaka", null, string.Empty },
                    { 2234, "ZW", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", "ZWL", true, "Zimbabwe", "+263", "Africa/Harare", null, string.Empty },
                });

            migrationBuilder.InsertData(
                table: "OccupationCategory",
                columns: new[] { "Id", "Code", "CreatedDate", "CreatedUser", "IsActive", "Name", "UpdatedDate", "UpdatedUser" },
                values: new object[,]
                {
                    { 1, "A7K2P", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Transport", null, string.Empty },
                    { 2, "X9M4Q", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Technical", null, string.Empty },
                    { 3, "B3Z8L", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Domestic Services", null, string.Empty },
                    { 4, "L4W7D", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Logistics & Warehouse", null, string.Empty },
                    { 5, "C2S9P", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Care & Support", null, string.Empty },
                    { 6, "H1T6Y", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Hospitality", null, string.Empty },
                });

            migrationBuilder.InsertData(
                table: "VehicleManufacturer",
                columns: new[] { "Id", "CreatedDate", "CreatedUser", "IsActive", "Name", "UpdatedDate", "UpdatedUser" },
                values: new object[,]
                {
                    { 2001, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Toyota", null, string.Empty },
                    { 2002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Volkswagen", null, string.Empty },
                    { 2003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Ford", null, string.Empty },
                    { 2004, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Nissan", null, string.Empty },
                    { 2005, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Hyundai", null, string.Empty },
                    { 2006, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Kia", null, string.Empty },
                    { 2007, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "BMW", null, string.Empty },
                    { 2008, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Mercedes-Benz", null, string.Empty },
                    { 2009, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Audi", null, string.Empty },
                    { 2010, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Isuzu", null, string.Empty },
                    { 2011, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Suzuki", null, string.Empty },
                    { 2012, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Renault", null, string.Empty },
                    { 2013, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Mazda", null, string.Empty },
                    { 2014, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Chevrolet", null, string.Empty },
                    { 2015, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Jeep", null, string.Empty },
                    { 2016, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Land Rover", null, string.Empty },
                    { 2017, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Volvo", null, string.Empty },
                    { 2018, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Peugeot", null, string.Empty },
                    { 2019, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Citroen", null, string.Empty },
                    { 2020, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Fiat", null, string.Empty },
                });

            migrationBuilder.InsertData(
                table: "Occupation",
                columns: new[] { "Id", "Code", "CreatedDate", "CreatedUser", "IsActive", "Name", "OccupationCategoryId", "UpdatedDate", "UpdatedUser" },
                values: new object[,]
                {
                    { 1001, "J5N0C", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Driver", 1, null, string.Empty },
                    { 1002, "K8L3M", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Courier", 1, null, string.Empty },
                    { 1003, "T4R7D", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Truck Driver", 1, null, string.Empty },
                    { 1101, "E2L5C", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Electrician", 2, null, string.Empty },
                    { 1102, "P9L6B", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Plumber", 2, null, string.Empty },
                    { 1103, "M3C7H", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Mechanic", 2, null, string.Empty },
                    { 1104, "T8N4K", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Technician", 2, null, string.Empty },
                    { 1201, "D4C7L", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Cleaner", 3, null, string.Empty },
                    { 1202, "G8R2M", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Gardener", 3, null, string.Empty },
                    { 1203, "C1T5K", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Caretaker", 3, null, string.Empty },
                    { 1301, "W2H4R", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Warehouse Worker", 4, null, string.Empty },
                    { 1302, "F7L9O", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Forklift Operator", 4, null, string.Empty },
                    { 1401, "C4R7G", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Caregiver", 5, null, string.Empty },
                    { 1402, "C9H2W", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Childcare Worker", 5, null, string.Empty },
                    { 1501, "W8T3R", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Waiter/Waitress", 6, null, string.Empty },
                    { 1502, "C2H6F", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Chef", 6, null, string.Empty },
                });

            migrationBuilder.InsertData(
                table: "VehicleModel",
                columns: new[] { "Id", "CreatedDate", "CreatedUser", "IsActive", "Name", "UpdatedDate", "UpdatedUser", "VehicleManufacturerId" },
                values: new object[,]
                {
                    { 3001, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", false, "Corolla", null, string.Empty, 2001 },
                    { 3002, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", false, "Hilux", null, string.Empty, 2001 },
                    { 3003, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", false, "Fortuner", null, string.Empty, 2001 },
                    { 3004, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", false, "Polo Vivo", null, string.Empty, 2002 },
                    { 3005, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", false, "Golf GTI", null, string.Empty, 2002 },
                    { 3006, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", false, "Tiguan", null, string.Empty, 2002 },
                    { 3007, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", false, "Ranger", null, string.Empty, 2003 },
                    { 3008, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", false, "Focus", null, string.Empty, 2003 },
                    { 3009, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", false, "Everest", null, string.Empty, 2003 },
                    { 3010, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", false, "NP200", null, string.Empty, 2004 },
                    { 3011, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", false, "Navara", null, string.Empty, 2004 },
                    { 3012, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", false, "X-Trail", null, string.Empty, 2004 },
                    { 3013, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", false, "i20", null, string.Empty, 2005 },
                    { 3014, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", false, "Tucson", null, string.Empty, 2005 },
                    { 3015, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", false, "Creta", null, string.Empty, 2005 },
                    { 3016, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", false, "Rio", null, string.Empty, 2006 },
                    { 3017, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", false, "Sportage", null, string.Empty, 2006 },
                    { 3018, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", false, "Seltos", null, string.Empty, 2006 },
                    { 3019, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", false, "3 Series", null, string.Empty, 2007 },
                    { 3020, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", false, "X3", null, string.Empty, 2007 },
                    { 3021, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", false, "M4", null, string.Empty, 2007 },
                    { 3022, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", false, "C-Class", null, string.Empty, 2008 },
                    { 3023, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", false, "E-Class", null, string.Empty, 2008 },
                    { 3024, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", false, "GLE", null, string.Empty, 2008 },
                });

            migrationBuilder.CreateIndex(
                name: "IX_Address_ProfileId",
                table: "Address",
                column: "ProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Occupation_OccupationCategoryId",
                table: "Occupation",
                column: "OccupationCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_OccupationDocumentRequirement_OccupationId",
                table: "OccupationDocumentRequirement",
                column: "OccupationId");

            migrationBuilder.CreateIndex(
                name: "IX_OccupationPricing_OccupationId",
                table: "OccupationPricing",
                column: "OccupationId");

            migrationBuilder.CreateIndex(
                name: "IX_Profile_NationalityId",
                table: "Profile",
                column: "NationalityId");

            migrationBuilder.CreateIndex(
                name: "IX_Profile_UserId",
                table: "Profile",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileDocument_AttachmentId",
                table: "ProfileDocument",
                column: "AttachmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileDocument_ProfileId",
                table: "ProfileDocument",
                column: "ProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileOccupation_OccupationId",
                table: "ProfileOccupation",
                column: "OccupationId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileOccupation_ProfileId",
                table: "ProfileOccupation",
                column: "ProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileOccupation_VehicleId",
                table: "ProfileOccupation",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicle_VehicleManufacturerId",
                table: "Vehicle",
                column: "VehicleManufacturerId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicle_VehicleModelId",
                table: "Vehicle",
                column: "VehicleModelId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleModel_VehicleManufacturerId",
                table: "VehicleModel",
                column: "VehicleManufacturerId");

            migrationBuilder.CreateIndex(
                name: "IX_Verification_ProfileOccupationId",
                table: "Verification",
                column: "ProfileOccupationId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Address");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "OccupationDocumentRequirement");

            migrationBuilder.DropTable(
                name: "OccupationPricing");

            migrationBuilder.DropTable(
                name: "ProfileDocument");

            migrationBuilder.DropTable(
                name: "Verification");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Attachments");

            migrationBuilder.DropTable(
                name: "ProfileOccupation");

            migrationBuilder.DropTable(
                name: "Occupation");

            migrationBuilder.DropTable(
                name: "Profile");

            migrationBuilder.DropTable(
                name: "Vehicle");

            migrationBuilder.DropTable(
                name: "OccupationCategory");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Countries");

            migrationBuilder.DropTable(
                name: "VehicleModel");

            migrationBuilder.DropTable(
                name: "VehicleManufacturer");
        }
    }
}
