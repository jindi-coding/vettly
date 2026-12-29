// <copyright file="BillingSettings.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Dto.Configuration
{
    /// <summary>
    /// Configuration settings that control billing maintenance jobs and renewal reminders.
    /// </summary>
    public class BillingSettings
    {
        /// <summary>How often the billing maintenance job runs, in hours.</summary>
        public int MaintenanceIntervalHours { get; set; } = 6;

        /// <summary>Days before expiry to send the first renewal reminder.</summary>
        public int FirstReminderDays { get; set; } = 30;

        /// <summary>Days before expiry to send the second renewal reminder.</summary>
        public int SecondReminderDays { get; set; } = 7;

        /// <summary>Grace period in days after expiry before access is fully revoked.</summary>
        public int GracePeriodDays { get; set; } = 3;
    }
}
