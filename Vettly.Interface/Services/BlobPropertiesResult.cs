// <copyright file="BlobPropertiesResult.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    /// <summary>
    /// Server-observed properties of a blob, used to verify an upload actually completed and matches
    /// what was declared before a document is marked as uploaded.
    /// </summary>
    /// <param name="ContentLength">The actual size of the blob in bytes, as observed by Azure.</param>
    /// <param name="ContentType">The content type recorded on the blob at upload time.</param>
    /// <param name="LastModified">When the blob was last written.</param>
    public sealed record BlobPropertiesResult(long ContentLength, string ContentType, DateTimeOffset LastModified);
}
