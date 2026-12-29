// <copyright file="20260702224500_UpdateEmployerAccessPlanPrices.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using Microsoft.EntityFrameworkCore.Infrastructure;
    using Microsoft.EntityFrameworkCore.Migrations;
    using Vettly.Data.Context;

    [DbContext(typeof(VettlyContext))]
    [Migration("20260702224500_UpdateEmployerAccessPlanPrices")]
    public partial class UpdateEmployerAccessPlanPrices : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE [BillingPlan]
                SET [Price] = 499.00
                WHERE [Id] = 1 OR [Code] = N'EMPLOYER_ACCESS';

                UPDATE [BillingPlan]
                SET [Price] = 999.00
                WHERE [Id] = 2 OR [Code] = N'EMPLOYER_GROWTH';

                UPDATE [BillingPlan]
                SET [Price] = 1999.00
                WHERE [Id] = 7 OR [Code] = N'EMPLOYER_PRO';
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE [BillingPlan]
                SET [Price] = 850.00
                WHERE [Id] = 1 OR [Code] = N'EMPLOYER_ACCESS';

                UPDATE [BillingPlan]
                SET [Price] = 1499.00
                WHERE [Id] = 2 OR [Code] = N'EMPLOYER_GROWTH';

                UPDATE [BillingPlan]
                SET [Price] = 2499.00
                WHERE [Id] = 7 OR [Code] = N'EMPLOYER_PRO';
                """);
        }
    }
}
