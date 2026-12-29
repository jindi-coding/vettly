// <copyright file="20260616205733_AddTaxiDriverTransportOccupation.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class AddTaxiDriverTransportOccupation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Occupation",
                keyColumn: "Id",
                keyValue: 1001,
                column: "Name",
                value: "E-hailing Driver");

            migrationBuilder.UpdateData(
                table: "Occupation",
                keyColumn: "Id",
                keyValue: 1002,
                column: "Name",
                value: "Courier Driver");

            migrationBuilder.Sql("""
                UPDATE [CertificationType]
                SET [IsMandatory] = 0,
                    [IsRecommended] = 1
                WHERE [Code] = N'drivers-license-code-8';
                """);

            migrationBuilder.InsertData(
                table: "Occupation",
                columns: new[] { "Id", "Code", "CreatedDate", "CreatedUser", "IsActive", "Name", "OccupationCategoryId", "UpdatedDate", "UpdatedUser" },
                values: new object[] { 1004, "X1T9D", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", true, "Taxi Driver", 1, null, string.Empty });

            migrationBuilder.Sql("""
                IF NOT EXISTS (SELECT 1 FROM [OccupationPricing] WHERE [OccupationId] = 1004)
                BEGIN
                    INSERT INTO [OccupationPricing]
                        ([OccupationId], [BaseVerificationFee], [ActivationFee], [ProfileUnlockFee], [MonthlySubscriptionFee], [CreatedDate], [CreatedUser], [UpdatedDate], [UpdatedUser], [IsActive])
                    VALUES
                        (1004, 250.00, 99.00, 149.00, 299.00, GETUTCDATE(), N'Vettly', NULL, N'', 1);

                    DECLARE @TaxiPricingId int = SCOPE_IDENTITY();

                    INSERT INTO [OccupationVerificationCheckConfig]
                        ([OccupationPricingId], [CheckType], [DisplayLabel], [Price], [IsRequired], [ProviderHint], [DisplayOrder], [CreatedDate], [CreatedUser], [UpdatedDate], [UpdatedUser], [IsActive])
                    VALUES
                        (@TaxiPricingId, 1, N'Identity Verification', 45.00, 1, NULL, 1, GETUTCDATE(), N'Vettly', NULL, N'', 1),
                        (@TaxiPricingId, 2, N'Criminal Record Check', 95.00, 1, NULL, 2, GETUTCDATE(), N'Vettly', NULL, N'', 1),
                        (@TaxiPricingId, 4, N'Vehicle Registration Check', 55.00, 1, NULL, 3, GETUTCDATE(), N'Vettly', NULL, N'', 1);
                END
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DELETE c
                FROM [OccupationVerificationCheckConfig] c
                INNER JOIN [OccupationPricing] p ON p.[Id] = c.[OccupationPricingId]
                WHERE p.[OccupationId] = 1004;

                DELETE FROM [OccupationPricing]
                WHERE [OccupationId] = 1004;
                """);

            migrationBuilder.DeleteData(
                table: "Occupation",
                keyColumn: "Id",
                keyValue: 1004);

            migrationBuilder.UpdateData(
                table: "Occupation",
                keyColumn: "Id",
                keyValue: 1001,
                column: "Name",
                value: "Driver");

            migrationBuilder.UpdateData(
                table: "Occupation",
                keyColumn: "Id",
                keyValue: 1002,
                column: "Name",
                value: "Courier");

            migrationBuilder.Sql("""
                UPDATE [CertificationType]
                SET [IsMandatory] = 1,
                    [IsRecommended] = 0
                WHERE [Code] = N'drivers-license-code-8';
                """);
        }
    }
}
