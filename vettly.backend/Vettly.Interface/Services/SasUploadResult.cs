// <copyright file="SasUploadResult.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    /// <summary>
    /// A SAS URL scoped to a single blob granting Create+Write, and when it expires.
    /// Treat <see cref="UploadUri"/> as a secret: never log it, never persist it.
    /// </summary>
    /// <param name="UploadUri">The full SAS URL the client should PUT the file to.</param>
    /// <param name="ExpiresAt">The UTC instant the SAS token stops being valid.</param>
    public sealed record SasUploadResult(Uri UploadUri, DateTimeOffset ExpiresAt);
}
