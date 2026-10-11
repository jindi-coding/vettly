// <copyright file="TriggerReasonConstants.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Utilities
{
    /// <summary>
    /// Well-known trigger reason strings used when recording who or what initiated a recalculation.
    /// </summary>
    public static class TriggerReasonConstants
    {
        /// <summary>Manual recalculation initiated by an admin user.</summary>
        public const string AdminManual = "admin-manual";

        /// <summary>Recalculation triggered automatically by the system (e.g. after a rating submission).</summary>
        public const string SystemAutomatic = "system-automatic";
    }
}
