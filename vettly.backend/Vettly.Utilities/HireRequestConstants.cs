// <copyright file="HireRequestConstants.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Utilities
{
    /// <summary>
    /// Default values applied when a quick hire request is sent without full details.
    /// </summary>
    public static class HireRequestConstants
    {
        /// <summary>Placeholder role used when the employer does not provide a job title.</summary>
        public const string DefaultRole = "Work opportunity";

        /// <summary>Placeholder work location used when the employer does not specify a location.</summary>
        public const string DefaultWorkLocation = "Not specified";

        /// <summary>Placeholder duration used when the employer does not specify an engagement length.</summary>
        public const string DefaultDuration = "Not specified";
    }
}
