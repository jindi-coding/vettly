// <copyright file="20260602185436_CorrectBillingPlanSeedData.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class CorrectBillingPlanSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Update ID 1: Employer Starter → Employer Access (6 months, 3 credits, R850)
            migrationBuilder.UpdateData(
                table: "BillingPlan",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Code", "CreditAmount", "Description", "DurationDays", "Name", "Price" },
                values: new object[] { "EMPLOYER_ACCESS", 3, "6 months of employer platform access with 3 included worker profile unlocks. Ideal for occasional hiring.", 180, "Employer Access", 850.00m });

            // Update ID 2: Employer Professional → Employer Growth (6 months, 10 credits, R1499, EmployerAccess type)
            migrationBuilder.UpdateData(
                table: "BillingPlan",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Code", "CreditAmount", "Description", "DisplayOrder", "DurationDays", "Name", "PlanType", "Price" },
                values: new object[] { "EMPLOYER_GROWTH", 10, "6 months of employer platform access with 10 included worker profile unlocks. Built for growing SMEs.", 2, 180, "Employer Growth", 5, 1499.00m });

            // Update ID 3: UNLOCK_PACK_5 — price correction, DisplayOrder 3→4
            migrationBuilder.UpdateData(
                table: "BillingPlan",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "DisplayOrder", "Price" },
                values: new object[] { "One-time purchase of 5 profile unlock credits. Each credit reveals a worker's contact details and enables hiring.", 4, 249.00m });

            // Update ID 4: UNLOCK_PACK_15 → UNLOCK_PACK_10 (10 credits, R449, DisplayOrder 4→5)
            migrationBuilder.UpdateData(
                table: "BillingPlan",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Code", "CreditAmount", "Description", "DisplayOrder", "Name", "Price" },
                values: new object[] { "UNLOCK_PACK_10", 10, "One-time purchase of 10 profile unlock credits.", 5, "10 Unlock Credits", 449.00m });

            // Update ID 5: WORKER_VERIFICATION — description and DisplayOrder 5→8
            migrationBuilder.UpdateData(
                table: "BillingPlan",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Description", "DisplayOrder" },
                values: new object[] { "6 months of verified worker visibility on the Vettly marketplace. Manual renewal required before expiry.", 8 });

            // Update ID 6: PREMIUM_SUPPORT → PRIORITY_HIRING_SUPPORT (6 months, R499, DisplayOrder 6→9)
            migrationBuilder.UpdateData(
                table: "BillingPlan",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Code", "Description", "DisplayOrder", "DurationDays", "Name", "Price" },
                values: new object[] { "PRIORITY_HIRING_SUPPORT", "6 months of priority employer support: accelerated verification, dedicated hiring assistance, and employer priority queue.", 9, 180, "Priority Hiring Support", 499.00m });

            // Insert ID 7: EMPLOYER_PRO (6 months, 25 credits, R2499)
            migrationBuilder.InsertData(
                table: "BillingPlan",
                columns: new[] { "Id", "Code", "CreatedDate", "CreatedUser", "CreditAmount", "Currency", "Description", "DisplayOrder", "DurationDays", "IsActive", "IsRecurring", "Metadata", "Name", "PlanType", "Price", "UpdatedDate", "UpdatedUser" },
                values: new object[] { 7, "EMPLOYER_PRO", new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", 25, "ZAR", "6 months of employer platform access with 25 included worker profile unlocks. For recruitment firms and high-volume hiring.", 3, 180, true, false, string.Empty, "Employer Pro", 5, 2499.00m, null, string.Empty });

            // Insert ID 8: UNLOCK_PACK_20 (20 credits, R799)
            migrationBuilder.InsertData(
                table: "BillingPlan",
                columns: new[] { "Id", "Code", "CreatedDate", "CreatedUser", "CreditAmount", "Currency", "Description", "DisplayOrder", "IsActive", "IsRecurring", "Metadata", "Name", "PlanType", "Price", "UpdatedDate", "UpdatedUser" },
                values: new object[] { 8, "UNLOCK_PACK_20", new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", 20, "ZAR", "One-time purchase of 20 profile unlock credits.", 6, true, false, string.Empty, "20 Unlock Credits", 3, 799.00m, null, string.Empty });

            // Insert ID 9: UNLOCK_PACK_30 (30 credits, R1099)
            migrationBuilder.InsertData(
                table: "BillingPlan",
                columns: new[] { "Id", "Code", "CreatedDate", "CreatedUser", "CreditAmount", "Currency", "Description", "DisplayOrder", "IsActive", "IsRecurring", "Metadata", "Name", "PlanType", "Price", "UpdatedDate", "UpdatedUser" },
                values: new object[] { 9, "UNLOCK_PACK_30", new DateTime(2026, 5, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vettly", 30, "ZAR", "One-time purchase of 30 profile unlock credits. Best value for high-volume hiring.", 7, true, false, string.Empty, "30 Unlock Credits", 3, 1099.00m, null, string.Empty });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(table: "BillingPlan", keyColumn: "Id", keyValue: 7);
            migrationBuilder.DeleteData(table: "BillingPlan", keyColumn: "Id", keyValue: 8);
            migrationBuilder.DeleteData(table: "BillingPlan", keyColumn: "Id", keyValue: 9);

            migrationBuilder.UpdateData(
                table: "BillingPlan",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Code", "CreditAmount", "Description", "DurationDays", "Name", "Price" },
                values: new object[] { "EMPLOYER_STARTER", 10, "Monthly employer access with included unlock credits.", 30, "Employer Starter", 299.00m });

            migrationBuilder.UpdateData(
                table: "BillingPlan",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Code", "CreditAmount", "Description", "DisplayOrder", "DurationDays", "Name", "PlanType", "Price" },
                values: new object[] { "EMPLOYER_PRO", 25, "Expanded employer access with more unlock credits.", 2, 30, "Employer Professional", 2, 599.00m });

            migrationBuilder.UpdateData(
                table: "BillingPlan",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "DisplayOrder", "Price" },
                values: new object[] { "One-time purchase of 5 profile unlock credits.", 3, 149.00m });

            migrationBuilder.UpdateData(
                table: "BillingPlan",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Code", "CreditAmount", "Description", "DisplayOrder", "Name", "Price" },
                values: new object[] { "UNLOCK_PACK_15", 15, "One-time purchase of 15 profile unlock credits.", 4, "15 Unlock Credits", 399.00m });

            migrationBuilder.UpdateData(
                table: "BillingPlan",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Description", "DisplayOrder" },
                values: new object[] { "Six-month worker verification and marketplace access.", 5 });

            migrationBuilder.UpdateData(
                table: "BillingPlan",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Code", "Description", "DisplayOrder", "DurationDays", "Name", "Price" },
                values: new object[] { "PREMIUM_SUPPORT", "Priority employer support add-on.", 6, 30, "Premium Support", 99.00m });
        }
    }
}
