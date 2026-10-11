// <copyright file="SasDownloadResult.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    /// <summary>
    /// A SAS URL scoped to a single blob granting read-only access, and when it expires.
    /// Treat <see cref="DownloadUri"/> as a secret: never log it, never persist it.
    /// </summary>
    /// <param name="DownloadUri">The full SAS URL the client can GET the file from.</param>
    /// <param name="ExpiresAt">The UTC instant the SAS token stops being valid.</param>
    public sealed record SasDownloadResult(Uri DownloadUri, DateTimeOffset ExpiresAt);
}
