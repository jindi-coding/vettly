// <copyright file="DatabaseBlobStore.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Service.Storage
{
    using Vettly.Entities;
    using Vettly.Enums;
    using Vettly.Interface.Services;

    /// <summary>
    /// Stores file bytes as a Base64 string inside the database attachment record.
    /// This is the default backend for local/dev environments.
    /// </summary>
    internal sealed class DatabaseBlobStore : IFileBlobStore
    {
        /// <inheritdoc/>
        public Task<BlobRef> PutAsync(
            byte[] content,
            string contentType,
            string fileName,
            AttachmentScope scope,
            CancellationToken cancellationToken = default)
        {
            var blob = new BlobRef(StorageProvider.Database, Convert.ToBase64String(content), null);
            return Task.FromResult(blob);
        }

        /// <inheritdoc/>
        public Task<Stream> OpenAsync(AttachmentsEntity attachment, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(attachment.Base64))
            {
                throw new InvalidOperationException($"Attachment {attachment.Id} has no Base64 content to read.");
            }

            Stream stream = new MemoryStream(Convert.FromBase64String(attachment.Base64));
            return Task.FromResult(stream);
        }
    }
}
