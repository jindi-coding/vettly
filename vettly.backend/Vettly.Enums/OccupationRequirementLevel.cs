// <copyright file="OccupationRequirementLevel.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Enums
{
    /// <summary>
    /// Indicates how mandatory a given occupation requirement is for worker verification.
    /// </summary>
    public enum OccupationRequirementLevel
    {
        /// <summary>The requirement must be fulfilled; the worker cannot be verified without it.</summary>
        Required,

        /// <summary>The requirement is strongly advised but is not a hard blocker for verification.</summary>
        Recommended,

        /// <summary>The requirement is optional and may improve the worker's profile completeness score.</summary>
        Optional,
    }
}
