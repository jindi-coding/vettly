// <copyright file="SwaggerOperationConstants.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Utilities
{
    public static class SwaggerOperationConstants
    {
        public const string ADDVEHICLEOPERATION = "Creates a new vehicle using the specified vehicle request data.";
        public const string ADDACCOUNTOPERATION = "Creates a new user and creates a profile for the user.";
        public const string CREATEPROFILEOPERATION = "Creates a new profile for the user.";
        public const string BILLINGGETALLPLANSOPERATION = "Retrieves all available billing plans organised by category.";
        public const string BILLINGGETEMPLOYERPLANSOPERATION = "Retrieves billing plans available for employers.";
        public const string BILLINGGETWORKERPLANSOPERATION = "Retrieves billing plans available for workers.";
        public const string BILLINGGETUNLOCKPACKAGESOPERATION = "Retrieves unlock credit packages.";
        public const string BILLINGGETPREMIUMSUPPORTPLANSOPERATION = "Retrieves premium support plans.";
        public const string EMPLOYERBILLINGGETDASHBOARDOPERATION = "Retrieves the employer billing dashboard including subscription status, unlock credits, and available plans.";
        public const string EMPLOYERBILLINGCREATESUBSCRIPTIONOPERATION = "Creates a new employer subscription and initiates payment.";
        public const string EMPLOYERBILLINGRENEWSUBSCRIPTIONOPERATION = "Renews an existing employer subscription.";
        public const string EMPLOYERBILLINGPURCHASEUNLOCKCREDITSOPERATION = "Purchases a bundle of unlock credits for the authenticated employer.";
        public const string EMPLOYERBILLINGGETUNLOCKCREDITSOPERATION = "Retrieves the employer's current unlock credit pools.";
        public const string EMPLOYERBILLINGUNLOCKWORKEROPERATION = "Unlocks a worker profile using the employer's available unlock credits.";
        public const string EMPLOYERBILLINGCANUNLOCKWORKEROPERATION = "Checks whether the employer has the credits required to unlock a specific worker profile.";
        public const string EMPLOYERBILLINGGETSUBSCRIPTIONSOPERATION = "Retrieves the full subscription history for the authenticated employer.";
        public const string EMPLOYERBILLINGGETUNLOCKHISTORYOPERATION = "Retrieves the employer's recent worker-unlock transaction history.";
        public const string EMPLOYERBILLINGGETPENDINGPAYMENTOPERATION = "Returns the most recent pending subscription payment for the authenticated employer, or null if none exists.";
        public const string WORKERBILLINGGETDASHBOARDOPERATION = "Retrieves the worker billing dashboard including verification access status and available plans.";
        public const string WORKERBILLINGPURCHASEVERIFICATIONACCESSOPERATION = "Purchases verification access for the authenticated worker.";
        public const string WORKERBILLINGRENEWACCESSOPERATION = "Renews the worker's existing verification access.";
        public const string WORKERBILLINGGETACCESSHISTORYOPERATION = "Retrieves the full verification access history for the authenticated worker.";
        public const string WORKERBILLINGHASACTIVEACCESSOPERATION = "Checks whether the authenticated worker currently has active verification access.";
        public const string WORKERBILLINGGETVERIFICATIONPRICINGOPERATION = "Returns the itemised verification pricing for the worker's occupation before payment is initiated.";
        public const string ADMINBILLINGGETDASHBOARDOPERATION = "Returns an aggregated billing health dashboard for admins: plan counts, subscription counts, expiry warnings, and revenue totals.";
        public const string ADMINBILLINGGETALLPLANSOPERATION = "Returns all billing plans including inactive ones, ordered by display order.";
        public const string ADMINBILLINGCREATEPLANOPERATION = "Creates a new billing plan. Code must be unique across all plan types.";
        public const string ADMINBILLINGUPDATEPLANOPERATION = "Updates editable fields on an existing billing plan. Omit a field to leave it unchanged.";
        public const string ADMINBILLINGACTIVATEPLANOPERATION = "Marks a billing plan as active, making it available for purchase.";
        public const string ADMINBILLINGDEACTIVATEPLANOPERATION = "Marks a billing plan as inactive, preventing new purchases without affecting existing subscriptions.";
        public const string ADMINBILLINGGETEMPLOYERSUBSCRIPTIONSOPERATION = "Returns all employer subscriptions across the platform, ordered by creation date descending.";
        public const string ADMINBILLINGGETWORKERACCESSOPERATION = "Returns all worker access records across the platform, ordered by creation date descending.";
        public const string ADMINEMAILLOGGETRECENTOPERATION = "Returns the most recently sent transactional email log entries, newest first.";
    }
}
