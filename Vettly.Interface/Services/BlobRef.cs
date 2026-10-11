// <copyright file="BlobRef.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Enums;

    /// <summary>
    /// Describes where an uploaded file's bytes were persisted by an <see cref="IFileBlobStore"/>.
    /// Exactly one of <see cref="Base64"/> or <see cref="ObjectKey"/> is populated depending on the provider.
    /// </summary>
    /// <param name="Provider">The backend that persisted the bytes.</param>
    /// <param name="Base64">The Base64-encoded content when stored in the database; otherwise null.</param>
    /// <param name="ObjectKey">The object key when stored in MinIO / S3; otherwise null.</param>
    public sealed record BlobRef(StorageProvider Provider, string? Base64, string? ObjectKey);
}
