// <copyright file="20260627120000_UpdateEmployerAccessPlanCredits.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using Microsoft.EntityFrameworkCore.Infrastructure;
    using Microsoft.EntityFrameworkCore.Migrations;
    using Vettly.Data.Context;

    [DbContext(typeof(VettlyContext))]
    [Migration("20260627120000_UpdateEmployerAccessPlanCredits")]
    public partial class UpdateEmployerAccessPlanCredits : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE [BillingPlan]
                SET [CreditAmount] = 6,
                    [ViewCreditAmount] = 6,
                    [HireCreditAmount] = 3,
                    [Description] = N'6 months of employer platform access with 6 included profile view credits. Ideal for occasional hiring.'
                WHERE [Id] = 1;

                UPDATE [BillingPlan]
                SET [CreditAmount] = 12,
                    [ViewCreditAmount] = 12,
                    [HireCreditAmount] = 6,
                    [Description] = N'6 months of employer platform access with 12 included profile view credits. Built for growing SMEs.'
                WHERE [Id] = 2;

                UPDATE [BillingPlan]
                SET [CreditAmount] = 24,
                    [ViewCreditAmount] = 24,
                    [HireCreditAmount] = 14,
                    [Description] = N'6 months of employer platform access with 24 included profile view credits. For recruitment firms and high-volume hiring.'
                WHERE [Id] = 7;
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE [BillingPlan]
                SET [CreditAmount] = 3,
                    [ViewCreditAmount] = 3,
                    [HireCreditAmount] = 1,
                    [Description] = N'6 months of employer platform access with 3 included profile view credits. Ideal for occasional hiring.'
                WHERE [Id] = 1;

                UPDATE [BillingPlan]
                SET [CreditAmount] = 10,
                    [ViewCreditAmount] = 10,
                    [HireCreditAmount] = 3,
                    [Description] = N'6 months of employer platform access with 10 included profile view credits. Built for growing SMEs.'
                WHERE [Id] = 2;

                UPDATE [BillingPlan]
                SET [CreditAmount] = 25,
                    [ViewCreditAmount] = 25,
                    [HireCreditAmount] = 10,
                    [Description] = N'6 months of employer platform access with 25 included profile view credits. For recruitment firms and high-volume hiring.'
                WHERE [Id] = 7;
                """);
        }
    }
}
