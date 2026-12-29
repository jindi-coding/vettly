// <copyright file="20260816130000_UpdateUnlockPackPricesToMatchEmployerPlans.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

#nullable disable

namespace Vettly.Data.Migrations
{
    using Microsoft.EntityFrameworkCore.Infrastructure;
    using Microsoft.EntityFrameworkCore.Migrations;
    using Vettly.Data.Context;

    [DbContext(typeof(VettlyContext))]
    [Migration("20260816130000_UpdateUnlockPackPricesToMatchEmployerPlans")]
    public partial class UpdateUnlockPackPricesToMatchEmployerPlans : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Standalone unlock packs were still priced off the pre-20260816120000 employer
            // plan rates (~R40-R50 per view credit). Re-pinned to the current employer plans'
            // blended rate (total plan price / total plan view credits = R0.254/credit) plus a
            // 10% standalone-purchase premium (R0.2794/credit), so buying credits a la carte
            // costs close to what they cost bundled into a plan, not ~150x more.
            migrationBuilder.Sql("""
                UPDATE [BillingPlan]
                SET [Price] = 1.40
                WHERE [Id] = 3 OR [Code] = N'UNLOCK_PACK_5';

                UPDATE [BillingPlan]
                SET [Price] = 2.79
                WHERE [Id] = 4 OR [Code] = N'UNLOCK_PACK_10';

                UPDATE [BillingPlan]
                SET [Price] = 5.59
                WHERE [Id] = 8 OR [Code] = N'UNLOCK_PACK_20';

                UPDATE [BillingPlan]
                SET [Price] = 8.38
                WHERE [Id] = 9 OR [Code] = N'UNLOCK_PACK_30';
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE [BillingPlan]
                SET [Price] = 249.00
                WHERE [Id] = 3 OR [Code] = N'UNLOCK_PACK_5';

                UPDATE [BillingPlan]
                SET [Price] = 449.00
                WHERE [Id] = 4 OR [Code] = N'UNLOCK_PACK_10';

                UPDATE [BillingPlan]
                SET [Price] = 799.00
                WHERE [Id] = 8 OR [Code] = N'UNLOCK_PACK_20';

                UPDATE [BillingPlan]
                SET [Price] = 1099.00
                WHERE [Id] = 9 OR [Code] = N'UNLOCK_PACK_30';
                """);
        }
    }
}
