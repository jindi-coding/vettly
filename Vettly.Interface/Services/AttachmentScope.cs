// <copyright file="AttachmentScope.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    /// <summary>
    /// Describes where an upload belongs so the store can build a domain-organised object key:
    /// <c>{Domain}/{Id}/{Category}/{filename}-{timestamp}{ext}</c>, and which bucket to use.
    /// </summary>
    /// <param name="Domain">Top-level grouping, e.g. <c>workers</c>, <c>vehicles</c>, <c>employers</c>.</param>
    /// <param name="Id">The linked reference id (worker profile id, vehicle id, employer profile id).</param>
    /// <param name="Category">Sub-grouping, e.g. the document type (<c>Identity</c>, <c>Roadworthy</c>).</param>
    /// <param name="IsPublic">When true, the object goes to the public bucket; otherwise the private bucket.</param>
    public sealed record AttachmentScope(string Domain, string Id, string Category, bool IsPublic = false);
}
