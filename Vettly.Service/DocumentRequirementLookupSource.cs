// <copyright file="DocumentRequirementLookupSource.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service
{
    using Vettly.Enums;

    /// <summary>
    /// Carries the raw occupation document requirement data used to build lookup DTOs.
    /// </summary>
    /// <param name="DocumentType">The type of document required.</param>
    /// <param name="IsRequired">Whether the document is mandatory for the occupation.</param>
    /// <param name="OccupationId">The ID of the occupation that mandates the document.</param>
    /// <param name="OccupationName">The display name of the occupation.</param>
    /// <param name="CategoryName">The display name of the occupation category.</param>
    internal sealed record DocumentRequirementLookupSource(
        DocumentType DocumentType,
        bool IsRequired,
        int OccupationId,
        string OccupationName,
        string CategoryName);
}
