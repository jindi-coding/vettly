// <copyright file="20260816120000_UpdateEmployerAccessPlanCreditsAndPrices.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using Microsoft.EntityFrameworkCore.Infrastructure;
    using Microsoft.EntityFrameworkCore.Migrations;
    using Vettly.Data.Context;

    [DbContext(typeof(VettlyContext))]
    [Migration("20260816120000_UpdateEmployerAccessPlanCreditsAndPrices")]
    public partial class UpdateEmployerAccessPlanCreditsAndPrices : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE [BillingPlan]
                SET [CreditAmount] = 1000, [ViewCreditAmount] = 1000, [HireCreditAmount] = 15, [Price] = 99.00,
                    [Description] = N'6 months of employer platform access with 1000 included profile view credits. Ideal for occasional hiring.'
                WHERE [Id] = 1 OR [Code] = N'EMPLOYER_ACCESS';

                UPDATE [BillingPlan]
                SET [CreditAmount] = 1500, [ViewCreditAmount] = 1500, [HireCreditAmount] = 50, [Price] = 299.00,
                    [Description] = N'6 months of employer platform access with 1500 included profile view credits. Built for growing SMEs.'
                WHERE [Id] = 2 OR [Code] = N'EMPLOYER_GROWTH';

                UPDATE [BillingPlan]
                SET [CreditAmount] = 3000, [ViewCreditAmount] = 3000, [HireCreditAmount] = 100, [Price] = 999.00,
                    [Description] = N'6 months of employer platform access with 3000 included profile view credits. For recruitment firms and high-volume hiring.'
                WHERE [Id] = 7 OR [Code] = N'EMPLOYER_PRO';
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE [BillingPlan]
                SET [CreditAmount] = 6, [ViewCreditAmount] = 6, [HireCreditAmount] = 3, [Price] = 499.00,
                    [Description] = N'6 months of employer platform access with 6 included profile view credits. Ideal for occasional hiring.'
                WHERE [Id] = 1 OR [Code] = N'EMPLOYER_ACCESS';

                UPDATE [BillingPlan]
                SET [CreditAmount] = 12, [ViewCreditAmount] = 12, [HireCreditAmount] = 6, [Price] = 999.00,
                    [Description] = N'6 months of employer platform access with 12 included profile view credits. Built for growing SMEs.'
                WHERE [Id] = 2 OR [Code] = N'EMPLOYER_GROWTH';

                UPDATE [BillingPlan]
                SET [CreditAmount] = 24, [ViewCreditAmount] = 24, [HireCreditAmount] = 14, [Price] = 1999.00,
                    [Description] = N'6 months of employer platform access with 24 included profile view credits. For recruitment firms and high-volume hiring.'
                WHERE [Id] = 7 OR [Code] = N'EMPLOYER_PRO';
                """);
        }
    }
}
